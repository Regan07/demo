using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IVismaLakksServices
    {
        Task<VismaLakksOrder> SyncOrder(Order order, bool createManually);

        Task<bool> SyncOrderLines(Order order);

        Task<VismaContactSyncStatus> SyncContacts(List<Contact> contacts);
        Task<Contact> SyncContact(Contact contact);
    }
}
