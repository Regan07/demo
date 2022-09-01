using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IOfferServices
    {
        Task<Order> CreateOrderFromOffer(int offerId, int nextOrderNumber);
        void CopyOffers(List<int> offerIds, int nextOfferNumber);
    }
}
