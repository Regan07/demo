
using AutoMapper;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.CustomerPortalModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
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
        // Customer portal
        private readonly ICustomerPortalDBRepository<PortalUserLogin> _customerPortalUserRepository;
        public ContactServices(
                                IDBRepository<User> usersRepository,
                                IAuthServices authServices,
                                IAdminDBRepository<Tenant> tenantsRepository,
                                IPasswordResetServices passwordResetServices,
                                IAdminDBRepository<SystemUser> systemUserRepository,
                                IMapper mapper,
                                ICustomerPortalDBRepository<PortalUserLogin> customerPortalUserRepository
                                )
        {
            _usersRepository = usersRepository;
            _authServices = authServices;
            _tenantsRepository = tenantsRepository;
            _passwordResetServices = passwordResetServices;
            _systemUserRepository = systemUserRepository;
            _mapper = mapper;
            _customerPortalUserRepository = customerPortalUserRepository;
        }
        public async Task<bool> CreateOrUpdateCustomerPortalUser(Contact contactObj)
        {
            //disabling this functionality for now 15.3.2024
            // return false;

            if (contactObj == null) return false;
            
            var isUserCreated = false;

            var customerPortalUser = await _customerPortalUserRepository.GetSingle(x => !string.IsNullOrEmpty(x.UserName) && x.UserName.ToLower() == contactObj.Email.ToLower());
            if (customerPortalUser != null)
            {
                var customerIds = new List<int>();
                if (!string.IsNullOrEmpty(customerPortalUser.CustomerIds))
                {
                    customerIds = JsonConvert.DeserializeObject<List<int>>(customerPortalUser.CustomerIds);
                }
                if (customerIds != null && !customerIds.Contains(contactObj.Customer_Id))
                {
                    customerIds.Add(contactObj.Customer_Id);
                }
                if (customerIds != null && customerIds.Any())
                {
                    customerPortalUser.IsActive = true;
                }
                customerPortalUser.CustomerIds = JsonConvert.SerializeObject(customerIds);
                await _customerPortalUserRepository.Update(customerPortalUser);
            }
            else
            {
                customerPortalUser = new PortalUserLogin();
                customerPortalUser.Name = $"{contactObj.FirstName} {contactObj.LastName}";
                customerPortalUser.UserName = contactObj.Email;
                customerPortalUser.Email = contactObj.Email;
                customerPortalUser.Phone = contactObj.MobilePhone;
                if (contactObj.Customer_Id != 0)
                {
                    var customerIds = new List<int> { contactObj.Customer_Id };
                    customerPortalUser.CustomerIds = JsonConvert.SerializeObject(customerIds);
                }
                if (string.IsNullOrEmpty(customerPortalUser.Phone) && !string.IsNullOrEmpty(contactObj.Telephone)) customerPortalUser.Phone = contactObj.Telephone;
                string domain = _authServices.GetDomain();
                var tenant = await _tenantsRepository.GetSingle(x => x.Domain == domain);
                if (customerPortalUser != null && !string.IsNullOrEmpty(customerPortalUser.UserName))
                {
                    var otp = CommonHelper.GenerateCode();
                    customerPortalUser.Password = otp;
                    var tenants = new List<string>();
                    tenants.Add(tenant.CustomerSubDomain);
                    customerPortalUser.Tenants = JsonConvert.SerializeObject(tenants);

                    customerPortalUser.UserName = customerPortalUser.UserName.Trim();
                    customerPortalUser.Email = customerPortalUser.Email.Trim();
                    customerPortalUser.IsActive = true;

                    var systemUserObj = _mapper.Map<SystemUser>(customerPortalUser);
                    await _passwordResetServices.SendPasswordSetLink(systemUserObj, false, true);

                    customerPortalUser = await _customerPortalUserRepository.Add(customerPortalUser);

                    // check the username in system user and user table and throw exception
                    var systemUser = await _systemUserRepository.GetSingle(x => !string.IsNullOrEmpty(x.UserName) && x.UserName.ToLower() == contactObj.Email.ToLower());
                    if (systemUser != null)
                    {
                        systemUser.IsCustomerUser = true;
                        
                        var systemUsertenants = new List<string>();

                        try
                        {
                            systemUsertenants = JsonConvert.DeserializeObject<List<string>>(systemUser.Tenants);
                        }catch
                        {
                            systemUsertenants = new List<string>();
                        }

                        if (!systemUsertenants.Contains(tenant.CustomerSubDomain))
                        {
                            systemUsertenants.Add(tenant.CustomerSubDomain);
                        }

                        systemUser.Tenants = JsonConvert.SerializeObject(systemUsertenants);

                        // Make flag IsCustomUser to true
                        await _systemUserRepository.Update(systemUser);
                    } else
                    {
                        systemUserObj.IsCustomerUser = true;
                        // Save user in Admin Tenant's system user
                        systemUserObj = await _systemUserRepository.Add(systemUserObj);
                    }
                    var user = await _usersRepository.GetSingle(x => !string.IsNullOrEmpty(x.UserName) && x.UserName.ToLower() == contactObj.Email.ToLower()); ;
                    if (user == null)
                    {
                        // Save user in customer domain's user
                        var userObj = _mapper.Map<User>(systemUserObj);
                        userObj.Is_Active = true;
                        userObj.IsCustomerUser = true;
                        userObj.Initial = CommonHelper.GetInitialFromName(userObj.Name);
                        await _usersRepository.Add(userObj);
                    }
                    isUserCreated = true;
                }
            }
            return isUserCreated;
        }

        public async void InactiveCustomerPortalUser(Contact contactObj)
        {
            if (contactObj == null) return;
            var customerPortalUser = await _customerPortalUserRepository.GetSingle(x => !string.IsNullOrEmpty(x.UserName) && x.UserName.ToLower() == contactObj.Email.ToLower());
            if (customerPortalUser != null)
            {
                var customerIds = new List<int>();
                if (!string.IsNullOrEmpty(customerPortalUser.CustomerIds))
                {
                    try
                    {
                        customerIds = JsonConvert.DeserializeObject<List<int>>(customerPortalUser.CustomerIds);
                    }
                    catch
                    {
                        customerIds = new List<int>();
                    }

                }
                
                customerIds = customerIds.Where(x => x != contactObj.Customer_Id).ToList();
                
                customerPortalUser.CustomerIds = JsonConvert.SerializeObject(customerIds);
                
                if (!customerIds.Any())
                {
                    customerPortalUser.IsActive = false;
                }
                
                customerPortalUser = await _customerPortalUserRepository.Update(customerPortalUser);
                
                await _customerPortalUserRepository.Update(customerPortalUser);
            }
        }

        public async Task<bool> DeleteCustomerPortalUser(Contact contactObj)
        {
            // return false;
            var isUserDeleted = false;
            if (contactObj == null || string.IsNullOrEmpty(contactObj.Email)) return isUserDeleted;
            var customerPortalUser = await _customerPortalUserRepository.GetSingle(x => !string.IsNullOrEmpty(x.UserName) && x.UserName.ToLower() == contactObj.Email.ToLower());
            if (customerPortalUser != null)
            {
                var customerIds =  new List<int>();
                if (!string.IsNullOrEmpty(customerPortalUser.CustomerIds))
                {
                    try
                    {
                        customerIds = JsonConvert.DeserializeObject<List<int>>(customerPortalUser.CustomerIds);
                    } 
                    catch
                    {
                        customerIds = new List<int>();
                    }

                }

                customerIds = customerIds.Where(x => x != contactObj.Customer_Id).ToList();

                customerPortalUser.CustomerIds = JsonConvert.SerializeObject(customerIds);

                if (!customerIds.Any())
                {
                    customerPortalUser.IsActive = false;
                }

                customerPortalUser = await _customerPortalUserRepository.Update(customerPortalUser);
                
                if (!customerIds.Any())
                {
                    await _customerPortalUserRepository.Delete(customerPortalUser);
                    var systemUser = await _systemUserRepository.GetSingle(x => !string.IsNullOrEmpty(x.UserName) && x.UserName.ToLower() == customerPortalUser.UserName.ToLower());
                    if (systemUser != null)
                    {
                        systemUser.IsCustomerUser = false;
                        await _systemUserRepository.Update(systemUser);
                    }
                }

                isUserDeleted = true;
            }
            return isUserDeleted;
        }


    }
}