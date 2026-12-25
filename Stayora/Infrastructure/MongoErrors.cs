using MongoDB.Driver;

namespace Stayora.Infrastructure;

public static class MongoErrors
{
    public static bool IsDuplicateKey(this MongoWriteException exception) => exception.WriteError?.Category == ServerErrorCategory.DuplicateKey;
}
