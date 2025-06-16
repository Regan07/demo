using Avalia.Urdal.API.Services.Integration.Shopify.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;

namespace Avalia.Urdal.API.Services.Integration.Shopify
{
    public class ShopifyCustomerHelperServices : IShopifyCustomerHelperServices
    {
        private readonly IDBRepository<Contact> _contactRepository;
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IShopifyHelperServices _shopifyHelperServices;
        private readonly IAuthServices _authServices;

        private readonly ILoggerManager _loggerManager;
        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;

        public ShopifyCustomerHelperServices(
            IDBRepository<Contact> contactRepository,
            IDBRepository<Customer> customerRepository,
            IShopifyHelperServices shopifyHelperServices,
            IAuthServices authServices,
            ILoggerManager loggerManager,
            IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider,
            IDBBackgroundActionsManager backgroundActionsManager)
        {
            _contactRepository = contactRepository;
            _customerRepository = customerRepository;
            _shopifyHelperServices = shopifyHelperServices;

            _authServices = authServices;
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _loggerManager = loggerManager;
        }

        public async Task<Contact> CreateOrUpdateCustomerAsContact(DAL.Models.Customer nosoCustomer, bool dontUpdate = false)
        {
            Contact privateContact = new Contact();
            if (nosoCustomer.PrivateContactId != null && nosoCustomer.PrivateContactId > 0)
            {
                var contactObj = await _contactRepository.GetById(nosoCustomer.PrivateContactId ?? 0);
                if (contactObj != null)
                {
                    privateContact = contactObj;
                }
            }


            if (privateContact.Id == 0)
            {
                var nameProps = nosoCustomer.Name.Split(" ");

                if (nameProps.Any())
                {
                    privateContact.FirstName = nameProps[0];

                    if (nameProps.Length > 2)
                    {
                        privateContact.LastName = nameProps[1];
                    }
                }

                privateContact.MobilePhone = nosoCustomer.Phone;

                privateContact.Email = nosoCustomer.Email;

                privateContact.Customer_Id = nosoCustomer.Id;

                privateContact.IsActive = true;

                privateContact = await _contactRepository.Add(privateContact);

                nosoCustomer.PrivateContactId = privateContact.Id;

                await _customerRepository.Update(nosoCustomer);
            }
            else
            {
                if (dontUpdate)
                {
                    return privateContact;
                }

                var nameProps = nosoCustomer.Name.Split(" ");

                if (nameProps.Any())
                {
                    privateContact.FirstName = nameProps[0];

                    if (nameProps.Length > 1)
                    {
                        privateContact.LastName = nameProps[1];
                    }
                }

                privateContact.MobilePhone = nosoCustomer.Phone;

                privateContact.Email = nosoCustomer.Email;

                privateContact.IsActive = true;

                privateContact = await _contactRepository.Update(privateContact);
            }
            return privateContact;
        }

        public async Task<bool> AssignCustomerAsCompanyContact(long customerId, long companyId)
        {
            if (customerId > 0 && companyId > 0)
            {
                string globalCompanyId =  $"gid://shopify/Company/{companyId}";
                List<string> errors = new List<string>();

                var mutation = @"
                            mutation companyAssignCustomerAsContact($companyId: ID!, $customerId: ID!) {
                                companyAssignCustomerAsContact(companyId: $companyId, customerId: $customerId) {
                                    companyContact {
                                        id
                                    }
                                    userErrors {
                                        field
                                        message
                                    }
                                }
                            }";

                var variables = new
                {
                    companyId = globalCompanyId,
                    customerId = $"gid://shopify/Customer/{customerId}"
                };

                var payload = new
                {
                    query = mutation,
                    variables = variables
                };

                // Create the JSON payload for the POST request
                var jsonPayload = JsonConvert.SerializeObject(payload);

                // Send the request
                var response = await _shopifyHelperServices.SendGraphQLRequestAsync(jsonPayload);

                if (response.errors != null)
                {
                    foreach (var error in response.errors)
                    {
                        var errorMessage = $"{error.message}";
                        errors.Add(errorMessage);
                    }
                }
                else if (response.data.companyAssignCustomerAsContact.userErrors.Count > 0)
                {
                    foreach (var error in response.data.companyAssignCustomerAsContact.userErrors)
                    {
                        var errorMessage = $"{error.message}";
                        errors.Add(errorMessage);
                    }
                }
                else
                {
                    var companyContact = response.data.companyAssignCustomerAsContact.companyContact;
                    if (companyContact != null)
                    {
                        var companyContactRef = JsonConvert.SerializeObject(companyContact);
                        ShopifyCompanyContactProfile shopifyCompanyContact = JsonConvert.DeserializeObject<ShopifyCompanyContactProfile>(companyContactRef);
                        var contactObj = await _contactRepository.GetSingle(x => x.ShopifyId == customerId);
                        if (contactObj != null)
                        {
                            var shopifyCompanyContactId = _shopifyHelperServices.ExtractShopifyId(shopifyCompanyContact.id);
                            contactObj.ShopifyCompanyContactId = shopifyCompanyContactId;
                            await _contactRepository.Update(contactObj);

                            // assign company location to this contact!

                            await assignLocationToCompanyContact(companyId, contactObj.ShopifyCompanyContactId ?? 0);
                        }
                    }
                }
            }

            return false;
        }

        public async Task<bool> RemoveCustomerContactFromCompanyOnShopify(Contact contactObj)
        {
            if (contactObj != null && contactObj.ShopifyCompanyContactId > 0)
            {
                string globalCompanyId = $"gid://shopify/CompanyContact/{contactObj.ShopifyCompanyContactId}";
                List<string> errors = new List<string>();

                var mutation = @"
                           mutation companyContactRemoveFromCompany($companyContactId: ID!) {
                              companyContactRemoveFromCompany(companyContactId: $companyContactId) {
                                removedCompanyContactId
                                userErrors {
                                  field
                                  message
                                }
                              }
                            }";

                var variables = new
                {
                    companyContactId = globalCompanyId,
                };

                var payload = new
                {
                    query = mutation,
                    variables = variables
                };

                // Create the JSON payload for the POST request
                var jsonPayload = JsonConvert.SerializeObject(payload);

                // Send the request
                var response = await _shopifyHelperServices.SendGraphQLRequestAsync(jsonPayload);

                if (response.errors != null)
                {
                    foreach (var error in response.errors)
                    {
                        var errorMessage = $"{error.message}";
                        errors.Add(errorMessage);
                    }

                    return false;
                } else
                {
                    return true;
                }
            }
            return false;
        }

        private async Task assignLocationToCompanyContact(long companyId, long companyContactId)
        {
            var dbName = _authServices.GetDbName();
            var tenantObj = await getTenantByDbName(dbName);
            IShopifyFixedPriceFromDiscountMatrixHangfireServices shopifySyncPriceMatrixServices = new ShopifyFixedPriceFromDiscountMatrixHangfireServices(_configuration, _connectionStringProvider, _backgroundActionsManager, _loggerManager);
            await shopifySyncPriceMatrixServices.AssignCompanyContactToCompanyLocation(tenantObj, companyId, companyContactId);
        }

        private async Task<Tenant> getTenantByDbName(string dbName)
        {
            IAdminDBRepository<Tenant> adminDBRepository = new AdminDBRepository<Tenant>(_configuration);
            var tenantObj = await adminDBRepository.GetSingle(x => x.DBName.ToLower().Trim() == dbName.ToLower().Trim());
            return tenantObj;
        }

        public async Task<ShopifyCustomer> ReadCustomerByIdFromShopify(long customerId)
        {
            var client = new HttpClient(); // Replace with your Shopify GraphQL client initialization
            var query = @"
                        query {
                            customer(id: ""gid://shopify/Customer/" + customerId + @""") {
                                id
                                firstName
                                lastName
                                email
                                phone
                                numberOfOrders
                                amountSpent {
                                    amount
                                    currencyCode
                                }
                                companyContactProfiles {
                                    id
                                    company {
                                        id
                                        name
                                        note
                                    }
                                }
                                createdAt
                                updatedAt
                                note
                                verifiedEmail
                                validEmailAddress
                                tags
                                lifetimeDuration
                                defaultAddress {
                                    id
                                    address1
                                }
                                addresses {
                                    id
                                    address1
                                    address2
                                    city
                                    firstName
                                    lastName
                                    phone
                                    country
                                    countryCode
                                    zip
                                }
                                image {
                                    src
                                }
                                canDelete
                            }
                        }";

            var payload = new { query = query };

            var jsonPayload = JsonConvert.SerializeObject(payload);
            // Send the request
            var response = await _shopifyHelperServices.SendGraphQLRequestAsync(jsonPayload);

            if (response.errors != null)
            {
                foreach (var error in response.errors)
                {
                    Console.WriteLine($"Error: {error.message}");
                }
                return null;
            }

            if (response.data != null && response.data.customer != null)
            {
                var customerStr = JsonConvert.SerializeObject(response.data.customer);
                var shopifyCustomer = JsonConvert.DeserializeObject<ShopifyCustomer>(customerStr);
                return shopifyCustomer;
            }

            return null;
        }

        public async Task<ShopifyCompany> ReadCompanyFromShopify(long companyId)
        {
            // Replace with your Shopify GraphQL client initialization
            var client = new HttpClient();
            var query = @"
                            query {
                                company(id: ""gid://shopify/Company/" + companyId + @""") {
                                    id
                                    name
                                    note
                                    externalId
                                    mainContact {
                                        id
                                        customer {
                                            id
                                            email
                                            firstName
                                            lastName
                                        }
                                    }
                                    locations(first: 5) {  # Add 'first' argument to specify how many locations to retrieve
                                        edges {
                                            node {
                                                id
                                                name
                                                phone
                                                currency
                                                shippingAddress {
                                                    id
                                                    address1
                                                    address2
                                                    city
                                                    companyName
                                                    firstName
                                                    lastName
                                                    phone
                                                    country
                                                    countryCode
                                                    zip
                                                }
                                                billingAddress {
                                                    id
                                                    address1
                                                    address2
                                                    city
                                                    companyName
                                                    firstName
                                                    lastName
                                                    phone
                                                    country
                                                    countryCode
                                                    zip
                                                }
                                            }
                                        }
                                    }
                                    totalSpent {
                                        amount
                                        currencyCode
                                    }
                                }
                            }";

            var payload = new { query = query };

            var jsonPayload = JsonConvert.SerializeObject(payload);
            // Send the request
            var response = await _shopifyHelperServices.SendGraphQLRequestAsync(jsonPayload);

            if (response.errors != null)
            {
                foreach (var error in response.errors)
                {
                    Console.WriteLine($"Error: {error.message}");
                }
            }
            else
            {
                var company = response.data.company;

                var companyStr = JsonConvert.SerializeObject(company);

                var shopifyCompany = JsonConvert.DeserializeObject<ShopifyCompany>(companyStr);

                return shopifyCompany;
            }
            return null;
        }
    }
}
