using AutoMapper;
using Avalia.Urdal.BLL.Interfaces;
using Avalia.Urdal.Cache;
using Avalia.Urdal.Cache.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL
{
    public class UserServices : IUserServices
    {

        private readonly IDBRepository<User> _dBRepository;
        private readonly IDBRepository<MonthLock> _monthLockRepository;
        private readonly IAdminDBRepository<SystemUser> _systemUsersRepository;
        private readonly IAdminDBRepository<Tenant> _tenantRepository;
        private readonly ICacheServices<User> _cacheServices;
        private readonly ICacheServices<ActiveUserModel> _cacheServicesForActiveUserModel;
        private readonly IMapper _mapper;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;

        public UserServices(
            IDBRepository<User> dBRepository,
            IDBRepository<MonthLock> monthLockRepository,
            IAdminDBRepository<SystemUser> systemUsersRepository,
            IAdminDBRepository<Tenant> tenantRepository,
            ICacheServices<User> cacheServices,
            ICacheServices<ActiveUserModel> cacheServicesForActiveUserModel,
            IDBBackgroundActionsManager backgroundActionsManager,
            IConnectionStringProvider connectionStringProvider,
            IMapper mapper)
        {
            _dBRepository = dBRepository;
            _systemUsersRepository = systemUsersRepository;
            _tenantRepository = tenantRepository;
            _cacheServices = cacheServices;
            _backgroundActionsManager = backgroundActionsManager;
            _cacheServicesForActiveUserModel = cacheServicesForActiveUserModel;
            _connectionStringProvider = connectionStringProvider;
            _mapper = mapper;
            _monthLockRepository = monthLockRepository;
        }

        public UserServices(IConfiguration configuration, 
                            IDBBackgroundActionsManager backgroundActionsManager, 
                            IMapper mapper, 
                            IRedisConnectionManager redisConnectionManager, 
                            IConnectionStringProvider connectionStringProvider,
                            Tenant tenant)
        {
            _mapper = mapper;
            
            _systemUsersRepository = new AdminDBRepository<SystemUser>(configuration);
            _tenantRepository = new AdminDBRepository<Tenant>(configuration);

            _backgroundActionsManager = backgroundActionsManager;
            _connectionStringProvider = connectionStringProvider;
            _dBRepository = new DBRepository<User>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _monthLockRepository = new DBRepository<MonthLock>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _cacheServices = new CacheServices<User>(tenant.Domain, configuration, redisConnectionManager);
            _cacheServicesForActiveUserModel = new CacheServices<ActiveUserModel>(tenant.Domain, configuration, redisConnectionManager);
        }

        public async Task<IEnumerable<User>> GetAll()
        {
            //read from cache
            var cacheResult = await _cacheServices.GetListAsync();
            if (cacheResult != null && cacheResult.Count > 0)
            {
                return cacheResult;
            }
            //if nothing from found from cache, then read from DB
            var dbResults = await _dBRepository.GetAll();
            //store on cache before return to client
            await _cacheServices.SetListAsync(dbResults);
            return dbResults;
        }

        public async Task<IEnumerable<ActiveUserModel>> GetAllActiveUsers()
        {
            //read from cache
            var cacheResult = await _cacheServicesForActiveUserModel.GetListAsync();
            if (cacheResult != null && cacheResult.Count > 0)
            {
                return cacheResult;
            }
            //if nothing from found from cache, then read from DB
            var activeUsers = await _dBRepository.GetMultiple(x => x.Is_Active != null && (bool)x.Is_Active);
            activeUsers = activeUsers.OrderBy(x => x.Name).ToList();

            List<ActiveUserModel> activeUserModels = new List<ActiveUserModel>();
            foreach (var item in activeUsers)
            {
                activeUserModels.Add(_mapper.Map<ActiveUserModel>(item));
            }
            //store on cache before return to client
            await _cacheServicesForActiveUserModel.SetListAsync(activeUserModels);
            return activeUserModels;
        }

        public async Task<User> GetById(int id)
        {
            return await _dBRepository.GetById(id);
        }

        [HttpPost]
        public async Task<User> Add(User obj)
        {
            var newObj = await _dBRepository.Add(obj);

            await addNewUserToLockMonthOnCalendarWhenLocked(newObj);

            //delete cache
            await ClearCache();

            return newObj;
        }

        public async Task<User> Update(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                var newObj = await _dBRepository.Update(obj, parameters);

                //delete cache
                await ClearCache();

                return newObj;
            }
            else
            {
                return null;
            }
        }

        public async Task<User> Update(User obj)
        {
            var newObj = await _dBRepository.Update(obj);

            //delete cache
            await ClearCache();

            return newObj;
        }

        public async Task<User> Update(User obj, [FromBody] Dictionary<string, object> parameters)
        {
            var newObj = await _dBRepository.Update(obj, parameters);

            //delete cache
            await ClearCache();
            return newObj;
        }

        public async Task<ActionResult<bool>> Delete(int id, string domain = null)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                var response = await _dBRepository.Delete(obj);

                // delete domain in admindb
                await DeleteUserTenant(obj.UserName, domain);

                //delete cache
                await ClearCache();

                return response;
            }
            else
            {
                return false;
            }
        }

        public async Task<ActionResult<bool>> Delete(User obj, string domain = null)
        {
            if (obj != null)
            {
                var response = await _dBRepository.Delete(obj);

                // delete domain in admindb
                await DeleteUserTenant(obj.UserName, domain);

                //delete cache
                await ClearCache();

                return response;
            }
            else
            {
                return false;
            }
        }

        public async Task<bool> DeleteMultiple(MultipleIntIds ids, string domain = null)
        {
            if (ids != null && ids.ids != null)
            {
                var users = await _dBRepository.GetMultiple(x => ids.ids.Contains(x.Id));
                var response = await _dBRepository.DeleteMultiple(x => ids.ids.Contains(x.Id));

                // delete domain in admindb
                foreach (var user in users)
                {
                    await DeleteUserTenant(user.UserName, domain);
                }

                //delete cache
                await ClearCache();

                return response;
            }
            else
            {
                return false;
            }
        }

        private async Task DeleteUserTenant(string userName, string domain = null)
        {
            if (!string.IsNullOrEmpty(domain) && !string.IsNullOrEmpty(userName))
            {
                var tenantObj = await _tenantRepository.GetSingle(x => x.Domain == domain);
                var systemUserObj = await _systemUsersRepository.GetSingle(x => !string.IsNullOrEmpty(x.UserName) && x.UserName.ToLower().Trim() == userName.ToLower().Trim());
                if (tenantObj != null && systemUserObj != null)
                {
                    var listOfDomains = JsonConvert.DeserializeObject<List<string>>(systemUserObj.Tenants);
                    if(listOfDomains != null && listOfDomains.Count > 0 && listOfDomains.Contains(tenantObj.CustomerSubDomain))
                    {
                        listOfDomains.Remove(tenantObj.CustomerSubDomain);

                        systemUserObj.Tenants = JsonConvert.SerializeObject(listOfDomains);
                        await _systemUsersRepository.Update(systemUserObj);
                    }
                }
            }
        }

        private async Task addNewUserToLockMonthOnCalendarWhenLocked(User user)
        {
            if (user.Is_Active == true && user.IsCustomerUser != true && user.IsSystemUser != true)
            {
                var existingObjs = await _monthLockRepository.GetMultiple(x => x.For_All);
                if (existingObjs != null && existingObjs.Any())
                {
                    foreach (var obj in existingObjs)
                    {
                        MonthLock monthLock = new MonthLock();
                        monthLock.For_All = false;
                        monthLock.Month = obj.Month;
                        monthLock.Year = obj.Year;
                        monthLock.User_Id = user.Id;
                        await _monthLockRepository.Add(monthLock);
                    }
                }
            }
        }

        private async Task ClearCache()
        {
            await _cacheServices.DeleteKey();
            await _cacheServicesForActiveUserModel.DeleteKey();
        }
    }
}
