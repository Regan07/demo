
using AutoMapper;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.CustomerPortalModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.IdentityModel.Tokens;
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
            if (contactObj == null) return false;

            if (string.IsNullOrEmpty(contactObj.Email)) return false;

            var isUserCreated = false;


            string domain = _authServices.GetDomain();
            var tenant = await _tenantsRepository.GetSingle(x => x.Domain == domain);
            var email = contactObj.Email.ToLower().Trim();

            if (tenant == null) return false;

            var customerPortalUser = await _customerPortalUserRepository.GetSingle(x => !string.IsNullOrEmpty(x.UserName) && x.UserName.ToLower() == email);

            var sendPasswordResetMail = false;

            if (customerPortalUser != null)
            {
                var customerPortalAvailableTenants = parseListOfObject<PortalUserAvailableTenant>(customerPortalUser.AvailableTenants);

                var customerPortalAvailableTenantsClone = CommonHelper.Clone(customerPortalAvailableTenants);

                var activeTenantIndex = customerPortalAvailableTenants.FindIndex(x => x.TenantSubDomain.ToLower() == tenant.CustomerSubDomain.ToLower());

                if (activeTenantIndex >= 0)
                {
                    var customerIds = customerPortalAvailableTenants[activeTenantIndex].CustomerIds;

                    if (customerIds == null) customerIds = new List<int>();

                    if (customerIds != null && !customerIds.Contains(contactObj.Customer_Id))
                    {
                        customerIds.Add(contactObj.Customer_Id);
                    }

                }
                else
                {
                    customerPortalAvailableTenants.Add(new PortalUserAvailableTenant()
                    {
                        TenantSubDomain = tenant.CustomerSubDomain,
                        CustomerIds = new List<int> { contactObj.Customer_Id }
                    });
                }

                customerPortalUser.AvailableTenants = JsonConvert.SerializeObject(customerPortalAvailableTenants);
                customerPortalUser = await _customerPortalUserRepository.Update(customerPortalUser);

                // #25437
                sendPasswordResetMail = canSendPasswordResetMail(customerPortalAvailableTenantsClone);
            }
            else
            {
                customerPortalUser = new PortalUserLogin()
                {
                    Name = $"{contactObj.FirstName} {contactObj.LastName}",
                    UserName = email,
                    Email = email,
                    Phone = contactObj.MobilePhone,
                    Password = CommonHelper.GenerateCode(),
                    IsActive = true
                };

                if (string.IsNullOrEmpty(customerPortalUser.Phone) && !string.IsNullOrEmpty(contactObj.Telephone)) customerPortalUser.Phone = contactObj.Telephone;

                if (customerPortalUser != null && !string.IsNullOrEmpty(customerPortalUser.UserName))
                {
                    var tenants = new List<PortalUserAvailableTenant>();
                    tenants.Add(new PortalUserAvailableTenant()
                    {
                        TenantSubDomain = tenant.CustomerSubDomain,
                        CustomerIds = new List<int> { contactObj.Customer_Id }
                    });
                    customerPortalUser.AvailableTenants = JsonConvert.SerializeObject(tenants);

                    customerPortalUser = await _customerPortalUserRepository.Add(customerPortalUser);

                    isUserCreated = true;

                }
                
                sendPasswordResetMail = true;
            }

            var systemUserObj = await syncSystemUser(email, tenant.CustomerSubDomain, customerPortalUser, sendPasswordResetMail);

            var user = await syncUser(email, systemUserObj);

            return isUserCreated;
        }

        private async Task<SystemUser> syncSystemUser(string email, string customerSubDomain, PortalUserLogin customerPortalUser, bool sendPasswordResetMail)
        {
            // check the username in system user and user table and throw exception
            var systemUser = await _systemUserRepository.GetSingle(x => !string.IsNullOrEmpty(x.UserName) && x.UserName.ToLower() == email);
            if (systemUser != null)
            {
                systemUser.IsCustomerUser = true;

                var customerPortalAvailableTenants = parseListOfObject<PortalUserAvailableTenant>(customerPortalUser.AvailableTenants);

                var customerPortalUserTenants = customerPortalAvailableTenants.Select(x => x.TenantSubDomain).ToList();

                var systemUserTenants = parseListOfObject<string>(systemUser.Tenants);

                if (customerPortalUserTenants != null && customerPortalUserTenants.Any())
                {
                    foreach (var customerPortalUserTenant in customerPortalUserTenants)
                    {
                        if (!systemUserTenants.Contains(customerPortalUserTenant))
                        {
                            systemUserTenants.Add(customerPortalUserTenant);
                        }
                    }
                }

                systemUser.Tenants = JsonConvert.SerializeObject(systemUserTenants);

                systemUser = await _systemUserRepository.Update(systemUser);

                // #25437
                if (sendPasswordResetMail)
                {
                    await generateAndSendNewPassword(customerPortalUser);
                }
            }
            else
            {
                var systemUserObj = _mapper.Map<SystemUser>(customerPortalUser);

                await _passwordResetServices.SendPasswordSetLink(systemUserObj, false, true);

                systemUserObj.Tenants = JsonConvert.SerializeObject(new List<string>() { customerSubDomain });

                systemUserObj.IsCustomerUser = true;

                systemUser = await _systemUserRepository.Add(systemUserObj);
            }

            return systemUser;
        }

        private bool canSendPasswordResetMail(List<PortalUserAvailableTenant> availableTenants)
        {
            var generateAndSendNewPassword = false;
            if (availableTenants != null && availableTenants.Any())
            {

                var hasAtleastOneCustomerInAnyTenant = availableTenants.Any(x => x.CustomerIds != null && x.CustomerIds.Any());

                generateAndSendNewPassword = hasAtleastOneCustomerInAnyTenant ? false : true;
            }
            else
            {
                generateAndSendNewPassword = true;
            }

            return generateAndSendNewPassword;
        }

        private async Task<bool> generateAndSendNewPassword(PortalUserLogin customerPortalUser)
        {
            customerPortalUser.Password = CommonHelper.GenerateCode();

            customerPortalUser = await _customerPortalUserRepository.Update(customerPortalUser);

            var systemUserObj = _mapper.Map<SystemUser>(customerPortalUser);

            await _passwordResetServices.SendPasswordSetLink(systemUserObj, false, true);

            return true;
        }

        private async Task<User> syncUser(string email, SystemUser systemUserObj)
        {
            var user = await _usersRepository.GetSingle(x => !string.IsNullOrEmpty(x.UserName) && x.UserName.ToLower() == email);
            if (user == null)
            {
                // Save user in customer domain's user
                var userObj = _mapper.Map<User>(systemUserObj);
                userObj.Is_Active = true;
                userObj.IsCustomerUser = true;
                userObj.IsNotDigitoolUser = true;
                userObj.Initial = CommonHelper.GetInitialFromName(userObj.Name);
                await _usersRepository.Add(userObj);
            }
            else
            {
                user.IsCustomerUser = true;
                user = await _usersRepository.Update(user);
            }

            return user;
        }

        public async Task<bool> RemoveCustomerPortalAccess(Contact contactObj)
        {
            // return false;
            var isUserDeleted = false;
            if (contactObj == null || string.IsNullOrEmpty(contactObj.Email)) return isUserDeleted;

            var email = contactObj.Email.ToLower().Trim();

            var customerPortalUser = await _customerPortalUserRepository.GetSingle(x => !string.IsNullOrEmpty(x.UserName) && x.UserName.ToLower() == email);

            string domain = _authServices.GetDomain();
            var tenant = await _tenantsRepository.GetSingle(x => x.Domain == domain);

            if (customerPortalUser != null)
            {
                var customerPortalAvailableTenants = parseListOfObject<PortalUserAvailableTenant>(customerPortalUser.AvailableTenants);

                if (customerPortalAvailableTenants != null && customerPortalAvailableTenants.Any())
                {
                    var activeTenantIndex = customerPortalAvailableTenants.FindIndex(x => x.TenantSubDomain.ToLower() == tenant.CustomerSubDomain.ToLower());

                    if (activeTenantIndex >= 0)
                    {
                        var activeTenant = customerPortalAvailableTenants[activeTenantIndex];

                        var customerIds = activeTenant.CustomerIds;
                        
                        if (customerIds != null && customerIds.Any())
                        {
                            customerIds = customerIds.Where(x => x != contactObj.Customer_Id).ToList();

                            activeTenant.CustomerIds = customerIds;

                            customerPortalAvailableTenants[activeTenantIndex] = activeTenant;

                        }
                    }

                    customerPortalAvailableTenants = customerPortalAvailableTenants.Where(x => x.CustomerIds != null && x.CustomerIds.Any()).ToList();

                    customerPortalUser.AvailableTenants = JsonConvert.SerializeObject(customerPortalAvailableTenants);

                    customerPortalUser = await _customerPortalUserRepository.Update(customerPortalUser);
                }

                isUserDeleted = true;
            }
            return isUserDeleted;
        }

        private List<T> parseListOfObject<T>(string value)
        {
            var customerPortalAvailableTenants = new List<T>();
            try
            {
                if (!string.IsNullOrEmpty(value))
                {
                    customerPortalAvailableTenants = JsonConvert.DeserializeObject<List<T>>(value);
                }
            }
            catch
            {
                customerPortalAvailableTenants = new List<T>();
            }

            return customerPortalAvailableTenants;
        }
    }
}