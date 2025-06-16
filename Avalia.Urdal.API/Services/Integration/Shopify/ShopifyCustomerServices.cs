using Avalia.Urdal.API.Services.Integration.Shopify.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Newtonsoft.Json;
using ShopifySharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Customer = Avalia.Urdal.DAL.Models.Customer;

namespace Avalia.Urdal.API.Services.Integration.Shopify
{
    public class ShopifyCustomerServices : IShopifyCustomerServices
    {
        private readonly IDBRepository<DAL.Models.Customer> _customerRepository;
        private readonly IDBRepository<Contact> _contactRepository;
        private readonly IDBRepository<CustomerPriority> _customerPriorityRepository;
        private readonly IDBRepository<CustomerAddress> _customerAddressRepository;
        private readonly IDBRepository<ContactAddressRelation> _contactAddressRelationRepository;

        private readonly IShopifyHelperServices _shopifyHelperServices;
        private readonly IShopifyCustomerHelperServices _shopifyCustomerHelperServices;

        public ShopifyCustomerServices(IDBRepository<DAL.Models.Customer> customerRepository,
            IDBRepository<Contact> contactRepository,
            IDBRepository<CustomerPriority> customerPriorityRepository,
            IDBRepository<CustomerAddress> customerAddressRepository,
            IDBRepository<ContactAddressRelation> contactAddressRelationRepository,
            IShopifyHelperServices shopifyHelperServices,
            IShopifyCustomerHelperServices shopifyCustomerHelperServices)
        {
            _customerRepository = customerRepository;
            _contactRepository = contactRepository;
            _customerPriorityRepository = customerPriorityRepository;
            _customerAddressRepository = customerAddressRepository;
            _contactAddressRelationRepository = contactAddressRelationRepository;

            _shopifyHelperServices = shopifyHelperServices;
            _shopifyCustomerHelperServices = shopifyCustomerHelperServices;
        }
        public async Task SyncCustomer(DAL.Models.Customer customerObj)
        {
            if (customerObj.IsPrivateCustomer == true)
            {
                // It is a private customer!
                var nosoPrivateContact = await _shopifyCustomerHelperServices.CreateOrUpdateCustomerAsContact(customerObj);

                var shopifyCustomerId = await SyncCustomerToShopifyFromContact(nosoPrivateContact);

                await SyncAllCustomersAddres(customerObj.Id, shopifyCustomerId);
            }
            else
            {
                // It is a company!
                if (customerObj.ShopifyId != null || customerObj.ShopifyId >= 0)
                {
                    var shopifyCompany = await _shopifyCustomerHelperServices.ReadCompanyFromShopify(customerObj.ShopifyId ?? 0);
                    if (shopifyCompany == null)
                    {
                        customerObj.ShopifyId = 0;
                    }
                }

                if (customerObj.ShopifyId == null || customerObj.ShopifyId == 0)
                {
                    await CreateCompanyOnShopify(customerObj);
                }
                else
                {
                    await UpdateCompanyOnShopify(customerObj.ShopifyId ?? 0, customerObj);
                }

                // Sync all contacts as customers to shopify!
                var customerContacts = await _contactRepository.GetMultiple(x => x.Customer_Id == customerObj.Id);
                if (customerContacts != null && customerContacts.Any())
                {
                    foreach (var contact in customerContacts)
                    {
                        await SyncContact(contact);
                    }
                }
            }
        }

        public async Task<long> SyncCustomerToShopifyFromContact(Contact nosoContact)
        {
            // customer syncing done
            if (nosoContact.ShopifyId != null || nosoContact.ShopifyId >= 0)
            {
                var shopifyCompany = await _shopifyCustomerHelperServices.ReadCustomerByIdFromShopify(nosoContact.ShopifyId ?? 0);
                if (shopifyCompany == null)
                {
                    nosoContact.ShopifyId = 0;
                }
            }

            long shopifyId = 0;

            if (nosoContact.ShopifyId == null || nosoContact.ShopifyId == 0)
            {
                var contact = await CreateCustomerOnShopifyFromContact(nosoContact);
                if (contact != null && contact.ShopifyId != null)
                {
                    shopifyId = contact.ShopifyId ?? 0;
                }
            }
            else
            {
                await UpdateCustomerOnShopifyFromContact(nosoContact.ShopifyId ?? 0, nosoContact);

                shopifyId = nosoContact.ShopifyId ?? 0;
            }

            return shopifyId;
        }

        public async Task<Contact> CreateCustomerOnShopifyFromContact(Contact nosoContact)
        {
            var createdCustomerId = string.Empty;
            List<string> errors = new List<string>();

            var input = new
            {
                email = nosoContact.Email,
                phone = nosoContact.MobilePhone,
                firstName = nosoContact.FirstName,
                lastName = nosoContact.LastName,
                note = nosoContact.Note
            };

            var mutation = @"
                            mutation customerCreate($input: CustomerInput!) {
                              customerCreate(input: $input) {
                                userErrors {
                                  field
                                  message
                                }
                                customer {
                                  id
                                  firstName
                                  lastName
                                  email
                                  phone
                                  note
                                }
                              }
                            }";



            var variables = new { input };
            var payload = new { query = mutation, variables };

            var jsonPayload = JsonConvert.SerializeObject(payload);
            // Send the request
            var response = await _shopifyHelperServices.SendGraphQLRequestAsync(jsonPayload);

            if (response.errors != null)
            {
                foreach (var error in response.errors)
                {
                    errors.Add(error.Message);
                }
            }
            else if (response.data.customerCreate.userErrors.Count > 0)
            {
                foreach (var error in response.data.customerCreate.userErrors)
                {
                    var errorMessage = $"{error.message}";
                    errors.Add(errorMessage);
                }
            }
            else
            {
                createdCustomerId = response.data.customerCreate.customer.id;
                var shopifyCompanyId = _shopifyHelperServices.ExtractShopifyId(createdCustomerId);
                nosoContact.ShopifyId = shopifyCompanyId;
            }

            var integrationErrors = _shopifyHelperServices.UpdateErrors(errors, nosoContact.IntegrationErrorMessage);
            var customerObj = await _customerRepository.GetSingle(x => x.Id == nosoContact.Customer_Id);
            if (customerObj != null)
            {
                customerObj.IntegrationErrorMessage = JsonConvert.SerializeObject(integrationErrors);
                await _customerRepository.Update(customerObj);
            }

            nosoContact.ErrorMessage = customerObj.IntegrationErrorMessage;
            nosoContact.IntegrationErrorMessage = JsonConvert.SerializeObject(integrationErrors);
            nosoContact = await _contactRepository.Update(nosoContact);


            return nosoContact;
        }

        public async Task<ShopifyCompany> CreateCompanyOnShopify(DAL.Models.Customer nosoCustomer)
        {
            var errors = new List<string>();
            ShopifyCompany company = null;

            var input = new
            {
                company = new
                {
                    name = nosoCustomer.Name,
                    externalId = ""
                },
                companyLocation = new
                {
                    name = nosoCustomer.Name,
                    shippingAddress = new
                    {
                        address1 = nosoCustomer.Address ?? "",
                        address2 = string.Empty,
                        city = nosoCustomer.City,
                        zip = nosoCustomer.PostCode,
                        countryCode = "NO"  // Set a valid country code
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
                    nosoCustomer.ShopifyId = shopifyCompanyId;
                }
            }

            var integrationErrors = _shopifyHelperServices.UpdateErrors(errors, nosoCustomer.IntegrationErrorMessage);
            nosoCustomer.IntegrationErrorMessage = JsonConvert.SerializeObject(integrationErrors);
            nosoCustomer = await _customerRepository.Update(nosoCustomer);

            return company;
        }

        public async Task UpdateCompanyOnShopify(long companyId, DAL.Models.Customer input)
        {
            List<string> errors = new List<string>();
            var mutation = @"
                mutation companyUpdate($companyId: ID!, $input: CompanyInput!) {
                    companyUpdate(companyId: $companyId, input: $input) {
                        company {
                            id
                            name
                            note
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
                input = new
                {
                    name = input.Name,
                    note = string.Empty // input.Note
                }
            };

            var payload = new
            {
                query = mutation,
                variables
            };

            var jsonPayload = JsonConvert.SerializeObject(payload);

            // Send the request
            var response = await _shopifyHelperServices.SendGraphQLRequestAsync(jsonPayload);

            // Handle the response
            if (response != null)
            {
                if (response.errors != null)
                {
                    foreach (var error in response.errors)
                    {
                        errors.Add(error.Message);
                        Console.WriteLine($"Error: {error.message}");
                    }
                }
                else if (response.data.companyUpdate.userErrors.Count > 0)
                {
                    foreach (var error in response.data.companyUpdate.userErrors)
                    {
                        errors.Add(error.Message);
                        Console.WriteLine($"User Error: {error.message}");
                    }
                }
                else
                {
                    var updatedCompanyId = response.data.companyUpdate.company.id;

                    var shopifyCompany = JsonConvert.DeserializeObject<ShopifyCompany>(JsonConvert.SerializeObject(response.data.companyUpdate.company));

                    Console.WriteLine($"Company with ID {updatedCompanyId} was updated.");
                }
            }

            var integrationErrors = _shopifyHelperServices.UpdateErrors(errors, input.IntegrationErrorMessage);
            input.IntegrationErrorMessage = JsonConvert.SerializeObject(integrationErrors);
            await _customerRepository.Update(input);

            await updateCompanyShippingAddress(input);
        }

        private async Task updateCompanyShippingAddress(Customer customerObj)
        {
            string graphqlQuery = $"query {{ companyLocations(first: 25, query: \"company_id:{customerObj.ShopifyId}\") {{ edges {{ node {{ id name }} }} }} }}";

            var payload = new
            {
                query = graphqlQuery
            };

            var jsonPayload = JsonConvert.SerializeObject(payload);

            // Send the request
            var response = await _shopifyHelperServices.SendGraphQLRequestAsync(jsonPayload);
            List<string> companyLocations = new List<string>();
            if (response != null)
            {
                var responseObject = JsonConvert.DeserializeObject<ShopifyGraphQlResponse<ShopifyCompanyLocations>>(JsonConvert.SerializeObject(response));

                if (responseObject != null && responseObject.data != null && responseObject.data.companyLocations != null)
                {
                    ShopifyCompanies shopifyCompanies = responseObject.data.companyLocations;
                    var listOfLocations = shopifyCompanies.edges;
                    if (listOfLocations != null && listOfLocations.Any() && listOfLocations.Count() == 1)
                    {
                        var companyLocationId = listOfLocations[0].node.id;
                        await updateCustomerShippingAddress(companyLocationId, customerObj);
                    }
                }
            }
        }

        private async Task updateCustomerShippingAddress(string locationId, Customer customerObj)
        {
            List<string> errors = new List<string>();
            var mutation = @"
                            mutation companyLocationAssignAddress($address: CompanyAddressInput!, $addressTypes: [CompanyAddressType!]!, $locationId: ID!) {
                                  companyLocationAssignAddress(address: $address, addressTypes: $addressTypes, locationId: $locationId) {
                                    addresses {
                                        address1
                                        city
                                        zip
                                    }
                                    userErrors {
                                      field
                                      message
                                    }
                                  }
                                }";

            var variables = new
            {
                address = new {
                    address1 = customerObj.Address,
                    city = customerObj.City,
                    zip = customerObj.PostCode,
                },
                addressTypes = new[] { "SHIPPING" },
                locationId = locationId
            };

            var payload = new
            {
                query = mutation,
                variables
            };

            var jsonPayload = JsonConvert.SerializeObject(payload);

           var result = await _shopifyHelperServices.SendGraphQLRequestAsync(jsonPayload);
        }


        public async Task UpdateCustomerOnShopifyFromContact(long customerId, Contact contact)
        {
            List<string> errors = new List<string>();
            var mutation = @"
                            mutation customerUpdate($input: CustomerInput!) {
                              customerUpdate(input: $input) {
                                userErrors {
                                  field
                                  message
                                }
                                customer {
                                  id
                                  firstName
                                  lastName
                                }
                              }
                            }";

            var variables = new
            {
                input = new
                {
                    id = $"gid://shopify/Customer/{customerId}",
                    firstName = contact.FirstName,
                    lastName = contact.LastName,
                    email = contact.Email,
                    phone = contact.MobilePhone,
                }
            };

            var payload = new
            {
                query = mutation,
                variables
            };

            var jsonPayload = JsonConvert.SerializeObject(payload);

            // Send the request
            var response = await _shopifyHelperServices.SendGraphQLRequestAsync(jsonPayload);

            // Handle the response
            if (response.errors != null)
            {
                foreach (var error in response.errors)
                {
                    errors.Add(error.Message);
                }
            }
            else if (response.data.customerUpdate.userErrors.Count > 0)
            {
                foreach (var error in response.data.customerUpdate.userErrors)
                {
                    var errorMessage = $"{error.message}";
                    errors.Add(errorMessage);
                }
            }
            else
            {
                var updatedCustomer = response.data.customerUpdate.customer;
            }

            var integrationErrors = _shopifyHelperServices.UpdateErrors(errors, contact.IntegrationErrorMessage);
            contact.IntegrationErrorMessage = JsonConvert.SerializeObject(integrationErrors);
            await _contactRepository.Update(contact);
        }

        public async Task<bool> DeleteCustomer(DAL.Models.Customer nosoCustomer)
        {
            if (nosoCustomer.IsPrivateCustomer == true)
            {
                var nosoPrivateContact = await _shopifyCustomerHelperServices.CreateOrUpdateCustomerAsContact(nosoCustomer);

                if (nosoPrivateContact.ShopifyId != null && nosoPrivateContact.ShopifyId > 0)
                {
                    await DeleteShopifyCustomerAsync(nosoPrivateContact.ShopifyId ?? 0);
                }

            }
            else
            {
                if (nosoCustomer.ShopifyId != null || nosoCustomer.ShopifyId >= 0)
                {
                    await DeleteShopifyCompanyAsync(nosoCustomer.ShopifyId ?? 0);
                }
            }

            return true;
        }

        public async Task SyncContactAddressRelations(int customerId)
        {
            var contactAddressRelations = await _contactAddressRelationRepository.GetMultiple(x => x.CustomerId == customerId);
            var contacts = await _contactRepository.GetMultiple(x => x.Customer_Id == customerId);
            var addresses = await _customerAddressRepository.GetMultiple(x => x.Customer_Id == customerId);

            // Cleanup old contact-address relations
            if (contactAddressRelations != null && contactAddressRelations.Any())
            {
                foreach (var relation in contactAddressRelations)
                {
                    if (!contacts.Any(c => c.Id == relation.ContactId) || !addresses.Any(a => a.Id == relation.CustomerAddressId))
                    {
                        await _contactAddressRelationRepository.Delete(relation);
                    }
                }
            }

            // Add missing relations between contacts and addresses
            foreach (var contact in contacts)
            {
                foreach (var address in addresses)
                {
                    var contactAddressRelation = contactAddressRelations.FirstOrDefault(r => r.ContactId == contact.Id && r.CustomerAddressId == address.Id);
                    if (contactAddressRelation == null)
                    {
                        contactAddressRelation = new ContactAddressRelation
                        {
                            CustomerId = customerId,
                            ContactId = contact.Id,
                            CustomerAddressId = address.Id
                        };
                        contactAddressRelation = await _contactAddressRelationRepository.Add(contactAddressRelation);
                    }

                    if (contact != null && contact.ShopifyId != null && contact.ShopifyId > 0)
                    {
                        await SyncShopifyCustomerAddress(contact.ShopifyId ?? 0, address, contactAddressRelation);
                    }
                }
            }
        }

        public async Task<bool> DeleteShopifyCompanyAsync(long companyId)
        {
            var mutation = @"
            mutation companyDelete($id: ID!) {
                companyDelete(id: $id) {
                    deletedCompanyId
                    userErrors {
                        field
                        message
                    }
                }
            }";

            var variables = new
            {
                id = $"gid://shopify/Company/{companyId}",
            };

            var payload = new
            {
                query = mutation,
                variables
            };

            var jsonPayload = JsonConvert.SerializeObject(payload);

            // Assuming you have a method to send the request
            var response = await _shopifyHelperServices.SendGraphQLRequestAsync(jsonPayload);

            // Handle the response
            if (response.errors != null)
            {
                foreach (var error in response.errors)
                {
                    Console.WriteLine($"Error: {error.message}");
                }
            }
            else if (response.data.companyDelete.userErrors.Count > 0)
            {
                foreach (var error in response.data.companyDelete.userErrors)
                {
                    Console.WriteLine($"User Error: {error.message}");
                }
            }
            else
            {
                var deletedCompanyId = response.data.companyDelete.deletedCompanyId;
                Console.WriteLine($"Company with ID {deletedCompanyId} was deleted.");
            }

            return true;
        }

        public async Task SyncCustomerAddress(CustomerAddress customerAddress)
        {
            var customerObj = await _customerRepository.GetById(customerAddress.Customer_Id);
            if (customerObj != null)
            {
                Contact privateContact = null;
                if (customerObj.IsPrivateCustomer == true)
                {
                    privateContact = await _shopifyCustomerHelperServices.CreateOrUpdateCustomerAsContact(customerObj, true);
                }

                //
                await SyncContactAddressRelations(customerObj.Id);

                var contactAddressRelations = await _contactAddressRelationRepository.GetMultiple(x => x.CustomerId == customerObj.Id && x.CustomerAddressId == customerAddress.Id);
                if (contactAddressRelations != null && contactAddressRelations.Any())
                {
                    if (customerObj.IsPrivateCustomer == true)
                    {
                        var privateContactId = privateContact != null ? privateContact.Id : 0;

                        contactAddressRelations = contactAddressRelations.Where(x => x.ContactId == privateContactId).ToList();
                    }
                    else
                    {
                        //
                    }

                    var contactIds = contactAddressRelations.Select(x => x.ContactId).ToList();
                    var contacts = await _contactRepository.GetMultiple(x => contactIds.Contains(x.Id));

                    foreach (var contactAddressRelation in contactAddressRelations)
                    {
                        var contactObj = contacts.FirstOrDefault(x => x.Id == contactAddressRelation.ContactId);
                        if (contactObj != null && contactObj.ShopifyId != null && contactObj.ShopifyId > 0)
                        {
                            await SyncShopifyCustomerAddress(contactObj.ShopifyId ?? 0, customerAddress, contactAddressRelation);
                        }
                    }
                }
            }
        }

        public async Task SyncAllCustomersAddres(int customerId, long shopifyCustomerId)
        {
            var customerAddresses = await _customerAddressRepository.GetMultiple(x => x.Customer_Id == customerId);

            if (customerAddresses != null && customerAddresses.Any())
            {
                var shopifyCustomer = await _shopifyCustomerHelperServices.ReadCustomerByIdFromShopify(shopifyCustomerId);
                if (shopifyCustomer != null)
                {
                    foreach (var customerAddress in customerAddresses)
                    {
                        var shopifyCustomerAddress = await CreateOrUpdateShopifyCustomerAddress(shopifyCustomerId, customerAddress);
                    }
                }
            }
        }

        public async Task<bool> DeleteShopifyCustomerAsync(long customerId)
        {
            string customerIdStr = $"gid://shopify/Customer/{customerId}";
            var payload = new
            {
                operationName = "DeleteCustomer",
                query = @"
                            mutation DeleteCustomer($customer: CustomerDeleteInput!) {
                                customerDelete(input: $customer) {
                                    deletedCustomerId
                                    userErrors {
                                        message
                                        __typename
                                    }
                                    __typename
                                }
                            }",
                variables = new
                {
                    customer = new
                    {
                        id = customerIdStr
                    }
                }
            };

            // Create the JSON payload for the POST request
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
            else if (response.data.customerDelete.userErrors.Count > 0)
            {
                foreach (var error in response.data.customerDelete.userErrors)
                {
                    Console.WriteLine($"User Error: {error.message}");
                }
            }
            else
            {
                var deletedCustomerId = response.data.customerDelete.deletedCustomerId;
                Console.WriteLine($"Customer with ID {deletedCustomerId} was deleted.");
            }

            return true;
        }

        public async Task<ContactAddressRelation> SyncShopifyCustomerAddress(long shopifyCustomerId, CustomerAddress nosoCustomerAddress, ContactAddressRelation contactAddressRelation)
        {
            var config = await _shopifyHelperServices.GetConfiguration();

            CustomerAddressService customerAddressService = new CustomerAddressService(config.ShopUrl, config.AccessToken);

            List<string> errors = new List<string>();

            Address address = new Address();

            if (contactAddressRelation.ShopifyId != null && contactAddressRelation.ShopifyId > 0)
            {
                try
                {
                    address = await customerAddressService.GetAsync(shopifyCustomerId, contactAddressRelation.ShopifyId ?? 0);
                }
                catch
                {
                    // sometime customer deleted on shoppify
                    address = new Address();
                    contactAddressRelation.ShopifyId = null;
                }
            }

            address.Address1 = nosoCustomerAddress.Address1;
            address.Address2 = nosoCustomerAddress.Address2;
            address.City = nosoCustomerAddress.City;
            address.Country = nosoCustomerAddress.Country;
            address.Zip = nosoCustomerAddress.PostCode;

            try
            {
                if (address.Id != null && address.Id != 0)
                {
                    address = await customerAddressService.UpdateAsync(shopifyCustomerId, (long)address.Id, address);
                }
                else
                {
                    address = await customerAddressService.CreateAsync(shopifyCustomerId, address);
                }
            }
            catch (Exception ex)
            {
                errors.Add(ex.Message);
            }

            if (address != null && address.Id != null && address.Id != 0)
            {
                contactAddressRelation.ShopifyId = address.Id;
            }

            var integrationErrors = _shopifyHelperServices.UpdateErrors(errors, nosoCustomerAddress.IntegrationErrorMessage);
            contactAddressRelation.IntegrationErrorMessage = JsonConvert.SerializeObject(integrationErrors);

            contactAddressRelation = await _contactAddressRelationRepository.Update(contactAddressRelation);


            return contactAddressRelation;
        }

        public async Task<Address> CreateOrUpdateShopifyCustomerAddress(long shopifyCustomerId, CustomerAddress nosoCustomerAddress)
        {
            var config = await _shopifyHelperServices.GetConfiguration();

            CustomerAddressService customerAddressService = new CustomerAddressService(config.ShopUrl, config.AccessToken);

            List<string> errors = new List<string>();
            Address address = new Address();
            if (nosoCustomerAddress.ShopifyId != null && nosoCustomerAddress.ShopifyId > 0)
            {
                try
                {
                    address = await customerAddressService.GetAsync(shopifyCustomerId, nosoCustomerAddress.ShopifyId ?? 0);
                }
                catch
                {
                    // sometime customer deleted on shoppify
                    address = new Address();
                    nosoCustomerAddress.ShopifyId = null;
                }
            }

            address.Address1 = nosoCustomerAddress.Address1;
            address.Address2 = nosoCustomerAddress.Address2;
            address.City = nosoCustomerAddress.City;
            address.Country = nosoCustomerAddress.Country;
            address.Zip = nosoCustomerAddress.PostCode;

            try
            {
                if (address.Id != null && address.Id != 0)
                {
                    address = await customerAddressService.UpdateAsync(shopifyCustomerId, (long)address.Id, address);
                }
                else
                {
                    address = await customerAddressService.CreateAsync(shopifyCustomerId, address);
                }
            }
            catch (Exception ex)
            {
                errors.Add(ex.Message);
            }

            nosoCustomerAddress.ShopifyId = address.Id;

            var integrationErrors = _shopifyHelperServices.UpdateErrors(errors, nosoCustomerAddress.IntegrationErrorMessage);
            nosoCustomerAddress.IntegrationErrorMessage = JsonConvert.SerializeObject(integrationErrors);
            nosoCustomerAddress = await _customerAddressRepository.Update(nosoCustomerAddress);

            return address;
        }

        public async Task<bool> ReassignContactToNewCompany(Contact existingContact, Contact newContact)
        {
            var shopifyContactId = existingContact.ShopifyId;
            if (shopifyContactId != null && shopifyContactId > 0)
            {
                bool isRemoved = await _shopifyCustomerHelperServices.RemoveCustomerContactFromCompanyOnShopify(existingContact);
                if (isRemoved)
                {
                    // Take the reference from existngContact and set it to newContact
                    newContact.ShopifyId = shopifyContactId;
                    existingContact.ShopifyId = null;
                    existingContact.ShopifyCompanyContactId = null;

                    // Clear email validation from new customer
                    var newCustomer = await _customerRepository.GetSingle(x => x.Id == newContact.Customer_Id);
                    if (newCustomer != null) await removeEmailValidationFromCustomer(newCustomer);

                    // Add email validation to old customer
                    await addEmailValidationToOldContactCustomer(existingContact.Customer_Id);

                    existingContact.IntegrationErrorMessage = newContact.IntegrationErrorMessage; // So that, when we go there, it will show open to switch!

                    await _contactRepository.Update(existingContact);
                    await _contactRepository.Update(newContact);

                    // Sync contact!
                    await SyncContact(newContact);
                }
            }
            return true;
        }

        private async Task removeEmailValidationFromCustomer(Customer customerObj)
        {
            var errorJson = customerObj.IntegrationErrorMessage;

            var errors = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(errorJson);
            bool modified = false;

            if (errors != null && errors.TryGetValue("shopify", out var messages))
            {
                var newMessages = messages.Where(m => !m.Contains("Email has already been taken", StringComparison.OrdinalIgnoreCase)).ToList();

                if (newMessages.Count == 0)
                {
                    errors.Remove("shopify");
                }
                else
                {
                    errors["shopify"] = newMessages;
                }

                modified = true;
            }

            if (modified)
            {
                customerObj.IntegrationErrorMessage = errors.Count == 0 ? null : JsonConvert.SerializeObject(errors);
                await _customerRepository.Update(customerObj);
            }
        }

        private async Task addEmailValidationToOldContactCustomer(int oldCustomerId)
        {
            var oldCustomer = await _customerRepository.GetSingle(x => x.Id == oldCustomerId);
            if (oldCustomer != null)
            {
                var oldErrors = new Dictionary<string, List<string>>();

                if (!string.IsNullOrEmpty(oldCustomer.IntegrationErrorMessage))
                {
                    oldErrors = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(oldCustomer.IntegrationErrorMessage) ?? new Dictionary<string, List<string>>();
                }

                if (!oldErrors.ContainsKey("shopify"))
                {
                    oldErrors["shopify"] = new List<string>();
                }

                if (!oldErrors["shopify"].Any(m => m.Contains("Email has already been taken", StringComparison.OrdinalIgnoreCase)))
                {
                    oldErrors["shopify"].Add("Email has already been taken");
                    oldCustomer.IntegrationErrorMessage = JsonConvert.SerializeObject(oldErrors);
                    await _customerRepository.Update(oldCustomer);
                }
            }
        }

        public async Task<bool> DeleteCustomerAddress(CustomerAddress customerAddress)
        {
            var config = await _shopifyHelperServices.GetConfiguration();

            CustomerAddressService customerAddressService = new CustomerAddressService(config.ShopUrl, config.AccessToken);

            if (customerAddress != null)
            {
                var customerObj = await _customerRepository.GetById(customerAddress.Customer_Id);
                if (customerObj != null)
                {
                    Contact privateContact = null;
                    if (customerObj.IsPrivateCustomer == true)
                    {
                        privateContact = await _shopifyCustomerHelperServices.CreateOrUpdateCustomerAsContact(customerObj, true);
                    }

                    var contactAddressRelations = await _contactAddressRelationRepository.GetMultiple(x => x.CustomerId == customerObj.Id && x.CustomerAddressId == customerAddress.Id);
                    if (contactAddressRelations != null && contactAddressRelations.Any())
                    {
                        if (customerObj.IsPrivateCustomer == true)
                        {
                            var privateContactId = privateContact != null ? privateContact.Id : 0;

                            contactAddressRelations = contactAddressRelations.Where(x => x.ContactId == privateContactId).ToList();
                        }
                        else
                        {
                            //
                        }

                        var contactIds = contactAddressRelations.Select(x => x.ContactId).ToList();
                        var contacts = await _contactRepository.GetMultiple(x => contactIds.Contains(x.Id));

                        foreach (var contactAddressRelation in contactAddressRelations)
                        {
                            var contactObj = contacts.FirstOrDefault(x => x.Id == contactAddressRelation.ContactId);
                            if (contactObj != null && contactObj.ShopifyId != null && contactObj.ShopifyId > 0)
                            {
                                using (var client = new HttpClient())
                                {
                                    var status = customerAddressService.DeleteAsync(contactObj.ShopifyId ?? 0, customerAddress.ShopifyId ?? 0).Status;
                                }
                            }
                        }
                    }

                    //
                    await SyncContactAddressRelations(customerObj.Id);
                }
            }

            return true;
        }


        #region Contact
        public async Task SyncContact(Contact contact)
        {
            var customerObj = await _customerRepository.GetById(contact.Customer_Id);
            if (customerObj != null)
            {
                if (customerObj.IsPrivateCustomer == true)
                {
                    var privateContact = await _shopifyCustomerHelperServices.CreateOrUpdateCustomerAsContact(customerObj, true);
                    if (privateContact == null)
                    {
                        await SyncCustomer(customerObj);
                    }
                    else
                    {
                        if (contact.Id == privateContact.Id)
                        {
                            await SyncCustomerToShopifyFromContact(privateContact);
                        }
                    }
                }
                else
                {
                    var shopifyCustomerId = await SyncCustomerToShopifyFromContact(contact);
                    var shopifyCompanyId = customerObj.ShopifyId ?? 0;

                    if (shopifyCustomerId > 0 && shopifyCompanyId > 0)
                    {
                        await _shopifyCustomerHelperServices.AssignCustomerAsCompanyContact(shopifyCustomerId, shopifyCompanyId);
                    }
                }

                //
                await SyncContactAddressRelations(customerObj.Id);
            }
        }

        public async Task<bool> DeleteContact(Contact nosoContact)
        {
            if (nosoContact != null && nosoContact.ShopifyId != null & nosoContact.ShopifyId > 0)
            {
                var customerObj = await _customerRepository.GetById(nosoContact.Customer_Id);
                if (customerObj != null)
                {
                    if (customerObj.IsPrivateCustomer == true)
                    {
                        var privateContact = await _shopifyCustomerHelperServices.CreateOrUpdateCustomerAsContact(customerObj, true);
                        if (privateContact != null
                            && nosoContact.Id == privateContact.Id
                            && privateContact.ShopifyId != null && privateContact.ShopifyId > 0)
                        {
                            throw new Exception("Contact used in shopify");
                        }
                    }
                    else
                    {
                        await DeleteShopifyCustomerAsync(nosoContact.ShopifyId ?? 0);
                    }
                }
            }

            return true;
        }

        public bool CheckForEmailConflictOnShopify(string errorJson)
        {
            bool isEmailConflict = false;
            try
            {
                var errorObj = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(errorJson);
                if (errorObj != null && errorObj.TryGetValue("shopify", out var messages))
                {
                    isEmailConflict = messages.Any(msg => msg.Contains("Email has already been taken", StringComparison.OrdinalIgnoreCase));
                }
            }
            catch (Exception ex)
            {
            }
            return isEmailConflict;
        }


        #endregion
    }
}
