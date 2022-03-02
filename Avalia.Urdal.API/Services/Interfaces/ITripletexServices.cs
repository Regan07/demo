using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface ITripletexServices
    {
        List<TripletexEmployee> GetTripletexEmployees();
        TripletexProduct SyncProduct(Product product);
        void DeleteProduct(Product product);
        List<T> GetTripletexProductUnits<T>(string code = null);
        TripletexContact SyncContact(Contact contact);
        TripletexCustomer SyncCustomer(Customer customer);
        void DeleteCustomer(Customer customer);
        bool SubscribeToEvents();
        string ListAllSubscribedEvents();
        void SyncCustomerFromTripletex(TripletexCustomer tripletexObj);
        void SyncProductFromTripletex(TripletexProduct triplextexProduct);
        bool SyncContactByCustomer(TripletexContact tripletexContact);
        void SyncAllCustomersFromTripletex();
        void SyncAllSuppliersFromTripletex();
        void SyncAllProductsFromTripletex();
        void SyncAllUnitFromTripletex();
        void DeleteASubscription(int id);
    }
}
