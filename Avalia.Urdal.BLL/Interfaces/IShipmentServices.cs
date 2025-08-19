using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Interfaces
{
    public interface IShipmentServices
    {
        Task<Shipment> GetById(int id);
        Task<IEnumerable<Shipment>> GetAll();
        Task<IEnumerable<Shipment>> GetActive();
        Task<Shipment> Add(Shipment obj);
        Task<Shipment> Update(Shipment obj, Dictionary<string, object> parameters);
        Task<bool> Delete(Shipment obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
