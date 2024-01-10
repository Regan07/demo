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
    public interface IProductEarningGroupServices
    {
        Task<ProductEarningGroup> GetById(int id);
        Task<IEnumerable<ProductEarningGroup>> GetAll();
        Task<IEnumerable<ProductEarningGroup>> GetActive(MultipleIntIds ids);
        Task<ProductEarningGroup> Add(ProductEarningGroup obj);
        Task<ProductEarningGroup> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<ProductEarningGroup> Update(ProductEarningGroup obj);
        Task<ProductEarningGroup> Update(ProductEarningGroup obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(ProductEarningGroup obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
