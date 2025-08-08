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
    }
}
