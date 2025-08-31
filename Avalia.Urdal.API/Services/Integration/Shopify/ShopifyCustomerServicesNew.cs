using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Integration.Shopify.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.Graph;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Contact = Avalia.Urdal.DAL.Models.Contact;

namespace Avalia.Urdal.API.Services.Integration.Shopify
{
    public class ShopifyCustomerServicesNew : IShopifyCustomerServicesNew
    {
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<Contact> _contactRepository;
        private readonly IDBRepository<CustomerAddress> _customerAddressesRepository;
        private readonly IDBRepository<CustomerPriority> _customerPriorityRepository;
        private readonly IShopifyHelperServices _shopifyHelperServices;
        public ShopifyCustomerServicesNew(IDBRepository<Customer> customerRepository,
            IDBRepository<CustomerAddress> customerAddressesRepository,
            IDBRepository<CustomerPriority> customerPriorityRepository,
            IDBRepository<Contact> contactRepository,
            IShopifyHelperServices shopifyHelperServices)
        {
            _shopifyHelperServices = shopifyHelperServices;
            _customerRepository = customerRepository;
            _customerAddressesRepository = customerAddressesRepository;
            _customerPriorityRepository = customerPriorityRepository;
            _contactRepository = contactRepository;
        }

        public async Task<bool> SyncCustomerToShopify(Customer digitoolCustomer, bool isDelete)
        {
            if (isDelete && digitoolCustomer.ShopifyId > 0)
            {
                await deleteShopifyCustomerAsync(digitoolCustomer.ShopifyId ?? 0);
                return true;
            }

            if (digitoolCustomer != null)
            {
                string customerPriorityName = await getPriorityName(digitoolCustomer.Priority ?? 0);
                var getAllAddresses = await _customerAddressesRepository.GetMultiple(x => x.Customer_Id == digitoolCustomer.Id);
                if (digitoolCustomer.IsPrivateCustomer == true)
                {
                    // Private customer just sync the customer!
                    await createOrUpdateCustomerOnShopifyFromPrivateCustomer(customerPriorityName, digitoolCustomer, getAllAddresses.ToList());
                }
                else
                {
                    // It is a company so do sync the contacts as the customer!
                    var getAllContacts = (await _contactRepository.GetMultiple(x => x.Customer_Id == digitoolCustomer.Id)).ToList();
                    if (getAllContacts.Any())
                    {
                        for (int i = 0; i < getAllContacts.Count(); i++)
                        {
                            await createOrUpdateCustomerOnShopifyFromContact(customerPriorityName, getAllContacts[i], getAllAddresses.ToList());
                        }
                    }
                    else
                    {
                        // No contact found should inform the user!
                    }
                    await UpdateCustomerShopifyErrorsFromContacts(digitoolCustomer.Id);
                }
            }
            return true;
        }

        public async Task UpdateCustomerShopifyErrorsFromContacts(int customerId)
        {
            var contacts = await _contactRepository.GetMultiple(x => x.Customer_Id == customerId);
            var allShopifyErrors = new List<string>();

            foreach (var contact in contacts)
            {
                if (string.IsNullOrWhiteSpace(contact.IntegrationErrorMessage))
                    continue;

                try
                {
                    var contactErrors = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(contact.IntegrationErrorMessage);
                    if (contactErrors != null && contactErrors.TryGetValue("shopify", out var shopifyErrors))
                    {
                        allShopifyErrors.AddRange(shopifyErrors);
                    }
                }
                catch
                {
                }
            }

            var customer = await _customerRepository.GetSingle(x => x.Id == customerId);
            if (customer != null)
            {
                Dictionary<string, List<string>> existingErrors;

                try
                {
                    existingErrors = string.IsNullOrWhiteSpace(customer.IntegrationErrorMessage)
                        ? new Dictionary<string, List<string>>()
                        : JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(customer.IntegrationErrorMessage)
                          ?? new Dictionary<string, List<string>>();
                }
                catch
                {
                    existingErrors = new Dictionary<string, List<string>>();
                }

                if (allShopifyErrors != null && allShopifyErrors.Any())
                {
                    existingErrors["shopify"] = allShopifyErrors;
                }
                else if (existingErrors.ContainsKey("shopify"))
                {
                    existingErrors.Remove("shopify");
                }

                customer.IntegrationErrorMessage = JsonConvert.SerializeObject(existingErrors);
                await _customerRepository.Update(customer);
            }
        }

        public async Task<bool> SyncAContactToShopify(Contact digitoolContact, bool isDelete)
        {
            if (isDelete && digitoolContact.ShopifyId > 0)
            {
                await deleteShopifyCustomerAsync(digitoolContact.ShopifyId ?? 0);
                return true;
            }

            if (digitoolContact != null)
            {
                var digitoolCustomer = await _customerRepository.GetSingle(x => x.Id == digitoolContact.Customer_Id);
                if (digitoolCustomer != null)
                {
                    string customerPriorityName = await getPriorityName(digitoolCustomer.Priority ?? 0);
                    var getAllAddresses = await _customerAddressesRepository.GetMultiple(x => x.Customer_Id == digitoolContact.Customer_Id);
                    await createOrUpdateCustomerOnShopifyFromContact(customerPriorityName, digitoolContact, getAllAddresses.ToList());
                    
                    await UpdateCustomerShopifyErrorsFromContacts(digitoolCustomer.Id);
                }
            }
            return true;
        }

        private async Task<string> getPriorityName(int? priorityId)
        {
            var allPriorities = await _customerPriorityRepository.GetAll();
            var customerPriority = allPriorities.FirstOrDefault(x => x.Id == priorityId);
            string customerPriorityName = string.Empty;
            if (customerPriority != null)
            {
                string optimizedPriorityName = CommonHelper.getSafeNameForSharepoint(customerPriority.Name);
                optimizedPriorityName = CommonHelper.ReplaceAllSpecialCharsWithUnderscore(optimizedPriorityName);
                customerPriorityName = optimizedPriorityName;
            }
            return customerPriorityName;
        }

        private async Task<Customer> createOrUpdateCustomerOnShopifyFromPrivateCustomer(string customerPriority, Customer digitoolCustomer, List<CustomerAddress> addresses)
        {
            var result = await createOrUpdateCustomerOnShopifyAsync(new ShopifyCustomerInputDto
            {
                ShopifyId = digitoolCustomer.ShopifyId,
                Email = digitoolCustomer.Email,
                Phone = digitoolCustomer.Phone,
                FirstName = digitoolCustomer.Name,
                Addresses = addresses,
                CustomerPriority = customerPriority
            });

            digitoolCustomer.ShopifyId = result.ShopifyId;
            digitoolCustomer.IntegrationErrorMessage = JsonConvert.SerializeObject(
                _shopifyHelperServices.UpdateErrors(result.Errors, digitoolCustomer.IntegrationErrorMessage)
            );

            await _customerRepository.Update(digitoolCustomer);
            return digitoolCustomer;
        }

        private async Task<Contact> createOrUpdateCustomerOnShopifyFromContact(string customerPriority, Contact digitoolContact, List<CustomerAddress> addresses)
        {
            var contactName = $"{digitoolContact.FirstName} {digitoolContact.LastName}";
            var result = await createOrUpdateCustomerOnShopifyAsync(new ShopifyCustomerInputDto
            {
                ShopifyId = digitoolContact.ShopifyId,
                Email = digitoolContact.Email,
                Phone = digitoolContact.MobilePhone,
                FirstName = digitoolContact.FirstName,
                LastName = digitoolContact.LastName,
                Note = digitoolContact.Note,
                CustomerPriority = customerPriority,
                Addresses = addresses
            });

            digitoolContact.ShopifyId = result.ShopifyId;

            var prefixedErrors = result.Errors.Select(err => $"Contact: {contactName} - {err}").ToList();
            var integrationErrors = _shopifyHelperServices.UpdateErrors(prefixedErrors, digitoolContact.IntegrationErrorMessage);

            digitoolContact.IntegrationErrorMessage = JsonConvert.SerializeObject(integrationErrors);

            return await _contactRepository.Update(digitoolContact);
        }

        private async Task<bool> deleteShopifyCustomerAsync(long customerId)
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

            var jsonPayload = JsonConvert.SerializeObject(payload);

            await _shopifyHelperServices.SendGraphQLRequestAsync(jsonPayload);

            return true;
        }

        private async Task<ShopifyCustomerCreateResult> createOrUpdateCustomerOnShopifyAsync(ShopifyCustomerInputDto inputDto)
        {
            try
            {
                var isUpdate = inputDto.ShopifyId > 0;

                var commonFields = new
                {
                    email = inputDto.Email,
                    phone = inputDto.Phone,
                    firstName = inputDto.FirstName,
                    lastName = inputDto.LastName,
                    note = inputDto.Note,
                    tags = inputDto.CustomerPriority?.Trim(),
                    addresses = inputDto.Addresses?.Select(a => new
                    {
                        address1 = a.Address1,
                        address2 = a.Address2,
                        city = a.City,
                        country = CountryHelper.GetShopifyCountryName(a.Country),
                        zip = a.PostCode
                    }).ToList()
                };

                var input = isUpdate ? MergeWithId(commonFields, $"gid://shopify/Customer/{inputDto.ShopifyId}") : commonFields;

                var mutation = isUpdate
                    ? @"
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
                                tags
                            }
                            }
                        }"
                    : @"
                    mutation customerCreate($input: CustomerInput!) {
                        customerCreate(input: $input) {
                            userErrors { field message }
                            customer { id }
                        }
                    }";

                object variables = isUpdate
                    ? new { input, id = $"gid://shopify/Customer/{inputDto.ShopifyId}" }
                    : new { input };

                var payload = new { query = mutation, variables };
                var jsonPayload = JsonConvert.SerializeObject(payload);

                var result = new ShopifyCustomerCreateResult();
                var response = await _shopifyHelperServices.SendGraphQLRequestAsync(jsonPayload);

                var errorList = new List<string>();

                if (response.errors != null)
                {
                    foreach (var error in response.errors)
                    {
                        var errorMessage = error.Message?.ToString() ?? error.ToString();
                        if (!errorList.Contains(errorMessage))
                        {
                            errorList.Add(errorMessage);
                        }
                    }
                }
                else if (!isUpdate && response.data.customerCreate.userErrors.Count > 0)
                {
                    foreach (var error in response.data.customerCreate.userErrors)
                    {
                        var errorMessage = error.message?.ToString() ?? "";
                        if (!string.IsNullOrEmpty(errorMessage) && !errorList.Contains(errorMessage))
                        {
                            errorList.Add(errorMessage);
                        }
                    }
                }
                else if (isUpdate && response.data.customerUpdate.userErrors.Count > 0)
                {
                    foreach (var error in response.data.customerUpdate.userErrors)
                    {
                        var errorMessage = error.message?.ToString() ?? "";
                        if (!string.IsNullOrEmpty(errorMessage) && !errorList.Contains(errorMessage))
                        {
                            errorList.Add(errorMessage);
                        }
                    }
                }
                else
                {
                    string id = isUpdate ? response.data.customerUpdate.customer.id : response.data.customerCreate.customer.id;
                    result.ShopifyId = _shopifyHelperServices.ExtractShopifyId(id);
                }

                result.Errors.AddRange(errorList);

                if (inputDto.ShopifyId > 0) result.ShopifyId = inputDto.ShopifyId;

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating/updating Shopify customer: {ex.Message}");
                return null;
            }
        }

        private object MergeWithId(object baseObj, string id)
        {
            var type = baseObj.GetType();
            var props = Avalia.Urdal.DAL.Infrastructure.TypeMetadataCache.GetProperties(type);

            var expando = new System.Dynamic.ExpandoObject();
            var expandoDict = (IDictionary<string, object>)expando;

            foreach (var p in props)
            {
                expandoDict[p.Name] = p.GetValue(baseObj);
            }

            expandoDict["id"] = id;
            return expando;
        }

    }
}
