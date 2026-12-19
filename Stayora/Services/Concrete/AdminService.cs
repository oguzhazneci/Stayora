using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Stayora.Dtos.AdminDtos;
using Stayora.Entities;
using Stayora.Services.Abstract;
using Stayora.Settings;

namespace Stayora.Services.Concrete;

public class AdminService : IAdminService
{
    private readonly IMongoCollection<Admin> _adminCollection;
    private readonly IPasswordHasher<Admin> _passwordHasher;

    public AdminService(IMongoDatabase database, IOptions<MongoDbSettings> settings, IPasswordHasher<Admin> passwordHasher)
    {
        _adminCollection = database.GetCollection<Admin>(settings.Value.AdminCollectionName);
        _passwordHasher = passwordHasher;
    }

    public async Task<AdminSessionDto?> ValidateCredentialsAsync(string userName, string password)
    {
        var admin = await _adminCollection.Find(x => x.UserName == userName).FirstOrDefaultAsync();
        if (admin is null)
        {
            // Hash anyway so an unknown user name takes as long as a wrong password.
            _passwordHasher.HashPassword(new Admin(), password);
            return null;
        }

        var result = _passwordHasher.VerifyHashedPassword(admin, admin.PasswordHash, password);
        if (result == PasswordVerificationResult.Failed) return null;

        var update = Builders<Admin>.Update.Set(x => x.LastLoginDate, DateTime.UtcNow);
        if (result == PasswordVerificationResult.SuccessRehashNeeded) update = update.Set(x => x.PasswordHash, _passwordHasher.HashPassword(admin, password));
        await _adminCollection.UpdateOneAsync(x => x.AdminId == admin.AdminId, update);

        return new AdminSessionDto(admin.AdminId!, admin.UserName, admin.FullName);
    }
}