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
    public interface IProductTypeServices
    {
        Task<ProductType> GetById(int id);
        Task<IEnumerable<ProductType>> GetAll();
        Task<IEnumerable<ProductType>> GetActive(MultipleIntIds ids);
        Task<ProductType> Add(ProductType obj);
        Task<ProductType> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<ProductType> Update(ProductType obj);
        Task<ProductType> Update(ProductType obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(ProductType obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
