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

        public async Task SyncCustomer(Customer customerObj)
        {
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

        public async Task<bool> DeleteCustomer(Customer nosoCustomer)
        {
            if (nosoCustomer.ShopifyId != null || nosoCustomer.ShopifyId >= 0)
            {
                await DeleteShopifyCompanyAsync(nosoCustomer.ShopifyId ?? 0);
            }

            return true;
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

        public async Task SyncAllCustomersAddres(int customerId, long shopifyCustomerId)
        {
            var customerAddresses = await _customerAddressRepository.GetMultiple(x => x.Customer_Id == customerId);

            if (customerAddresses != null && customerAddresses.Any())
            {
                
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

        //private async Task removeEmailValidationFromCustomer(Customer customerObj)
        //{
        //    var errorJson = customerObj.IntegrationErrorMessage;

        //    var errors = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(errorJson);
        //    bool modified = false;

        //    if (errors != null && errors.TryGetValue("shopify", out var messages))
        //    {
        //        var newMessages = messages.Where(m => !m.Contains("Email has already been taken", StringComparison.OrdinalIgnoreCase)).ToList();

        //        if (newMessages.Count == 0)
        //        {
        //            errors.Remove("shopify");
        //        }
        //        else
        //        {
        //            errors["shopify"] = newMessages;
        //        }

        //        modified = true;
        //    }

        //    if (modified)
        //    {
        //        customerObj.IntegrationErrorMessage = errors.Count == 0 ? null : JsonConvert.SerializeObject(errors);
        //        await _customerRepository.Update(customerObj);
        //    }
        //}

        //private async Task addEmailValidationToOldContactCustomer(int oldCustomerId)
        //{
        //    var oldCustomer = await _customerRepository.GetSingle(x => x.Id == oldCustomerId);
        //    if (oldCustomer != null)
        //    {
        //        var oldErrors = new Dictionary<string, List<string>>();

        //        if (!string.IsNullOrEmpty(oldCustomer.IntegrationErrorMessage))
        //        {
        //            oldErrors = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(oldCustomer.IntegrationErrorMessage) ?? new Dictionary<string, List<string>>();
        //        }

        //        if (!oldErrors.ContainsKey("shopify"))
        //        {
        //            oldErrors["shopify"] = new List<string>();
        //        }

        //        if (!oldErrors["shopify"].Any(m => m.Contains("Email has already been taken", StringComparison.OrdinalIgnoreCase)))
        //        {
        //            oldErrors["shopify"].Add("Email has already been taken");
        //            oldCustomer.IntegrationErrorMessage = JsonConvert.SerializeObject(oldErrors);
        //            await _customerRepository.Update(oldCustomer);
        //        }
        //    }
        //}


        #region Contact
        public async Task SyncContact(Contact contact)
        {
            var customerObj = await _customerRepository.GetById(contact.Customer_Id);
            if (customerObj != null)
            {
            }
        }

        public async Task<bool> DeleteContact(Contact nosoContact)
        {
            if (nosoContact != null && nosoContact.ShopifyId != null & nosoContact.ShopifyId > 0)
            {
                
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
