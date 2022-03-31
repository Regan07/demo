using Avalia.Urdal.DAL.Models;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IOfferServices
    {
        Order CreateOrderFromOffer(int offerId, int nextOrderNumber);
    }
}
