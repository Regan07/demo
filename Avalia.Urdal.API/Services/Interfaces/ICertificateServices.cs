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
        Task<CertificateViewModel> GetCertificateData(int orderId);
        Task<CertificateViewModel> GetOrderDataOnCertificate(int orderId, CertificateViewModel model);
        Task AutoAddProductToCertificate(int orderId, int invoiceId, string locale);
        string GeneratePdfReport(string content, string orderNumber);
        Task<bool> ShareCertificate(int order_id, ShareCertificate share);
        Task<string> GenerateCertificateContent(int orderId, string locale, List<CertificateProductViewModel> products);
    }
}
