using Stayora.Dtos.ReservationDtos;

namespace Stayora.Services.Abstract;

public interface IReservationPdfService
{
    // Written in the current UI culture; wrap the call in a CultureScope to produce it in the guest's language.
    byte[] Create(ReservationDocumentDto document);
}
