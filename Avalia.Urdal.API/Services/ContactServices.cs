
using AutoMapper;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.CustomerPortalModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class ContactServices : IContactServices
    {

        private readonly IDBRepository<User> _usersRepository;
        private readonly IAuthServices _authServices;
        private readonly IAdminDBRepository<Tenant> _tenantsRepository;
        private readonly IAdminDBRepository<SystemUser> _systemUserRepository;
        private readonly IPasswordResetServices _passwordResetServices;
        private readonly IMapper _mapper;
        public ContactServices(
                                IDBRepository<User> usersRepository,
                                IAuthServices authServices,
                                IAdminDBRepository<Tenant> tenantsRepository,
                                IPasswordResetServices passwordResetServices,
                                IAdminDBRepository<SystemUser> systemUserRepository,
                                IMapper mapper
                                )
        {
            _usersRepository = usersRepository;
            _authServices = authServices;
            _tenantsRepository = tenantsRepository;
            _passwordResetServices = passwordResetServices;
            _systemUserRepository = systemUserRepository;
            _mapper = mapper;
        }
        public async Task<bool> CreateOrUpdateCustomerPortalUser(Contact contactObj)
        {
            if (contactObj == null) return false;
            var isUserCreated = false;

            var isUserExists = false;
            PortalUserLogin obj = new PortalUserLogin();
            if (isUserExists)
            {
                var customerIds = new List<int>();
                if (!string.IsNullOrEmpty(obj.CustomerIds))
                {
                    customerIds = JsonConvert.DeserializeObject<List<int>>(obj.CustomerIds);
                }
                customerIds.Add(contactObj.Customer_Id);
                obj.CustomerIds = JsonConvert.SerializeObject(customerIds);
                // obj = await _dBRepository.Update(obj); will be Digitool Customer portal db
            }
            else
            {
                obj.Name = $"{contactObj.FirstName} {contactObj.LastName}";
                obj.UserName = contactObj.Email;
                obj.Email = contactObj.Email;
                obj.Phone = contactObj.MobilePhone;
                var customerIds = new List<int> { contactObj.Customer_Id };
                obj.CustomerIds = JsonConvert.SerializeObject(customerIds);
                if (string.IsNullOrEmpty(obj.Phone) && !string.IsNullOrEmpty(contactObj.Telephone)) obj.Phone = contactObj.Telephone;
                string domain = _authServices.GetDomain();
                var tenant = await _tenantsRepository.GetSingle(x => x.Domain == domain);
                if (obj != null && !string.IsNullOrEmpty(obj.UserName))
                {
                    var otp = CommonHelper.GenerateCode();
                    obj.Password = otp;
                    var tenants = new List<string>();
                    tenants.Add(tenant.CustomerSubDomain);
                    obj.Tenants = JsonConvert.SerializeObject(tenants);

                    obj.UserName = obj.UserName.Trim();
                    obj.Email = obj.Email.Trim();
                    obj.IsActive = true;

                    // obj = await _dBRepository.Add(obj); will be Digitool Customer portal db

                    var systemUserObj = _mapper.Map<SystemUser>(obj);
                    _passwordResetServices.SendPasswordSetLink(systemUserObj, false, true);
                    obj.Password = "*******";


                    systemUserObj.IsCustomerUser = true;
                    await _systemUserRepository.Add(systemUserObj);
                    // Add user in tenant
                    var userObj = _mapper.Map<User>(systemUserObj);
                    userObj.Is_Active = true;
                    await _usersRepository.Add(userObj);
                }
            }
            return isUserCreated;
        }

        public void InactiveCustomerPortalUser(Contact contactObj)
        {
            if (contactObj == null) return;
            // read user by username and make isactive false and update
        }
    }
}