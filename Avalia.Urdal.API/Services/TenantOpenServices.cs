using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.AdminModels;
using System.Linq;
using Avalia.Urdal.API.Services.Interfaces;

namespace Avalia.Urdal.API.Services
{
    public class TenantOpenServices : ITenantOpenServices
    {
        private readonly IAdminDBRepository<Tenant> _tenantsRepository;

        public TenantOpenServices(IAdminDBRepository<Tenant> tenantsRepository)
        {
            _tenantsRepository = tenantsRepository;
        }

        public async Task<string> GetCorrectSubDomainOfTenant(string customerDomain, List<string> listOfDomains)
        {
            string customerSubDomain = string.Empty;

            //need to get all tenants with same domain and get the subdomain
            var tenantsWithSameCustomerDomain = await _tenantsRepository.GetMultiple(x => x.CustomerDomain.ToLower() == customerDomain.ToLower());

            var subDomains = tenantsWithSameCustomerDomain.Select(x => x.CustomerSubDomain).ToList();

            foreach (var item in subDomains)
            {
                if (listOfDomains.Contains(item, StringComparer.OrdinalIgnoreCase))
                {
                    customerSubDomain = item;
                    break;
                }
            }
            if (string.IsNullOrEmpty(customerSubDomain))
            {
                customerSubDomain = listOfDomains.FirstOrDefault();
            }
            return customerSubDomain;
        }
    }
}
