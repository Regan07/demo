using Avalia.Urdal.BLL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IXledgerServices
    {
        Task<string> CreateImportFile(List<int> invoiceIds);
        Task<bool> SharexLedger(xLedgerShareModel model);
    }
}
