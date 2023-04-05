using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IEHFServices
    {
        Task<bool> GenerateEHFInvoiceReport(string webRootPath, InvoiceResultEHF invoice, InvoiceParams invoiceParams);
        //List<XElement> AddAttachments(List<InvoiceAttachments> InvoiceAttachments, string id);
    }
}
