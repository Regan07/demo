using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Graph;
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
        private readonly IDBRepository<DAL.Models.User> _usersRepository;
        public MonthLocksController(IDBRepository<MonthLock> dBRepository,
            IDBRepository<DAL.Models.User> usersRepository)
        {
            _dBRepository = dBRepository;
            _usersRepository = usersRepository;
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

        private async Task addNewMonthLock(MonthLockModel monthLockModel, int userId)
        {
            MonthLock monthLock = new MonthLock();
            monthLock.For_All = userId == 0 ? monthLockModel.For_All : false;
            monthLock.Month = monthLockModel.Month;
            monthLock.Year = monthLockModel.Year;
            monthLock.User_Id = userId;
            await _dBRepository.Add(monthLock);
        }

        private async Task deleteRecords(MonthLockModel monthLockModel)
        {
            var allRecords = await _dBRepository.GetMultiple(x => x.Year == monthLockModel.Year && x.Month == monthLockModel.Month);
            foreach (var item in allRecords)
            {
                await _dBRepository.Delete(item);
            }
        }

        private async Task addUsers(List<int> users, MonthLockModel monthLockModel)
        {
            var existingObjs = await _dBRepository.GetMultiple(x => x.Year == monthLockModel.Year && x.Month == monthLockModel.Month && x.User_Id != null && x.User_Id != 0);
            foreach (var user in users)
            {
                if (!existingObjs.Any(x => x.User_Id == user))
                {
                    await addNewMonthLock(monthLockModel, user);
                }
            }
        }


        [HttpPost]
        [Route("lock_or_unlock_for_users")]
        public async Task<IEnumerable<MonthLock>> LockForUsers(MonthLockModel monthLockModel)
        {
            if (monthLockModel.IsLock)
            {
                if (monthLockModel.For_All)
                {
                    // Add new entry for all
                    await addNewMonthLock(monthLockModel, 0);

                    var allUsers = await _usersRepository.GetMultiple(x => x.Is_Active == true && x.IsCustomerUser != true && x.IsSystemUser != true);
                    // we have to lock for others except this current users
                    if (allUsers != null && allUsers.Any())
                    {
                        List<int> userIds = allUsers.Select(x => x.Id).ToList();
                        await addUsers(userIds, monthLockModel);
                    }
                }
                else
                {
                    if (monthLockModel.Users != null && monthLockModel.Users.Any())
                    {
                        await addUsers(monthLockModel.Users, monthLockModel);
                    }
                }
            }
            else
            {
                // When unlocking!
                if (monthLockModel.For_All)
                {
                    await deleteRecords(monthLockModel);
                } else
                {
                    if (monthLockModel.Users != null && monthLockModel.Users.Any())
                    {
                        // Delete for_all record
                        var existingObjs = await _dBRepository.GetMultiple(x => x.Year == monthLockModel.Year && x.Month == monthLockModel.Month && x.For_All);
                        if (existingObjs != null && existingObjs.Any())
                        {
                            foreach (var item in existingObjs)
                            {
                                await _dBRepository.Delete(item);
                            }
                        }

                        // Remove users when unlocking
                        var toBeRemovedUsers = await _dBRepository.GetMultiple(x => monthLockModel.Users.Contains(x.User_Id ?? 0));
                        if (toBeRemovedUsers != null && toBeRemovedUsers.Any())
                        {
                            foreach (var item in toBeRemovedUsers)
                            {
                                await _dBRepository.Delete(item);
                            }
                        }
                    }
                }
            }

            return await _dBRepository.GetMultiple(x => x.Year == monthLockModel.Year && x.Month == monthLockModel.Month);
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