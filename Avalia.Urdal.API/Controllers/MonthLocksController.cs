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
using System;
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
        private readonly IDBRepository<DayLock> _dayLockRepository;
        private readonly IDBRepository<DAL.Models.User> _usersRepository;
        public MonthLocksController(IDBRepository<MonthLock> dBRepository,
            IDBRepository<DayLock> dayLockRepository,
            IDBRepository<DAL.Models.User> usersRepository)
        {
            _dBRepository = dBRepository;
            _dayLockRepository = dayLockRepository;
            _usersRepository = usersRepository;
        }

        [HttpGet]
        public async Task<IEnumerable<MonthLock>> Get()
        {
            return await _dBRepository.GetAll();
        }

        [HttpGet]
        [Route("daylocks")]
        public async Task<IEnumerable<DayLock>> GetDayLocks()
        {
            return await _dayLockRepository.GetAll();
        }

        [HttpGet]
        [Route("with_daylocks")]
        public async Task<MonthAndDayLockModel> GetMonthAndDayLocks()
        {
            var users = await _usersRepository.GetAll();
            var activeIds = users.Select(x => x.Id).ToList();

            var months = await _dBRepository.GetAll();
            var filteredMonths = months.Where(x => x.User_Id == null || activeIds.Contains(x.User_Id.Value)).ToList();

            var days = await _dayLockRepository.GetAll();

            var model = new MonthAndDayLockModel();
            model.Months = filteredMonths;
            model.Days = days;

            return model;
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
            bool exist = true;
            var obj = await _dBRepository.GetSingle(x => x.User_Id == userId);
            if (obj == null)
            {
                obj = new MonthLock();
                exist = false;
            }
            obj.For_All = false;
            obj.User_Id = userId;
            obj.UntilDate = monthLockModel.UntilDate;

            if (!exist) await _dBRepository.Add(obj);
            else await _dBRepository.Update(obj);
        }

        private async Task addForAllLock(MonthLockModel monthLockModel)
        {
            if (monthLockModel.UntilDate != null)
            {
                if (monthLockModel.For_All)
                {
                    bool exist = true;
                    var obj = await _dBRepository.GetSingle(x => x.For_All == true);
                    if (obj == null)
                    {
                        obj = new MonthLock();
                        exist = false;
                    }

                    obj.For_All = true;
                    obj.User_Id = null;
                    obj.UntilDate = monthLockModel.UntilDate;

                    if (!exist) await _dBRepository.Add(obj);
                    else await _dBRepository.Update(obj);
                }
                else
                {
                    var obj = await _dBRepository.GetSingle(x => x.For_All == true);
                    if (obj != null)
                    {
                        await _dBRepository.Delete(obj);
                    }
                }
            }
        }

        private async Task deleteMonthLock(int userId)
        {
            var obj = await _dBRepository.GetSingle(x => x.User_Id == userId);
            if (obj != null)
            {
                await _dBRepository.Delete(obj);
            }
        }

        private async Task<bool> shouldAddOrRemoveMonthLock(int userId, DateTime untilDate)
        {
            // Return true if lock, false if unlock
            var obj = await _dBRepository.GetSingle(x => x.User_Id == userId);
            if (obj != null && obj.UntilDate != null)
            {
                if (untilDate.Date == obj.UntilDate.Value.AddDays(-1).Date)
                {
                    return false;
                }
            }
            return true;
        }

        private async Task<bool> addOrRemoveDayLock(DateTime specificDate)
        {
            bool isLock = false;
            var obj = await _dayLockRepository.GetSingle(x => x.Date == specificDate);
            var forAllObj = await _dBRepository.GetSingle(x => x.For_All == true);

            bool isBeforeOrSameAsUntilDate = false;
            if (forAllObj != null)
            {
                isBeforeOrSameAsUntilDate = forAllObj.UntilDate.HasValue && specificDate.Date <= forAllObj.UntilDate.Value.Date;
                isLock = !isBeforeOrSameAsUntilDate;
            }

            
            if (obj == null)
            {
                obj = new DayLock();
                obj.Date = specificDate;
                obj.IsLock = forAllObj != null ? isLock : true;
                await _dayLockRepository.Add(obj);
                return forAllObj != null ? isLock : true;
            } else
            {
                obj.IsLock = !obj.IsLock;
                await _dayLockRepository.Update(obj);
                return (bool)obj.IsLock;
            }
        }

        private async Task<bool> resetDayLock(DateTime date)
        {
            if (date != null) return await _dayLockRepository.DeleteMultiple(x => x.Date <= date);
            else return await _dayLockRepository.DeleteMultiple(x => x.Date != null);
        }

        [HttpPost]
        [Route("lock_or_unlock_for_users")]
        public async Task<MonthLockModel> LockForUsers(MonthLockModel monthLockModel)
        {
            List<int> userIds = new List<int>();

            await addForAllLock(monthLockModel);

            if (monthLockModel.For_All || monthLockModel.SpecificDate != null)
            {
                var allUsers = await _usersRepository.GetAll();
                if (allUsers != null && allUsers.Any())
                {
                    userIds = allUsers.Select(x => x.Id).ToList();
                }
            }
            else
            {
                if (monthLockModel.Users != null && monthLockModel.Users.Any())
                {
                    userIds = monthLockModel.Users;
                }
            }

            bool globalShouldLock = false;
            int shouldLockCount = 0;
            int shouldNotLockCount = 0;
            if (monthLockModel.For_All)
            {
                foreach (int userId in userIds)
                {
                    bool shouldLock = await shouldAddOrRemoveMonthLock(userId, (DateTime)monthLockModel.UntilDate);
                    if (shouldLock) shouldLockCount++;
                    else shouldNotLockCount++;
                }
                // shouldLock = number of users that needs to lock
                // shouldNotLockCount = number of users that needs to unlock
                // if shouldLockCount is greater than or equal to shouldNotLockCount, override all records to lock all records, and vise versa
                globalShouldLock = shouldLockCount >= shouldNotLockCount;
            }

            if (userIds.Any())
            {
                if (monthLockModel.UntilDate != null)
                {
                    foreach (int userId in userIds)
                    {
                        bool shouldLock = false;
                        if (monthLockModel.For_All)
                        {
                            shouldLock = globalShouldLock;
                            await resetDayLock((DateTime)monthLockModel.UntilDate);
                        }
                        else
                        {
                            shouldLock = await shouldAddOrRemoveMonthLock(userId, (DateTime)monthLockModel.UntilDate);
                        }
                        monthLockModel.IsLock = shouldLock;

                        if (shouldLock)
                        {
                            await addNewMonthLock(monthLockModel, userId);
                        }
                        else
                        {
                            await deleteMonthLock(userId);
                        }
                    }

                    // Remove For_All if For_All is selected and globalShouldLock is false
                    if (monthLockModel.For_All && !globalShouldLock)
                    {
                        var obj = await _dBRepository.GetSingle(x => x.For_All == true);
                        if (obj != null)
                        {
                            await _dBRepository.Delete(obj);
                        }
                    }
                }
                else
                {
                    if (monthLockModel.SpecificDate != null)
                    {
                        bool islock = await addOrRemoveDayLock((DateTime)monthLockModel.SpecificDate);
                        monthLockModel.IsLock = islock;
                    }
                }
            }

            return monthLockModel;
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