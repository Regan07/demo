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
    public interface IProductUnitServices
    {
        Task<ProductUnit> GetById(int id);
        Task<IEnumerable<ProductUnit>> GetAll();
        Task<IEnumerable<ProductUnit>> GetActive(MultipleIntIds ids);
        Task<ProductUnit> Add(ProductUnit obj);
        Task<ProductUnit> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<ProductUnit> Update(ProductUnit obj);
        Task<ProductUnit> Update(ProductUnit obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(ProductUnit obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
