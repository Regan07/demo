using Avalia.Urdal.API.Filters;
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
    public class MonthLocksController : ControllerBase
    {
        private readonly IDBRepository<MonthLock> _dBRepository;
        public MonthLocksController(IDBRepository<MonthLock> dBRepository)
        {
            _dBRepository = dBRepository;
        }

        [HttpGet]
        public async Task<IEnumerable<MonthLock>> Get()
        {
            return await _dBRepository.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MonthLock>> Get(int id)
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

        [HttpGet]
        [Route("get_by_month")]
        public async Task<IEnumerable<MonthLock>> Get(int year, int month)
        {
            return await _dBRepository.GetMultiple(x => x.Year == year && x.Month == month);
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<MonthLock> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<MonthLock>> Post(MonthLock obj)
        {
            var userLocks = await _dBRepository.GetMultiple(x => x.Year == obj.Year && x.Month == obj.Month && obj.User_Id != null && obj.User_Id != 0);
            foreach (var item in userLocks)
            {
                await _dBRepository.Delete(item);
            }

            var newObj = await _dBRepository.GetSingle(x => x.Year == obj.Year && x.Month == obj.Month);
            if (newObj == null)
            {
                newObj = obj;
                newObj = await _dBRepository.Add(obj);
            }
            else
            {
                newObj.For_All = obj.For_All;
                newObj.User_Id = obj.User_Id;
                newObj = await _dBRepository.Update(newObj);
            }
            return newObj;
        }

        [HttpPost]
        [Route("lock_for_users")]
        public async Task<IEnumerable<MonthLock>> LockForUsers(int year, int month, [FromBody] List<int> users)
        {
            var allUserObjs = await _dBRepository.GetMultiple(x => x.Year == year && x.Month == month && x.For_All);
            foreach (var item in allUserObjs)
            {
                await _dBRepository.Delete(item);
            }
            var existingObjs = await _dBRepository.GetMultiple(x => x.Year == year && x.Month == month && x.User_Id != null && x.User_Id != 0);
            foreach (var item in existingObjs)
            {
                if (!users.Contains((int)item.User_Id))
                {
                    await _dBRepository.Delete(item);
                }
            }
            foreach (var item in users)
            {
                if (!existingObjs.Any(x => x.User_Id == item))
                {
                    MonthLock monthLock = new MonthLock();
                    monthLock.For_All = false;
                    monthLock.Month = month;
                    monthLock.Year = year;
                    monthLock.User_Id = item;
                    await _dBRepository.Add(monthLock);
                }
            }
            return await _dBRepository.GetMultiple(x => x.Year == year && x.Month == month);
        }

        [HttpDelete]
        public async Task<ActionResult<bool>> Delete(int year, int month)
        {
            var obj = await _dBRepository.GetSingle(x => x.Year == year && x.Month == month);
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