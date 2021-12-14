using Avalia.Urdal.API.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IOrderServices
    {
        string ExportOrdersAsXlsx(OrderExportFilter filter);
        void ImportOrders(string filePath);
    }
}
