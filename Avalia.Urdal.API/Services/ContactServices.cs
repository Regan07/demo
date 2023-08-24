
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

        private readonly IDBRepository<Contact> _contactRepository;
        private readonly IAuthServices _authServices;
        private readonly IAdminDBRepository<Tenant> _tenantsRepository;
        private readonly IPasswordResetServices _passwordResetServices;
        private readonly IMapper _mapper;
        public ContactServices(
                                IDBRepository<Contact> contactRepository,
                                IAuthServices authServices,
                                IAdminDBRepository<Tenant> tenantsRepository,
                                IPasswordResetServices passwordResetServices,
                                IMapper mapper
                                )
        {
            _contactRepository = contactRepository;
            _authServices = authServices;
            _tenantsRepository = tenantsRepository;
            _passwordResetServices = passwordResetServices;
            _mapper = mapper;
        }
        public async Task<bool> CreateCustomerPortalUser(Contact contactObj)
        {
            var isUserCreated = false;

            PortalUserLogin obj = new PortalUserLogin();
            obj.Name = $"{contactObj.FirstName} {contactObj.LastName}";
            obj.UserName = contactObj.Email;
            obj.Email = contactObj.Email;
            obj.Phone = contactObj.MobilePhone;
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

                var systemUserObj = _mapper.Map<SystemUser>(obj);
                // obj = await _dBRepository.Add(obj); will be Digitool Customer portal db
                
                _passwordResetServices.SendPasswordSetLink(systemUserObj, false, true);
                obj.Password = "*******";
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