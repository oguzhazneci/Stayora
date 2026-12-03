namespace Stayora.Dtos.ReviewDtos;

public enum ReviewFilter
{
    All,        // Tümü
    Pending,    // Onay bekleyen (aktif)
    Published,  // Yayında (onaylı ve aktif)
    Hidden      // Gizli (reddedilmiş ya da yayından kaldırılmış)
}