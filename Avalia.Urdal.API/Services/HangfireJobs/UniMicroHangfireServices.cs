using AutoMapper;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Hangfire;
using Newtonsoft.Json;
using System;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.Extensions.Configuration;

namespace Avalia.Urdal.API.Services.HangfireJobs
{
    public class UniMicroHangfireServices : IUniMicroHangfireServices
    {
        private readonly ILoggerManager _logger;
        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IMapper _mapper;
        private readonly IAdminDBRepository<Tenant> _adminRepository;

        public UniMicroHangfireServices(
            ILoggerManager logger,
            IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider,
            IDBBackgroundActionsManager backgroundActionsManager,
            IMapper mapper,
            IAdminDBRepository<Tenant> adminRepository)
        {
            _logger = logger;
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _mapper = mapper;
            _adminRepository = adminRepository;
        }

        [AutomaticRetry(Attempts = 0)]
        public async Task SyncCustomerFromUniMicroWithHangfire(
            string domain,
            UniMicroEventResponse model)
        {
            try
            {
                var strVal = model.Entity?.ToString();
                if (!string.IsNullOrEmpty(strVal))
                {
                    var tenant = await _adminRepository.GetSingle(x => x.Domain.ToLower() == domain.ToLower());
                    if (tenant != null)
                    {
                        var uniMicroCustomer = JsonConvert.DeserializeObject<UniMicroCustomerModel>(strVal);
                        if (uniMicroCustomer != null && uniMicroCustomer.ID > 0)
                        {
                            IDBRepository<Customer> _customerRepository = new DBRepository<Customer>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                            IDBRepository<Contact> _contactRepository = new DBRepository<Contact>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                            IDBRepository<CustomerAddress> _customerAddressRepository = new DBRepository<CustomerAddress>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                            IDBProcedureRepository _procedureRepository = new DBProcedureRepository(_configuration, _connectionStringProvider, tenant);

                            // Upsert customer placeholder - creates or returns existing customer by UniMicro_Id
                            var customerObjId = await _procedureRepository.UpsertCustomerForUniMicro(uniMicroCustomer.ID);
                            var existingCustomer = await _customerRepository.GetById(customerObjId);

                            // Map UniMicro customer to Digitool customer
                            existingCustomer.UniMicro_Id = uniMicroCustomer.ID;

                            existingCustomer.Custom_Number = uniMicroCustomer.CustomerNumber;

                            existingCustomer.Name = uniMicroCustomer.Info?.Name;
                            existingCustomer.OrganizationNumber = uniMicroCustomer.OrgNumber;
                            existingCustomer.UpdatedAt = DateTime.Now;
                            
                            if (uniMicroCustomer.Info?.DefaultEmail != null)
                            {
                                var emailObj = JsonConvert.DeserializeObject<dynamic>(uniMicroCustomer.Info.DefaultEmail.ToString());
                                if (emailObj?.EmailAddress != null)
                                {
                                    existingCustomer.Email = emailObj.EmailAddress.ToString();
                                }
                            }

                            if (uniMicroCustomer.Info?.DefaultPhone != null)
                            {
                                var phoneObj = JsonConvert.DeserializeObject<dynamic>(uniMicroCustomer.Info.DefaultPhone.ToString());
                                if (phoneObj?.PhoneNumber != null)
                                {
                                    existingCustomer.Phone = phoneObj.PhoneNumber.ToString();
                                }
                            }

                            // Handle addresses
                            if (uniMicroCustomer.Info?.InvoiceAddress != null)
                            {
                                var invoiceAddress = JsonConvert.DeserializeObject<UniMicroAddressModel>(uniMicroCustomer.Info.InvoiceAddress.ToString());
                                if (invoiceAddress != null)
                                {
                                    existingCustomer.Address = invoiceAddress.AddressLine1;
                                    existingCustomer.PostCode = invoiceAddress.PostalCode;
                                    existingCustomer.City = invoiceAddress.City;
                                }
                            }

                            // Save or update customer
                            if (existingCustomer.Id == 0)
                            {
                                await _customerRepository.Add(existingCustomer);
                            }
                            else
                            {
                                await _customerRepository.Update(existingCustomer);
                            }

                            // Sync contacts
                            if (uniMicroCustomer.Info?.Contacts != null && uniMicroCustomer.Info.Contacts.Any())
                            {
                                foreach (var contactData in uniMicroCustomer.Info.Contacts)
                                {
                                    var contactObj = JsonConvert.DeserializeObject<dynamic>(contactData.ToString());
                                    if (contactObj?.ID != null)
                                    {
                                        int contactId = (int)contactObj.ID;
                                        var existingContact = await _contactRepository.GetSingle(x => x.UniMicro_Id == contactId);
                                        
                                        if (existingContact == null)
                                        {
                                            existingContact = new Contact
                                            {
                                                Customer_Id = existingCustomer.Id
                                            };
                                        }

                                        existingContact.UniMicro_Id = contactId;
                                        
                                        // Parse name into FirstName and LastName
                                        var name = contactObj.Name?.ToString();
                                        if (!string.IsNullOrEmpty(name))
                                        {
                                            var nameParts = name.Split(' ', 2);
                                            existingContact.FirstName = nameParts[0];
                                            if (nameParts.Length > 1)
                                            {
                                                existingContact.LastName = nameParts[1];
                                            }
                                        }
                                        
                                        existingContact.Email = contactObj.Email?.ToString();
                                        existingContact.MobilePhone = contactObj.PhoneNumber?.ToString();

                                        if (existingContact.Id == 0)
                                        {
                                            await _contactRepository.Add(existingContact);
                                        }
                                        else
                                        {
                                            await _contactRepository.Update(existingContact);
                                        }
                                    }
                                }
                            }

                            // Sync addresses
                            if (uniMicroCustomer.Info?.Addresses != null && uniMicroCustomer.Info.Addresses.Any())
                            {
                                foreach (var addressData in uniMicroCustomer.Info.Addresses)
                                {
                                    var addressObj = JsonConvert.DeserializeObject<UniMicroAddressModel>(addressData.ToString());
                                    if (addressObj != null && addressObj.ID > 0)
                                    {
                                        int uniMicroAddressId = addressObj.ID;
                                        var existingAddress = await _customerAddressRepository.GetSingle(x => x.UniMicro_Id == uniMicroAddressId);
                                        
                                        if (existingAddress == null)
                                        {
                                            existingAddress = new CustomerAddress
                                            {
                                                Customer_Id = existingCustomer.Id
                                            };
                                        }

                                        existingAddress.UniMicro_Id = addressObj.ID;
                                        existingAddress.Address1 = addressObj.AddressLine1;
                                        existingAddress.Address2 = addressObj.AddressLine2;
                                        existingAddress.PostCode = addressObj.PostalCode;
                                        existingAddress.City = addressObj.City;
                                        existingAddress.Country = addressObj.Country;

                                        if (existingAddress.Id == 0)
                                        {
                                            await _customerAddressRepository.Add(existingAddress);
                                        }
                                        else
                                        {
                                            await _customerAddressRepository.Update(existingAddress);
                                        }
                                    }
                                }
                            }

                            _logger.LogInfo($"Successfully synced customer from UniMicro: {uniMicroCustomer.ID} - {existingCustomer.Name}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("SyncCustomerFromUniMicroWithHangfire() - " + ex.ToString());
            }
        }

        [AutomaticRetry(Attempts = 0)]
        public async Task SyncProductFromUniMicroWithHangfire(
            string domain,
            UniMicroEventResponse model)
        {
            try
            {
                var strVal = model.Entity?.ToString();
                if (!string.IsNullOrEmpty(strVal))
                {
                    var tenant = await _adminRepository.GetSingle(x => x.Domain.ToLower() == domain.ToLower());
                    if (tenant != null)
                    {
                        var uniMicroProduct = JsonConvert.DeserializeObject<UniMicroProduct>(strVal);
                        if (uniMicroProduct != null && uniMicroProduct.ID > 0)
                        {
                            IDBRepository<Product> _productRepository = new DBRepository<Product>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                            IDBRepository<ProductUnit> _productUnitsRepository = new DBRepository<ProductUnit>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                            IDBProcedureRepository _procedureRepository = new DBProcedureRepository(_configuration, _connectionStringProvider, tenant);

                            // Upsert product placeholder - creates or returns existing product by UniMicro_Id
                            var productObjId = await _procedureRepository.UpsertProductForUniMicro(uniMicroProduct.ID);
                            var existingProduct = await _productRepository.GetById(productObjId);

                            // Map UniMicro product to Digitool product
                            existingProduct.UniMicro_Id = uniMicroProduct.ID;
                            existingProduct.Name = uniMicroProduct.Name;
                            existingProduct.Number = uniMicroProduct.ExternalProductNumber;
                            existingProduct.Description = uniMicroProduct.Description;
                            existingProduct.SalesPrice = (decimal?)uniMicroProduct.PriceExVat;
                            existingProduct.CostPrice = (decimal?)uniMicroProduct.CostPrice;
                            existingProduct.UpdatedAt = DateTime.Now;

                            // Map VAT type
                            if (uniMicroProduct.VatTypeID.HasValue)
                            {
                                switch (uniMicroProduct.VatTypeID.Value)
                                {
                                    case 1: // 0%
                                        existingProduct.VATId = 0;
                                        break;
                                    case 2: // 12%
                                        existingProduct.VATId = 12;
                                        break;
                                    case 3: // 15%
                                        existingProduct.VATId = 15;
                                        break;
                                    case 4: // 25%
                                        existingProduct.VATId = 25;
                                        break;
                                    default:
                                        existingProduct.VATId = 25;
                                        break;
                                }
                            }

                            // Map unit - find by name or ISO name
                            if (!string.IsNullOrEmpty(uniMicroProduct.Unit))
                            {
                                var unit = await _productUnitsRepository.GetSingle(x => x.Name == uniMicroProduct.Unit || x.Iso_Name == uniMicroProduct.Unit);
                                if (unit != null)
                                {
                                    existingProduct.UnitId = unit.Id;
                                }
                            }

                            // Save or update product
                            if (existingProduct.Id == 0)
                            {
                                await _productRepository.Add(existingProduct);
                            }
                            else
                            {
                                await _productRepository.Update(existingProduct);
                            }

                            _logger.LogInfo($"Successfully synced product from UniMicro: {uniMicroProduct.ID} - {existingProduct.Name}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("SyncProductFromUniMicroWithHangfire() - " + ex.ToString());
            }
        }
    }
}
