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
    public interface IProductGroupServices
    {
        Task<ProductGroup> GetById(int id);
        Task<IEnumerable<ProductGroup>> GetAll();
        Task<IEnumerable<ProductGroup>> GetActive(MultipleIntIds ids);
        Task<ProductGroup> Add(ProductGroup obj);
        Task<ProductGroup> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<ProductGroup> Update(ProductGroup obj);
        Task<ProductGroup> Update(ProductGroup obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(ProductGroup obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
