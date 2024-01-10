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
    public interface ICustomerShipmentServices
    {
        Task<CustomerShipment> GetById(int id);
        Task<IEnumerable<CustomerShipment>> GetAll();
        Task<IEnumerable<CustomerShipment>> GetActive(MultipleIntIds ids);
        Task<CustomerShipment> Add(CustomerShipment obj);
        Task<CustomerShipment> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<CustomerShipment> Update(CustomerShipment obj);
        Task<CustomerShipment> Update(CustomerShipment obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(CustomerShipment obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
