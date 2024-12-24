using Avalia.Urdal.API.Services.Integration.Shopify.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Integration.Shopify
{
    public class ShopifyCustomerHelperServices : IShopifyCustomerHelperServices
    {
        private readonly IDBRepository<Contact> _contactRepository;
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IShopifyHelperServices _shopifyHelperServices;
        public ShopifyCustomerHelperServices(
            IDBRepository<Contact> contactRepository,
            IDBRepository<Customer> customerRepository,
            IShopifyHelperServices shopifyHelperServices)
        {
            _contactRepository = contactRepository;
            _customerRepository = customerRepository;
            _shopifyHelperServices = shopifyHelperServices;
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
                    companyId = $"gid://shopify/Company/{companyId}",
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
                    //
                }

            }

            return false;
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
