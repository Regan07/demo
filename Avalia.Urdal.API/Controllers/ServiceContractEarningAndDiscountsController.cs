using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class ServiceContractEarningAndDiscountsController : ControllerBase
    {
        private readonly IDBRepository<ServiceContractEarningAndDiscount> _dBRepository;
        public ServiceContractEarningAndDiscountsController(IDBRepository<ServiceContractEarningAndDiscount> dBRepository)
        {
            _dBRepository = dBRepository;
        }

        [HttpGet]
        public async Task<IEnumerable<ServiceContractEarningAndDiscount>> Get()
        {
            return await _dBRepository.GetAll();
        }

        [HttpGet]
        [Route("get_by_servicecontract/{servicecontract_id}")]
        public async Task<IEnumerable<ServiceContractEarningAndDiscount>> GetByServiceContract(int servicecontract_id)
        {
            return await _dBRepository.GetMultiple(x => x.ServiceContractId == servicecontract_id);
        }

        [HttpPost]
        public async Task<ActionResult<ServiceContractEarningAndDiscount>> Post(ServiceContractEarningAndDiscount obj)
        {
            var newObj = await _dBRepository.Add(obj);
            return newObj;
        }

        [HttpPost]
        [Route("bulk_save/{servicecontract_id}")]
        public async Task<ActionResult<bool>> BulkUpdate(int servicecontract_id, [FromBody] List<ServiceContractEarningAndDiscount> list)
        {
            if (list != null)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    list[i].ServiceContractId = servicecontract_id;
                    if (list[i].Id != 0)
                    {
                        await _dBRepository.Update(list[i]);
                    }
                    else
                    {
                        await _dBRepository.Add(list[i]);
                    }
                }
            }
            return true;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ServiceContractEarningAndDiscount>> Put(int id, [FromBody] Dictionary<string, object> parameters)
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
