using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL
{
    public interface IShipmentServices
    {
        Task<List<Shipment>> GetAll();
        Task<Shipment> GetById(int id);
        Task<List<Shipment>> GetActive();
        Task<Shipment> Add(Shipment obj);
        Task<Shipment> Update(Shipment obj, Dictionary<string, object> parameters);
        Task<bool> Delete(Shipment obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
