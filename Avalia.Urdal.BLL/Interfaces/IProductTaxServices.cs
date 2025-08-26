using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Interfaces
{
    public interface IProductTaxServices
    {
        Task<ProductTax> GetById(int id);
        Task<IEnumerable<ProductTax>> GetAll();
        Task<IEnumerable<ProductTax>> GetActive(MultipleIntIds ids);
        Task<ProductTax> Add(ProductTax obj);
        Task<ProductTax> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<ProductTax> Update(ProductTax obj);
        Task<ProductTax> Update(ProductTax obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(ProductTax obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
