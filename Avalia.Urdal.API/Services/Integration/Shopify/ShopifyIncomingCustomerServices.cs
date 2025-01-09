using ShopifySharp;
using System.Linq;
using System.Threading.Tasks;
using System;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.BLL.Models;
using System.Collections.Generic;
using Newtonsoft.Json;
using System.Net.Http;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.API.Services.Integration.Shopify.Interfaces;

namespace Avalia.Urdal.API.Services.Integration.Shopify
{
    public class ShopifyIncomingCustomerServices : IShopifyIncomingCustomerServices
    {
        private readonly IDBRepository<DAL.Models.Order> _orderRepository;
        private readonly IDBRepository<CustomerShipment> _customerShipmentRepository;
        private readonly IDBRepository<DAL.Models.Customer> _customerRepository;
        private readonly IDBRepository<CustomerAddress> _customerAddressRepository;
        private readonly IDBRepository<ShopifyConfiguration> _shopifyConfigRepository;

        private readonly IDBRepository<Contact> _contactRepository;
        private readonly IDBRepository<CustomerPriority> _customerPriorityRepository;
        private readonly IDBRepository<ContactAddressRelation> _contactAddressRelationRepository;
        private readonly IDBRepository<CustomerIndustry> _customerIndustryRepository;
        private readonly IDBRepository<DeliveryTerm> _deliveryTermRepository;
        private readonly IDBRepository<OrderProduct> _orderProductRepository;
        private readonly IDBRepository<DAL.Models.Product> _productRepository;

        private readonly ICustomerService _customerServices;
        private readonly IShopifyHelperServices _shopifyHelperServices;
        private readonly IShopifyCustomerHelperServices _shopifyCustomerHelperServices;
        public ShopifyIncomingCustomerServices(IDBRepository<DAL.Models.Order> orderRepository,
                IDBRepository<CustomerShipment> customerShipmentRepository,
                IDBRepository<DAL.Models.Customer> customerRepository,
                IDBRepository<CustomerAddress> customerAddressRepository,
                IDBRepository<ShopifyConfiguration> shopifyConfigRepository,
                IDBRepository<Contact> contactRepository,
                IDBRepository<CustomerPriority> customerPriorityRepository,
                IDBRepository<ContactAddressRelation> contactAddressRelationRepository,
                IDBRepository<CustomerIndustry> customerIndustryRepository,
                IDBRepository<DeliveryTerm> deliveryTermRepository,
                IDBRepository<OrderProduct> orderProductRepository,
                IDBRepository<DAL.Models.Product> productRepository,

                ICustomerService customerServices,
                IShopifyHelperServices shopifyHelperServices,
                IShopifyCustomerHelperServices shopifyCustomerHelperServices)
        {
            _orderRepository = orderRepository;
            _customerShipmentRepository = customerShipmentRepository;
            _customerRepository = customerRepository;
            _customerAddressRepository = customerAddressRepository;
            _shopifyConfigRepository = shopifyConfigRepository;

            _contactRepository = contactRepository;
            _customerPriorityRepository = customerPriorityRepository;
            _contactAddressRelationRepository = contactAddressRelationRepository;
            _customerIndustryRepository = customerIndustryRepository;
            _deliveryTermRepository = deliveryTermRepository;
            _orderProductRepository = orderProductRepository;
            _productRepository = productRepository;

            _customerServices = customerServices;
            _shopifyHelperServices = shopifyHelperServices;
            _shopifyCustomerHelperServices = shopifyCustomerHelperServices;
        }

        public async Task<DAL.Models.Customer> SyncCustomerFromShopify(DAL.Models.Order nosoOrder, ShopifySharp.Customer customer, Address billingAddress)
        {
            if (customer != null && customer.Id != null && customer.Id > 0)
            {
                ShopifyCustomer shopifyCustomer = await _shopifyCustomerHelperServices.ReadCustomerByIdFromShopify(customer.Id ?? 0);
                if (shopifyCustomer != null)
                {
                    var shopifyCustomerId = _shopifyHelperServices.ExtractShopifyId(shopifyCustomer.id);
                    var nosoCustomerId = 0;
                    var nosoContactId = 0;

                    ShopifyCompany shopifyCompany = await getShopifyCompanyCustomerFromShopifyCustomer(shopifyCustomer, billingAddress);

                    // ordered from company's customer
                    if (shopifyCompany != null)
                    {
                        // gettting customer
                        var shopifyCompanyId = _shopifyHelperServices.ExtractShopifyId(shopifyCompany.id);

                        var nosoCompany = await _customerRepository.GetSingle(x => x.ShopifyId == shopifyCompanyId);
                        nosoCompany = await SyncCustomerFromShopifyCompany(shopifyCompany, nosoCompany);

                        nosoCustomerId = nosoCompany.Id;

                        // gettting contact
                        var nosoContact = await _contactRepository.GetSingle(x => x.ShopifyId == shopifyCustomerId);
                        if (nosoContact == null)
                        {
                            nosoContact = await CreateContactFromShopifyCustomer(shopifyCustomer, nosoContact, nosoCustomerId);
                        }

                        nosoContactId = nosoContact.Id;
                    }
                    else
                    {
                        // gettting contact
                        var nosoContact = await _contactRepository.GetSingle(x => x.ShopifyId == shopifyCustomerId);

                        DAL.Models.Customer nosoCustomer = null;

                        if (nosoContact != null)
                        {
                            nosoCustomer = await _customerRepository.GetSingle(x => x.Id == nosoContact.Customer_Id);
                        }

                        nosoCustomer = await SyncCustomerFromShopifyCustomer(shopifyCustomer, nosoCustomer);

                        if (nosoContact == null)
                        {
                            nosoContact = await _shopifyCustomerHelperServices.CreateOrUpdateCustomerAsContact(nosoCustomer);
                        }

                        nosoContactId = nosoContact.Id;
                        nosoCustomerId = nosoCustomer.Id;
                    }

                    nosoOrder.CustomerId = nosoCustomerId;
                    nosoOrder.Contact_Id = nosoContactId;

                    await syncCustomerAddressesFromShopify(shopifyCustomer, nosoContactId, nosoCustomerId);

                    nosoOrder = await _orderRepository.Update(nosoOrder);
                }
            }

            return null;
        }

        public async Task<DAL.Models.Customer> SyncCustomerFromShopifyCompany(ShopifyCompany shopifyCompany, DAL.Models.Customer nosoCustomer)
        {
            if (nosoCustomer == null)
            {
                nosoCustomer = new DAL.Models.Customer();
            }

            nosoCustomer.Name = shopifyCompany.name;

            if (shopifyCompany.locations != null && shopifyCompany.locations.edges != null && shopifyCompany.locations.edges.Any())
            {
                var locationEdges = shopifyCompany.locations.edges.FirstOrDefault();
                if (locationEdges != null && locationEdges.node != null && locationEdges.node.billingAddress != null)
                {
                    var location = locationEdges.node.billingAddress;

                    nosoCustomer.City = location.city;
                    nosoCustomer.PostCode = location.zip;
                    nosoCustomer.Country = location.country;
                }
            }

            if (nosoCustomer.Id == 0)
            {
                nosoCustomer.IsCustomer = true;
                nosoCustomer.IsActive = true;
                nosoCustomer.IsPrivateCustomer = false;

                nosoCustomer = await mapDefultFields(nosoCustomer);

                nosoCustomer = await _customerServices.CreateAsync(nosoCustomer, false, false);
            }
            else
            {
                nosoCustomer = await _customerRepository.Update(nosoCustomer);
            }

            return nosoCustomer;
        }

        public async Task<DAL.Models.Customer> SyncCustomerFromShopifyCustomer(ShopifyCustomer shopifyCustomer, DAL.Models.Customer nosoCustomer)
        {
            if (nosoCustomer == null)
            {
                nosoCustomer = new DAL.Models.Customer();
            }

            var nameProps = new List<string>() { shopifyCustomer.firstName, shopifyCustomer.lastName }.Where(x => !string.IsNullOrEmpty(x));

            nosoCustomer.Name = string.Join(" ", nameProps.ToArray());

            nosoCustomer.Phone = shopifyCustomer.phone;

            nosoCustomer.Email = shopifyCustomer.email;

            if (string.IsNullOrEmpty(nosoCustomer.Invoice_Email))
            {
                nosoCustomer.Invoice_Email = nosoCustomer.Email;
            }

            if (shopifyCustomer.addresses != null && shopifyCustomer.addresses.Any())
            {
                var firstAddress = shopifyCustomer.addresses.FirstOrDefault();
                nosoCustomer.City = firstAddress.city;
                nosoCustomer.PostCode = firstAddress.zip;
                nosoCustomer.Country = firstAddress.country;
            }

            // nosoCustomer.Note = shopifyCustomer.note;

            nosoCustomer.IsPrivateCustomer = true;
            nosoCustomer.IsActive = true;

            if (nosoCustomer.Id == 0)
            {
                nosoCustomer.IsCustomer = true;
                nosoCustomer = await mapDefultFields(nosoCustomer);

                nosoCustomer = await _customerServices.CreateAsync(nosoCustomer, false, false);
            }
            else
            {
                nosoCustomer = await _customerRepository.Update(nosoCustomer);
            }

            return nosoCustomer;
        }

        public async Task<Contact> CreateContactFromShopifyCustomer(ShopifyCustomer shopifyCustomer, Contact nosoContact, int nosoCustomerId)
        {
            if (nosoContact == null)
            {
                nosoContact = new Contact();
            }

            nosoContact.FirstName = shopifyCustomer.firstName;
            nosoContact.LastName = shopifyCustomer.lastName;
            nosoContact.Email = shopifyCustomer.email;
            nosoContact.MobilePhone = shopifyCustomer.phone;
            nosoContact.Customer_Id = nosoCustomerId;

            var shopifyId = _shopifyHelperServices.ExtractShopifyId(shopifyCustomer.id);
            nosoContact.ShopifyId = shopifyId;

            if (nosoContact.Id == 0)
            {
                nosoContact.IsActive = true;

                nosoContact = await _contactRepository.Add(nosoContact);
            }
            else
            {
                nosoContact = await _contactRepository.Update(nosoContact);
            }

            return nosoContact;
        }

        private async Task<bool> syncCustomerAddressesFromShopify(ShopifyCustomer shopifyCustomer, int nosoContactId, int nosoCustomerId)
        {
            if (shopifyCustomer != null && shopifyCustomer.addresses != null && shopifyCustomer.addresses.Any())
            {
                var addresses = shopifyCustomer.addresses.ToList();
                var contactAddressRelations = await _contactAddressRelationRepository.GetMultiple(x => x.ContactId == nosoContactId);

                var customerAddresses = await _customerAddressRepository.GetMultiple(x => x.Customer_Id == nosoCustomerId);
                var shopifyAddressIds = addresses.Select(x => _shopifyHelperServices.ExtractShopifyId(x.id)).ToList();

                // Sync addresses from Shopify
                foreach (var shopifyAddressObj in addresses)
                {
                    var shopifyAddressId = _shopifyHelperServices.ExtractShopifyId(shopifyAddressObj.id);

                    // Check if the address relation already exists for the contact
                    var contactAddressRelation = contactAddressRelations.FirstOrDefault(x => x.ShopifyId == shopifyAddressId);
                    if (contactAddressRelation == null)
                    {
                        // Address relation doesn't exist, create a new address in the local database
                        var nosoAddressObj = new CustomerAddress
                        {
                            Customer_Id = nosoCustomerId,
                            Address1 = shopifyAddressObj.address1,
                            Address2 = shopifyAddressObj.address2,
                            City = shopifyAddressObj.city,
                            PostCode = shopifyAddressObj.zip,
                            Country = shopifyAddressObj.country
                        };

                        // Add new address to the database
                        nosoAddressObj = await _customerAddressRepository.Add(nosoAddressObj);
                        customerAddresses.ToList().Add(nosoAddressObj);

                        // Create new contact-address relation
                        contactAddressRelation = new ContactAddressRelation
                        {
                            ContactId = nosoContactId,
                            CustomerId = nosoCustomerId,
                            ShopifyId = shopifyAddressId,
                            CustomerAddressId = nosoAddressObj.Id
                        };

                        await _contactAddressRelationRepository.Add(contactAddressRelation);
                        contactAddressRelations.ToList().Add(contactAddressRelation);
                    }
                    else
                    {
                        // Update existing address fields based on Shopify data
                        var nosoAddressObj = customerAddresses.FirstOrDefault(x => x.Id == contactAddressRelation.CustomerAddressId);
                        if (nosoAddressObj != null)
                        {
                            nosoAddressObj.Address1 = shopifyAddressObj.address1;
                            nosoAddressObj.Address2 = shopifyAddressObj.address2;
                            nosoAddressObj.City = shopifyAddressObj.city;
                            nosoAddressObj.PostCode = shopifyAddressObj.zip;
                            nosoAddressObj.Country = shopifyAddressObj.country;

                            // Update the address in the database
                            await _customerAddressRepository.Update(nosoAddressObj);
                        }
                    }
                }

                // Remove addresses that are no longer present in Shopify
                //foreach (var localAddress in customerAddresses)
                //{
                //    var addressRelationExists = contactAddressRelations.Any(x => x.CustomerAddressId == localAddress.Id);
                //    if (!shopifyAddressIds.Contains(contactAddressRelations.FirstOrDefault(x => x.CustomerAddressId == localAddress.Id)?.ShopifyId))
                //    {
                //        // Delete related contact-address relations
                //        var relationsToRemove = contactAddressRelations.Where(x => x.CustomerAddressId == localAddress.Id).ToList();
                //        foreach (var relation in relationsToRemove)
                //        {
                //            _contactAddressRelationRepository.Delete(relation);
                //        }

                //        // Delete the address from the database
                //        _customerAddressRepository.Delete(localAddress);
                //    }
                //}
            }

            return true;
        }

        private async Task<ShopifyCompany> getShopifyCompanyCustomerFromShopifyCustomer(ShopifyCustomer shopifyCustomer, Address billingAddress)
        {
            ShopifyCompany shopifyCompany = null;
            if (shopifyCustomer.companyContactProfiles != null && shopifyCustomer.companyContactProfiles.Any(x => x.company != null))
            {
                var companyContactProfileObj = shopifyCustomer.companyContactProfiles.FirstOrDefault(x => x.company != null);
                if (companyContactProfileObj != null)
                {
                    var shopifyCompanyId = _shopifyHelperServices.ExtractShopifyId(companyContactProfileObj.company.id) ?? 0;

                    shopifyCompany = await _shopifyCustomerHelperServices.ReadCompanyFromShopify(shopifyCompanyId);
                }
            }
            else
            {
                if (billingAddress != null && !string.IsNullOrEmpty(billingAddress.Company))
                {
                    shopifyCompany = await FindCompanyByNameAsync(billingAddress.Company);

                    if (shopifyCompany == null)
                    {
                        shopifyCompany = await createShopifyCompanyFromBillingAddressAsync(billingAddress);

                    }

                    await _shopifyCustomerHelperServices.AssignCustomerAsCompanyContact(_shopifyHelperServices.ExtractShopifyId(shopifyCustomer.id) ?? 0, _shopifyHelperServices.ExtractShopifyId(shopifyCompany.id) ?? 0);
                }
            }

            return shopifyCompany;
        }

        private async Task<ShopifyCompany> FindCompanyByNameAsync(string companyName)
        {
            var query = @"
                    query companies($name: String!) {
                        companies(first: 1, query: $name) {
                            edges {
                                node {
                                    id
                                    name
                                }
                            }
                        }
                    }";

            var variables = new
            {
                name = companyName
            };

            var payload = new
            {
                query = query,
                variables = variables
            };

            var jsonPayload = JsonConvert.SerializeObject(payload);

            var response = await _shopifyHelperServices.SendGraphQLRequestAsync(jsonPayload); // Replace with your method to send GraphQL requests

            if (response.errors != null)
            {
                foreach (var error in response.errors)
                {
                    Console.WriteLine($"Error: {error.message}");
                }
                return null;
            }
            else
            {
                if (response.data != null && response.data.companies != null && response.data.companies.edges != null && response.data.companies.edges != null)
                {
                    List<ShopifyCompanyEdge> companyEdges = JsonConvert.DeserializeObject<List<ShopifyCompanyEdge>>(JsonConvert.SerializeObject(response.data.companies.edges));
                    if (companyEdges != null && companyEdges.Any())
                    {
                        var companyStr = JsonConvert.SerializeObject(companyEdges.FirstOrDefault().node);
                        var shopifyCompany = JsonConvert.DeserializeObject<ShopifyCompany>(companyStr);
                        return shopifyCompany;
                    }
                }
                return null;
            }
        }

        private async Task<ShopifyCompany> createShopifyCompanyFromBillingAddressAsync(Address billingAddress)
        {
            var errors = new List<string>();
            ShopifyCompany company = null;

            var input = new
            {
                company = new
                {
                    name = billingAddress.Company,
                    externalId = ""
                },
                companyLocation = new
                {
                    name = billingAddress.Company,
                    shippingAddress = new
                    {
                        address1 = billingAddress.Address1,
                        address2 = billingAddress.Address2,
                        city = billingAddress.City,
                        zip = billingAddress.Zip,
                        countryCode = billingAddress.CountryCode ?? "CA"  // Set a valid country code
                    },
                    billingSameAsShipping = true
                }
            };


            // ReadProductMetaFieldsFromShopify();
            var mutation = @"
                    mutation CompanyCreate($input: CompanyCreateInput!) {
                        companyCreate(input: $input) {
                            company {
                                id
                                name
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
                                contacts(first: 5) {
                                    edges {
                                        node {
                                            id
                                            customer {
                                                email
                                                firstName
                                                lastName
                                            }
                                        }
                                    }
                                }
                                contactRoles(first: 5) {
                                    edges {
                                        node {
                                            id
                                            name
                                        }
                                    }
                                }
                                locations(first: 5) {
                                    edges {
                                        node {
                                            id
                                            name
                                            shippingAddress {
                                                firstName
                                                lastName
                                                address1
                                                city
                                                province
                                                zip
                                                country
                                            }
                                        }
                                    }
                                }
                            }
                            userErrors {
                                field
                                message
                                code
                            }
                        }
                    }";

            var variables = new { input };
            var payload = new { query = mutation, variables };

            var jsonPayload = JsonConvert.SerializeObject(payload);
            // Send the request
            var response = await _shopifyHelperServices.SendGraphQLRequestAsync(jsonPayload);

            if (response != null)
            {
                if (response.errors != null)
                {
                    foreach (var error in response.errors)
                    {
                        errors.Add(error.message);
                    }
                }
                else if (response.data.companyCreate.userErrors.Count > 0)
                {
                    foreach (var error in response.data.companyCreate.userErrors)
                    {
                        var errorMessage = $"{error.message}";
                        errors.Add(errorMessage);
                    }
                }
                else
                {
                    string companyId = response.data.companyCreate.company.id;
                    company = JsonConvert.DeserializeObject<ShopifyCompany>(JsonConvert.SerializeObject(response.data.companyCreate.company));

                    var shopifyCompanyId = _shopifyHelperServices.ExtractShopifyId(companyId);
                }
            }

            return company;
        }

        private async Task<DAL.Models.Customer> mapDefultFields(DAL.Models.Customer nosoCustomer)
        {
            // set default priority
            var defaultPriority = await _customerPriorityRepository.GetSingle(x => x.IsDefault == true);
            if (defaultPriority != null)
            {
                nosoCustomer.Priority = defaultPriority.Id;
            }

            // set default industry
            var defaultIndustry = await _customerIndustryRepository.GetSingle(x => x.IsDefault == true);
            if (defaultIndustry != null)
            {
                nosoCustomer.Customer_Industry = defaultIndustry.Id;
            }

            // set default industry
            var defaultDeliveryTerm = await _deliveryTermRepository.GetSingle(x => x.IsDefault == true);
            if (defaultDeliveryTerm != null)
            {
                nosoCustomer.DeliveryTerms_Id = defaultDeliveryTerm.Id;
            }

            // set default state
            nosoCustomer.State = Constants.CUSTOMER_STATE_POTENTIAL_CUSTOMER;

            nosoCustomer.Language = Constants.LANGUAGE_NO;

            nosoCustomer.Location = Constants.LOCATION_NORWEGIAN;

            return nosoCustomer;
        }
    }
}
