using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IOfferServices
    {
        Order CreateOrderFromOffer(int offerId, int nextOrderNumber);
        void CopyOffers(List<int> offerIds, int nextOfferNumber);
    }
}
