using ShopifySharp;
using System.Linq;
using System.Threading.Tasks;
using System;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.BLL.Models;
using System.Collections.Generic;
using Newtonsoft.Json;
using Avalia.Urdal.API.Services.Integration.Shopify.Interfaces;
using Microsoft.Extensions.Configuration;

namespace Avalia.Urdal.API.Services.Integration.Shopify
{
    public class ShopifyIncomingCustomerServices : IShopifyIncomingCustomerServices
    {
        private readonly IDBRepository<DAL.Models.Order> _orderRepository;
        private readonly IDBRepository<DAL.Models.Customer> _customerRepository;

        private readonly IDBRepository<Contact> _contactRepository;
        private readonly IDBRepository<CustomerPriority> _customerPriorityRepository;
        private readonly IDBRepository<CustomerIndustry> _customerIndustryRepository;
        private readonly IDBRepository<DeliveryTerm> _deliveryTermRepository;

        private readonly ICustomerService _customerServices;
        private readonly IShopifyHelperServices _shopifyHelperServices;
        private readonly IConfiguration _configuration;
        private readonly IDBProcedureRepository _dbProcedureRepo;
        public ShopifyIncomingCustomerServices(IDBRepository<DAL.Models.Order> orderRepository,
                IDBRepository<DAL.Models.Customer> customerRepository,
                IDBRepository<Contact> contactRepository,
                IDBRepository<CustomerPriority> customerPriorityRepository,
                IDBRepository<CustomerIndustry> customerIndustryRepository,
                IDBRepository<DeliveryTerm> deliveryTermRepository,
                ICustomerService customerServices,
                IShopifyHelperServices shopifyHelperServices,
                IDBProcedureRepository dbProcedureRepo,
                IConfiguration configuration)
        {
            _orderRepository = orderRepository;
            _customerRepository = customerRepository;

            _contactRepository = contactRepository;
            _customerPriorityRepository = customerPriorityRepository;
            _customerIndustryRepository = customerIndustryRepository;
            _deliveryTermRepository = deliveryTermRepository;

            _customerServices = customerServices;
            _shopifyHelperServices = shopifyHelperServices;
            _dbProcedureRepo = dbProcedureRepo;
            _configuration = configuration;
        }

        public async Task<DAL.Models.Customer> SyncCustomerFromShopify(DAL.Models.Order digitoolOrder, ShopifySharp.Order shopifyOrder)
        {
            bool createGuestUser = false;
            ShopifySharp.Customer shopifyCustomer = shopifyOrder.Customer;
            Address billingAddress = shopifyOrder.BillingAddress;
            Address shippingAddress = shopifyOrder.ShippingAddress;
            if (shopifyCustomer != null && shopifyCustomer.Id != null && shopifyCustomer.Id > 0)
            {
                if (shopifyCustomer != null)
                {
                    var shopifyCustomerId = shopifyCustomer.Id;
                    int digitoolCustomerId = 0;
                    int digitoolContactId = 0;

                    string customerName = shopifyCustomer.FirstName + " " + shopifyCustomer.LastName;
                    string customerEmail = shopifyCustomer.Email;
                    string customerInfo =
                        $"<strong>Shopify Order Information</strong><br/>" +
                        $"Name: {customerName}<br/>" +
                        $"Email: {customerEmail}<br/><br/>" +

                        $"<strong>Shipping Address</strong><br/>" +
                        $"Name: {shippingAddress?.Name}<br/>" +
                        $"Address: {shippingAddress?.Address1} {shippingAddress?.Address2}<br/>" +
                        $"ZIP: {shippingAddress?.Zip}<br/>" +
                        $"City: {shippingAddress?.City}<br/>" +
                        $"Country: {shippingAddress?.Country}<br/><br/>" +

                        $"<strong>Billing Address</strong><br/>" +
                        $"Name: {billingAddress?.Name}<br/>" +
                        $"Address: {billingAddress?.Address1} {billingAddress?.Address2}<br/>" +
                        $"ZIP: {billingAddress?.Zip}<br/>" +
                        $"City: {billingAddress?.City}<br/>" +
                        $"Country: {billingAddress?.Country}";

                    digitoolOrder.Description = customerInfo;

                    // Try to locate contact by Shopify ID
                    var digitoolContact = await _contactRepository.GetSingle(x => x.ShopifyId == shopifyCustomerId);
                    bool isFromContact = digitoolContact != null;

                    if (isFromContact)
                    {
                        digitoolContactId = digitoolContact.Id;

                        // Get the parent customer (company)
                        var digitoolCompany = await _customerRepository.GetSingle(x => x.Id == digitoolContact.Customer_Id);
                        if (digitoolCompany != null)
                        {
                            digitoolCustomerId = digitoolCompany.Id;
                        }
                    }
                    else
                    {

                        // Try to locate customer directly by Shopify ID
                        var digitoolCustomer = await _customerRepository.GetSingle(x => x.ShopifyId == shopifyCustomer.Id);

                        if (digitoolCustomer != null)
                        {
                            digitoolCustomerId = digitoolCustomer.Id;

                            var customerStr = JsonConvert.SerializeObject(shopifyCustomer);
                            var convertedCustomer = JsonConvert.DeserializeObject<ShopifyCustomerResponse>(customerStr);
                            await SyncCustomerFromShopifyCustomer(convertedCustomer, digitoolCustomer);
                        }
                        else if (!createGuestUser)
                        {
                            // No match: use the configured "Guest Customer" mapping
                            int guestMapingId = Int32.Parse(_configuration["ShopifyGuestMappingCustomerId"]);
                            var guestMappingCustomer = await _customerRepository.GetSingle(x => x.Id == guestMapingId);

                            if (guestMappingCustomer != null)
                            {
                                digitoolCustomerId = guestMappingCustomer.Id;
                            }
                        }
                        else
                        {
                            var customerObjId = await _dbProcedureRepo.UpsertCustomerForShopify(shopifyCustomer.Id ?? 0);
                            // Still nothing matched: this is a new private customer create!
                            var customerStr = JsonConvert.SerializeObject(shopifyCustomer);
                            var convertedCustomer = JsonConvert.DeserializeObject<ShopifyCustomerResponse>(customerStr);
                            var newCustomer = new DAL.Models.Customer() { Id = customerObjId, CustomerType = "private" };
                            newCustomer = await SyncCustomerFromShopifyCustomer(convertedCustomer, newCustomer);
                            digitoolCustomerId = newCustomer.Id;
                        }
                    }

                    // Final assignment to order
                    digitoolOrder.CustomerId = digitoolCustomerId;
                    digitoolOrder.Contact_Id = digitoolContactId;
                    digitoolOrder = await _orderRepository.Update(digitoolOrder);
                }
            }
            return null;
        }

        public async Task<DAL.Models.Customer> SyncCustomerFromShopifyCustomer(ShopifyCustomerResponse shopifyCustomer, DAL.Models.Customer digitoolCustomer)
        {
            if (digitoolCustomer == null)
            {
                digitoolCustomer = new DAL.Models.Customer();
            }

            var nameProps = new List<string>() { shopifyCustomer.first_name, shopifyCustomer.last_name }.Where(x => !string.IsNullOrEmpty(x));

            digitoolCustomer.Name = string.Join(" ", nameProps.ToArray());

            ShopifyAddress customerAddress = new ShopifyAddress();
            customerAddress = shopifyCustomer.default_address ?? shopifyCustomer.addresses?.FirstOrDefault();

            if (customerAddress != null)
            {
                var location = customerAddress;
                digitoolCustomer.Address = $"{location.address1} {location.address2}";
                digitoolCustomer.City = location.city;
                digitoolCustomer.PostCode = location.zip;
                digitoolCustomer.Country = location.country;
            }

            digitoolCustomer.Phone = shopifyCustomer.phone;

            digitoolCustomer.Email = shopifyCustomer.email;

            long convertedValue = shopifyCustomer.id;
            if ((digitoolCustomer.ShopifyId == null || digitoolCustomer.ShopifyId == 0) && convertedValue > 0)
            {
                digitoolCustomer.ShopifyId = convertedValue;
            }

            if (string.IsNullOrEmpty(digitoolCustomer.Invoice_Email))
            {
                digitoolCustomer.Invoice_Email = digitoolCustomer.Email;
            }

            digitoolCustomer.IsActive = true;

            if (digitoolCustomer.Id == 0)
            {
                digitoolCustomer.IsCustomer = true;
                digitoolCustomer = await mapDefultFields(digitoolCustomer);

                digitoolCustomer = await _customerServices.CreateAsync(digitoolCustomer, false, false);
            }
            else
            {
                digitoolCustomer = await _customerRepository.Update(digitoolCustomer);
            }

            return digitoolCustomer;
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
