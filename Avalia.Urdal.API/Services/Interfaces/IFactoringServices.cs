using Avalia.Urdal.BLL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IFactoringServices
    {
        Task<InvoicesResultForNordea> GetInvoiceForNordeas(List<int> invoiceIds);
        Task<NordeaCustomerAndInvoiceFilesResult> CreateCustomerAndInvoiceFiles(List<int> invoiceIds);
        Task<string> GenerateReportAndShare(NordeaShareModel model);
        bool SyncInvoiceWithFactoringSOAP(List<InvoiceFactoringModel> factoringModels);
        bool TestFactoringConnection();
    }
}
