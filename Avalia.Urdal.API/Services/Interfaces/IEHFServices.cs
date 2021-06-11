using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Xml;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IEHFServices
    {
        bool GenerateEHFInvoiceReport(string filePath, InvoiceResultEHF invoice, InvoiceParams invoiceParams);
    }
}
