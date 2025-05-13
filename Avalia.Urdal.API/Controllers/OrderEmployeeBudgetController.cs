using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class OrderEmployeeBudgetController : ControllerBase
    {
        private readonly IDBRepository<OrderEmployeeBudget> _dBRepository;
        public OrderEmployeeBudgetController(IDBRepository<OrderEmployeeBudget> dBRepository)
        {
            _dBRepository = dBRepository;
        }

        [HttpGet]
        public async Task<IEnumerable<OrderEmployeeBudget>> Get()
        {
            var result = await _dBRepository.GetAll();
            return result;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OrderEmployeeBudget>> Get(int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("getbyorderid/{id}")]
        public async Task<IEnumerable<OrderEmployeeBudget>> GetByOrderId(int id)
        {
            return (IEnumerable<OrderEmployeeBudget>) await _dBRepository.GetMultiple(x => x.OrderId == id);
        }

        [HttpPost]
        public async Task<ActionResult<OrderEmployeeBudget>> Post(OrderEmployeeBudget obj)
        {
            var newObj = await _dBRepository.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<OrderEmployeeBudget>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                var newObj = await _dBRepository.Update(obj, parameters);
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                return await _dBRepository.Delete(obj);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                return await _dBRepository.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }
    }
}