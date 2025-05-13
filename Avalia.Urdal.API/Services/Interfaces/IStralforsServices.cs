using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IStralforsServices
    {
        Task<List<string>> GetInvoiceChannels();
        Task<bool> GenerateInvoiceDTO(InvoiceResultEHF getInvoice, InvoiceParams invoiceParams);
    }
}
