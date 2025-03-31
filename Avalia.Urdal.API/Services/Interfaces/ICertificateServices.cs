using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface ICertificateServices
    {
        Task<Certificate> CreateNew(int orderId, bool addProducts = true);
        Task<int> CreateCertNumber();
        Task<bool> SyncOrderMaterialsForCertificate(int orderId, List<OrderOverview> orderMaterials);
        Task<bool> SyncOrderMaterialsForCertificateOnDeletion(int orderId, List<OrderOverview> orderMaterials);
    }
}
