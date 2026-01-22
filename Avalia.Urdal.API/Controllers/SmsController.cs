using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.DTO.Projections;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using Dapper;
using System;
using Avalia.Urdal.DAL;
using System.Reflection;
using Avalia.Urdal.API.Helpers;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class SmsController : ControllerBase
    {
        private readonly ISmsServices _smsServices;
        private readonly IDBRepository<Lead> _leadRepo;
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<Contact> _contactRepository;
        private readonly IDBRepository<Order> _orderRepository;
        private readonly IDBRepository<Equipment> _equipmentRepository;
        private readonly IDBRepository<SmsSentTrack> _smsSentTrackRepository;
        private readonly IDBRepository<Invoice> _invoiceRepository;
        private readonly IDBRepository<Offer> _offerRepository;
        private readonly IDBRepository<User> _userRepository;
        private readonly IDBRepository<ProductionOrder> _productionOrderRepository;
        public SmsController(ISmsServices smsServices,
            IDBRepository<Lead> leadRepo,
            IDBRepository<Customer> customerRepository,
            IDBRepository<Contact> contactRepository,
            IDBRepository<Order> orderRepository,
            IDBRepository<Equipment> equipmentRepository,
            IDBRepository<SmsSentTrack> smsSentTrackRepository,
            IDBRepository<Invoice> invoiceRepository,
            IDBRepository<Offer> offerRepository,
            IDBRepository<User> userRepository,
            IDBRepository<ProductionOrder> productionOrderRepository)
        {
            _smsServices = smsServices;
            _leadRepo = leadRepo;
            _customerRepository = customerRepository;
            _orderRepository = orderRepository;
            _contactRepository = contactRepository;
            _equipmentRepository = equipmentRepository;
            _smsSentTrackRepository = smsSentTrackRepository;
            _invoiceRepository = invoiceRepository;
            _offerRepository = offerRepository;
            _userRepository = userRepository;
            _productionOrderRepository = productionOrderRepository;
        }

        [HttpGet]
        [Route("read_history_by_id/{id}")]
        public async Task<SmsSentTrack> ReadHistoryById(int id)
        {
            var smsSentTrack = await _smsSentTrackRepository.GetById(id);

            return smsSentTrack;
        }

        [HttpPost]
        [Route("read_all_history")]
        public async Task<IEnumerable<DTO_SmsSentTrackSimplifiedModel>> ReadAllHistory()
        {
            var smsSentTracks = await _smsSentTrackRepository.GetAllWithProjection<DTO_SmsSentTrackSimplifiedModel>();

            smsSentTracks = smsSentTracks.OrderByDescending(x => x.DateSent);

            return smsSentTracks;
        }


        [HttpGet("get_phonenumbers/{moduleid}/{record_id}")]
        public async Task<ActionResult<List<CustomerPhoneNumber>>> GetPhoneNumbers(int record_id, int moduleId,
           [FromServices] IDBRepository<Contact> contactRepo,
           [FromServices] IDBRepository<LeadContact> leadContactRepo,
           [FromServices] IDBRepository<Invoice> invoiceRepo)
        {
            var phoneNumbers = new List<CustomerPhoneNumber>();
            if (record_id > 0)
            {
                switch (moduleId)
                {
                    case (int)ModuleIdConstants.CUSTOMER:
                        {
                            var obj = await _customerRepository.GetById(record_id);
                            if (obj != null)
                            {
                                if (!string.IsNullOrEmpty(obj.Phone))
                                {
                                    phoneNumbers.Add(new CustomerPhoneNumber()
                                    {
                                        Name = obj.Name,
                                        PhoneNumber = obj.Phone,
                                        DialCode = string.IsNullOrEmpty(obj.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : obj.Phone_Dialcode,
                                        IsCustomer = true
                                    });
                                }

                                var contacts = await contactRepo.GetMultiple(x => x.Customer_Id == obj.Id);
                                if (contacts != null && contacts.Any())
                                {
                                    foreach (var contact in contacts)
                                    {
                                        if (!string.IsNullOrEmpty(contact.MobilePhone))
                                        {
                                            phoneNumbers.Add(new CustomerPhoneNumber()
                                            {
                                                Name = contact.FirstName + " " + contact.LastName,
                                                PhoneNumber = contact.MobilePhone,
                                                DialCode = string.IsNullOrEmpty(contact.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : contact.Phone_Dialcode,
                                                IsCustomer = false
                                            });
                                        }
                                    }
                                }
                            }
                        }
                        break;
                    case (int)ModuleIdConstants.CONTACT:
                        {
                            var obj = await _contactRepository.GetById(record_id);
                            if (obj != null)
                            {
                                if (!string.IsNullOrEmpty(obj.MobilePhone))
                                {
                                    phoneNumbers.Add(new CustomerPhoneNumber()
                                    {
                                        Name = string.Join(" ", new List<string>() { obj.FirstName, obj.LastName }),
                                        PhoneNumber = obj.MobilePhone,
                                        DialCode = string.IsNullOrEmpty(obj.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : obj.Phone_Dialcode,
                                        IsLead = true
                                    });
                                }
                            }
                        }
                        break;
                    case (int)ModuleIdConstants.LEAD:
                        {
                            var obj = await _leadRepo.GetById(record_id);
                            if (obj != null)
                            {
                                if (!string.IsNullOrEmpty(obj.Phone))
                                {
                                    phoneNumbers.Add(new CustomerPhoneNumber()
                                    {
                                        Name = obj.Name,
                                        PhoneNumber = obj.Phone,
                                        DialCode = string.IsNullOrEmpty(obj.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : obj.Phone_Dialcode,
                                        IsLead = true
                                    });
                                }

                                var contacts = await leadContactRepo.GetMultiple(x => x.LeadId == obj.Id);
                                if (contacts != null && contacts.Any())
                                {
                                    foreach (var contact in contacts)
                                    {
                                        if (!string.IsNullOrEmpty(contact.MobilePhone))
                                        {
                                            phoneNumbers.Add(new CustomerPhoneNumber()
                                            {
                                                Name = contact.FirstName + " " + contact.LastName,
                                                PhoneNumber = contact.MobilePhone,
                                                DialCode = string.IsNullOrEmpty(contact.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : contact.Phone_Dialcode,
                                                IsLead = false
                                            });
                                        }
                                    }
                                }
                            }
                        }
                        break;
                    case (int)ModuleIdConstants.ORDER:
                        {
                            var orderObj = await _orderRepository.GetById(record_id);
                            if (orderObj != null)
                            {
                                if (!string.IsNullOrEmpty(orderObj.CustomerPhone))
                                {
                                    phoneNumbers.Add(new CustomerPhoneNumber()
                                    {
                                        Name = orderObj.Name ?? string.Empty,
                                        PhoneNumber = orderObj.CustomerPhone,
                                        DialCode = string.IsNullOrEmpty(orderObj.CustomerPhone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : orderObj.CustomerPhone_Dialcode,
                                        IsCustomer = true
                                    });
                                }

                                if (orderObj.CustomerId > 0)
                                {
                                    if (!phoneNumbers.Any())
                                    {
                                        var obj = await _customerRepository.GetById(orderObj.CustomerId);
                                        if (obj != null)
                                        {
                                            if (!string.IsNullOrEmpty(obj.Phone))
                                            {
                                                phoneNumbers.Add(new CustomerPhoneNumber()
                                                {
                                                    Name = obj.Name ?? string.Empty,
                                                    PhoneNumber = obj.Phone,
                                                    DialCode = string.IsNullOrEmpty(obj.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : obj.Phone_Dialcode,
                                                    IsCustomer = true
                                                });
                                            }

                                        }
                                    }

                                    var contacts = await contactRepo.GetMultiple(x => x.Customer_Id == orderObj.CustomerId);
                                    if (contacts != null && contacts.Any())
                                    {
                                        foreach (var contact in contacts)
                                        {
                                            if (!string.IsNullOrEmpty(contact.MobilePhone))
                                            {
                                                phoneNumbers.Add(new CustomerPhoneNumber()
                                                {
                                                    Name = contact.FirstName + " " + contact.LastName,
                                                    PhoneNumber = contact.MobilePhone,
                                                    DialCode = string.IsNullOrEmpty(contact.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : contact.Phone_Dialcode,
                                                    IsCustomer = false
                                                });
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        break;
                    case (int)ModuleIdConstants.OFFER:
                        {
                            var offerObj = await _offerRepository.GetById(record_id);
                            if (offerObj != null && offerObj.Customer_Id > 0)
                            {
                                var obj = await _customerRepository.GetById(offerObj.Customer_Id ?? 0);
                                if (obj != null)
                                {
                                    if (!string.IsNullOrEmpty(obj.Phone))
                                    {
                                        phoneNumbers.Add(new CustomerPhoneNumber()
                                        {
                                            Name = obj.Name ?? string.Empty,
                                            PhoneNumber = obj.Phone,
                                            DialCode = string.IsNullOrEmpty(obj.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : obj.Phone_Dialcode,
                                            IsCustomer = true
                                        });
                                    }

                                    var contacts = await contactRepo.GetMultiple(x => x.Customer_Id == offerObj.Customer_Id);
                                    if (contacts != null && contacts.Any())
                                    {
                                        foreach (var contact in contacts)
                                        {
                                            if (!string.IsNullOrEmpty(contact.MobilePhone))
                                            {
                                                phoneNumbers.Add(new CustomerPhoneNumber()
                                                {
                                                    Name = contact.FirstName + " " + contact.LastName,
                                                    PhoneNumber = contact.MobilePhone,
                                                    DialCode = string.IsNullOrEmpty(contact.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : contact.Phone_Dialcode,
                                                    IsCustomer = false
                                                });
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        break;
                    case (int)ModuleIdConstants.EQUIPMENT:
                        {
                            var equipmentObj = await _equipmentRepository.GetById(record_id);
                            if (equipmentObj != null && equipmentObj.Customer_Id > 0)
                            {
                                var obj = await _customerRepository.GetById(equipmentObj.Customer_Id ?? 0);
                                if (obj != null)
                                {
                                    if (!string.IsNullOrEmpty(obj.Phone))
                                    {
                                        phoneNumbers.Add(new CustomerPhoneNumber()
                                        {
                                            Name = obj.Name ?? string.Empty,
                                            PhoneNumber = obj.Phone,
                                            DialCode = string.IsNullOrEmpty(obj.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : obj.Phone_Dialcode,
                                            IsCustomer = true
                                        });
                                    }

                                    var contacts = await _contactRepository.GetMultiple(x => x.Customer_Id == equipmentObj.Customer_Id);
                                    if (contacts != null && contacts.Any())
                                    {
                                        foreach (var contact in contacts)
                                        {
                                            if (!string.IsNullOrEmpty(contact.MobilePhone))
                                            {
                                                phoneNumbers.Add(new CustomerPhoneNumber()
                                                {
                                                    Name = contact.FirstName + " " + contact.LastName,
                                                    PhoneNumber = contact.MobilePhone,
                                                    DialCode = string.IsNullOrEmpty(contact.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : contact.Phone_Dialcode,
                                                    IsCustomer = false
                                                });
                                            }
                                        }
                                    }
                                }

                            }
                            else
                            {
                                return NotFound();
                            }
                        }
                        break;
                    case (int)ModuleIdConstants.INVOICE:
                        {
                            var invoiceObj = await invoiceRepo.GetById(record_id);
                            if (invoiceObj != null && invoiceObj.Customer_Id > 0)
                            {
                                var obj = await _customerRepository.GetById(invoiceObj.Customer_Id ?? 0);
                                if (obj != null)
                                {
                                    if (!string.IsNullOrEmpty(obj.Phone))
                                    {
                                        phoneNumbers.Add(new CustomerPhoneNumber()
                                        {
                                            Name = obj.Name ?? string.Empty,
                                            PhoneNumber = obj.Phone,
                                            DialCode = string.IsNullOrEmpty(obj.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : obj.Phone_Dialcode,
                                            IsCustomer = true
                                        });
                                    }

                                    var contacts = await contactRepo.GetMultiple(x => x.Customer_Id == invoiceObj.Customer_Id);
                                    if (contacts != null && contacts.Any())
                                    {
                                        foreach (var contact in contacts)
                                        {
                                            if (!string.IsNullOrEmpty(contact.MobilePhone))
                                            {
                                                phoneNumbers.Add(new CustomerPhoneNumber()
                                                {
                                                    Name = contact.FirstName + " " + contact.LastName,
                                                    PhoneNumber = contact.MobilePhone,
                                                    DialCode = string.IsNullOrEmpty(contact.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : contact.Phone_Dialcode,
                                                    IsCustomer = false
                                                });
                                            }
                                        }
                                    }
                                }

                            }
                            else
                            {
                                return NotFound();
                            }
                        }
                        break;
                    case (int)ModuleIdConstants.EMPLOYEE:
                        {
                            var obj = await _userRepository.GetById(record_id);
                            if (obj != null)
                            {
                                if (!string.IsNullOrEmpty(obj.Mobile))
                                {
                                    phoneNumbers.Add(new CustomerPhoneNumber()
                                    {
                                        Name = obj.Name,
                                        PhoneNumber = obj.Mobile,
                                        DialCode = string.IsNullOrEmpty(obj.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : obj.Phone_Dialcode,
                                        IsCustomer = true
                                    });
                                }

                                if (!string.IsNullOrEmpty(obj.WorkPhone))
                                {
                                    phoneNumbers.Add(new CustomerPhoneNumber()
                                    {
                                        Name = obj.Name,
                                        PhoneNumber = obj.WorkPhone,
                                        DialCode = string.IsNullOrEmpty(obj.WorkPhone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : obj.WorkPhone_Dialcode,
                                        IsCustomer = true
                                    });
                                }
                            }
                        }
                        break;
                    case (int)ModuleIdConstants.PRODUCTION_ORDER:
                        {
                            var obj = await _productionOrderRepository.GetById(record_id);
                            if (obj != null && obj.SaleOrderId != null && obj.SaleOrderId > 0)
                            {
                                var saleOrderObj = await _orderRepository.GetById(obj.SaleOrderId ?? 0);
                                if (saleOrderObj != null && saleOrderObj.CustomerId > 0)
                                {
                                    //if (!string.IsNullOrEmpty(saleOrderObj.CustomerPhone))
                                    //{
                                    //    phoneNumbers.Add(new CustomerPhoneNumber()
                                    //    {
                                    //        Name = saleOrderObj.Name ?? string.Empty,
                                    //        PhoneNumber = saleOrderObj.CustomerPhone,
                                    //        DialCode = string.IsNullOrEmpty(saleOrderObj.CustomerPhone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : saleOrderObj.CustomerPhone_Dialcode,
                                    //        IsCustomer = true
                                    //    });
                                    //}

                                    var customerObj = await _customerRepository.GetById(saleOrderObj.CustomerId);
                                    if (customerObj != null)
                                    {
                                        if (!string.IsNullOrEmpty(customerObj.Phone))
                                        {
                                            phoneNumbers.Add(new CustomerPhoneNumber()
                                            {
                                                Name = customerObj.Name ?? string.Empty,
                                                PhoneNumber = customerObj.Phone,
                                                DialCode = string.IsNullOrEmpty(customerObj.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : customerObj.Phone_Dialcode,
                                                IsCustomer = true
                                            });
                                        }

                                    }

                                    var contacts = await contactRepo.GetMultiple(x => x.Customer_Id == saleOrderObj.CustomerId);
                                    if (contacts != null && contacts.Any())
                                    {
                                        foreach (var contact in contacts)
                                        {
                                            if (!string.IsNullOrEmpty(contact.MobilePhone))
                                            {
                                                phoneNumbers.Add(new CustomerPhoneNumber()
                                                {
                                                    Name = contact.FirstName + " " + contact.LastName,
                                                    PhoneNumber = contact.MobilePhone,
                                                    DialCode = string.IsNullOrEmpty(contact.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : contact.Phone_Dialcode,
                                                    IsCustomer = false
                                                });
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        break;
                }
            }

            return phoneNumbers;
        }

        [HttpPost]
        [Route("get_sms_recepients")]
        public async Task<ActionResult<List<ModuleReceordAndRecepients>>> GetMailRecepients(
            [FromBody] SmsRecepientModel share
            )
        {
            var recepients = new List<ModuleReceordAndRecepients>();

            if (share.RecordIds != null && share.RecordIds.Any())
            {
                share.RecordIds = share.RecordIds.Distinct().ToList();

                recepients = await readRecepients(share.ModuleId, share.RecordIds, share.SelectMobile, share.SelectWorkphone);
            }
            return recepients;
        }

        [HttpPost]
        [Route("read_history")]
        public async Task<List<SmsViewModel>> ReadHistory(SmsRequestModel obj)
        {
            // Return all messages
            var result = new List<SmsViewModel>();
            if (obj != null)
            {
                IEnumerable<SmsSentTrack> smsSentTracks = null;
                if (obj.ModuleId != null && obj.RecordId != null && obj.ModuleId > 0 && obj.RecordId > 0)
                {
                    // read history by module and record
                    smsSentTracks = await _smsSentTrackRepository.GetMultiple(x => x.ModuleId == obj.ModuleId && x.RecordId ==  obj.RecordId);
                }
                else if (!string.IsNullOrEmpty(obj.Phone))
                {
                    // read history by phone number
                    smsSentTracks = await _smsSentTrackRepository.GetMultiple(x => !string.IsNullOrEmpty(x.To) && x.To == obj.Phone);
                } 
                else
                {
                    smsSentTracks = await _smsSentTrackRepository.GetAll();
                }

                if (smsSentTracks != null && smsSentTracks.Any())
                {
                    smsSentTracks = smsSentTracks.OrderByDescending(x => x.DateSent);
                    foreach (var smsTrack in smsSentTracks)
                    {
                        if (!string.IsNullOrEmpty(smsTrack.SmsModel))
                        {
                            var model = JsonConvert.DeserializeObject<SmsViewModel>(smsTrack.SmsModel);
                            result.Add(model);
                        }
                    }
                }

            }
            return result;
        }

        private async Task<List<ModuleReceordAndRecepients>> readRecepients(int moduleId, List<int> recordIds, bool? selectMobile = true, bool? selectWorkphone = false)
        {
            var recepients = new List<ModuleReceordAndRecepients>();

            selectMobile = selectMobile ?? true;
            selectWorkphone = selectWorkphone ?? false;

            if (moduleId == (int)ModuleIdConstants.CUSTOMER)
            {
                var records = await _customerRepository.GetMultiple(x => recordIds.Contains(x.Id));
                foreach (var record in records)
                {
                    var recpient = new ModuleReceordAndRecepients()
                    {
                        RecordId = record.Id,
                        PhoneNumbers = new List<GlobalPhoneNumberModel>()
                    };
                    if (!string.IsNullOrEmpty(record.Phone))
                    {
                        recpient.PhoneNumbers.Add(new GlobalPhoneNumberModel()
                        {
                            DialCode = string.IsNullOrEmpty(record.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : record.Phone_Dialcode,
                            PhoneNumber = record.Phone,
                        });
                    }

                    recepients.Add(recpient);
                }
            }
            else if (moduleId == (int)ModuleIdConstants.CONTACT)
            {
                var records = await _contactRepository.GetMultiple(x => recordIds.Contains(x.Id));
                foreach (var record in records)
                {
                    var recpient = new ModuleReceordAndRecepients()
                    {
                        RecordId = record.Id,
                        PhoneNumbers = new List<GlobalPhoneNumberModel>()
                    };
                    if (!string.IsNullOrEmpty(record.MobilePhone))
                    {
                        recpient.PhoneNumbers.Add(new GlobalPhoneNumberModel()
                        {
                            DialCode = string.IsNullOrEmpty(record.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : record.Phone_Dialcode,
                            PhoneNumber = record.MobilePhone,
                        });
                    }

                    recepients.Add(recpient);
                }
            }
            else if (moduleId == (int)ModuleIdConstants.ORDER)
            {
                var records = await _orderRepository.GetMultiple(x => recordIds.Contains(x.Id));
                if (records != null && records.Any())
                {
                    var customerIds = records.Select(x => x.CustomerId);
                    var allCustomers = await _customerRepository.GetMultiple(x => customerIds.Contains(x.Id));
                    foreach (var record in records)
                    {
                        var recpient = new ModuleReceordAndRecepients()
                        {
                            RecordId = record.Id,
                            PhoneNumbers = new List<GlobalPhoneNumberModel>()
                        };
                        if (!string.IsNullOrEmpty(record.CustomerPhone))
                        {
                            recpient.PhoneNumbers.Add(new GlobalPhoneNumberModel()
                            {
                                DialCode = string.IsNullOrEmpty(record.CustomerPhone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : record.CustomerPhone_Dialcode,
                                PhoneNumber = record.CustomerPhone,
                            });
                        }

                        //var customerObj = allCustomers.FirstOrDefault(x => x.Id == record.CustomerId);
                        //if (customerObj != null && !string.IsNullOrEmpty(customerObj.Email))
                        //{
                        //    recpient.Emails.Add(customerObj.Email);
                        //}
                        recepients.Add(recpient);
                    }
                }
            }
            else if (moduleId == (int)ModuleIdConstants.EQUIPMENT)
            {
                var records = await _equipmentRepository.GetMultiple(x => recordIds.Contains(x.Id));
                if (records != null && records.Any())
                {
                    var customerIds = records.Select(x => x.Customer_Id);
                    var allCustomers = await _customerRepository.GetMultiple(x => customerIds.Contains(x.Id));
                    foreach (var record in records)
                    {
                        var recpient = new ModuleReceordAndRecepients()
                        {
                            RecordId = record.Id,
                            PhoneNumbers = new List<GlobalPhoneNumberModel>()
                        };

                        var customerObj = allCustomers.FirstOrDefault(x => x.Id == record.Customer_Id);
                        if (customerObj != null && !string.IsNullOrEmpty(customerObj.Phone))
                        {
                            recpient.PhoneNumbers.Add(new GlobalPhoneNumberModel()
                            {
                                DialCode = string.IsNullOrEmpty(customerObj.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : customerObj.Phone_Dialcode,
                                PhoneNumber = customerObj.Phone,
                            });
                        }
                        recepients.Add(recpient);
                    }
                }
            }
            else if (moduleId == (int)ModuleIdConstants.LEAD)
            {
                var records = await _leadRepo.GetMultiple(x => recordIds.Contains(x.Id));
                foreach (var record in records)
                {
                    var recpient = new ModuleReceordAndRecepients()
                    {
                        RecordId = record.Id,
                        PhoneNumbers = new List<GlobalPhoneNumberModel>()
                    };
                    if (!string.IsNullOrEmpty(record.Email))
                    {
                        recpient.PhoneNumbers.Add(new GlobalPhoneNumberModel()
                        {
                            DialCode = string.IsNullOrEmpty(record.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : record.Phone_Dialcode,
                            PhoneNumber = record.Phone,
                        });
                    }

                    recepients.Add(recpient);
                }
            }
            else if (moduleId == (int)ModuleIdConstants.INVOICE)
            {
                var records = await _invoiceRepository.GetMultiple(x => recordIds.Contains(x.Id));
                if (records != null && records.Any())
                {
                    var customerIds = records.Select(x => x.Customer_Id);
                    var allCustomers = await _customerRepository.GetMultiple(x => customerIds.Contains(x.Id));
                    foreach (var record in records)
                    {
                        var recpient = new ModuleReceordAndRecepients()
                        {
                            RecordId = record.Id,
                            PhoneNumbers = new List<GlobalPhoneNumberModel>()
                        };
                        var customerObj = allCustomers.FirstOrDefault(x => x.Id == record.Customer_Id);
                        if (customerObj != null && !string.IsNullOrEmpty(customerObj.Phone))
                        {
                            recpient.PhoneNumbers.Add(new GlobalPhoneNumberModel()
                            {
                                DialCode = string.IsNullOrEmpty(customerObj.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : customerObj.Phone_Dialcode,
                                PhoneNumber = customerObj.Phone,
                            });
                        }

                        recepients.Add(recpient);
                    }
                }
            }
            else if (moduleId == (int)ModuleIdConstants.OFFER)
            {
                var records = await _offerRepository.GetMultiple(x => recordIds.Contains(x.Id));
                if (records != null && records.Any())
                {
                    var customerIds = records.Select(x => x.Customer_Id);
                    var allCustomers = await _customerRepository.GetMultiple(x => customerIds.Contains(x.Id));
                    foreach (var record in records)
                    {
                        var recpient = new ModuleReceordAndRecepients()
                        {
                            RecordId = record.Id,
                            PhoneNumbers = new List<GlobalPhoneNumberModel>()
                        };
                        /*if (!string.IsNullOrEmpty(record.CustomerPhone))
                        {
                            recpient.PhoneNumbers.Add(new GlobalPhoneNumberModel()
                            {
                                DialCode = string.IsNullOrEmpty(record.CustomerPhone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : record.CustomerPhone_Dialcode,
                                PhoneNumber = record.CustomerPhone,
                            });
                        }*/

                        var customerObj = allCustomers.FirstOrDefault(x => x.Id == record.Customer_Id);
                        if (customerObj != null && !string.IsNullOrEmpty(customerObj.Email))
                        {
                            recpient.PhoneNumbers.Add(new GlobalPhoneNumberModel()
                            {
                                DialCode = string.IsNullOrEmpty(customerObj.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : customerObj.Phone_Dialcode,
                                PhoneNumber = customerObj.Phone
                            });
                        }
                        recepients.Add(recpient);
                    }
                }
            }
            if (moduleId == (int)ModuleIdConstants.EMPLOYEE)
            {
                var records = await _userRepository.GetMultiple(x => recordIds.Contains(x.Id));
                foreach (var record in records)
                {
                    var recpient = new ModuleReceordAndRecepients()
                    {
                        RecordId = record.Id,
                        PhoneNumbers = new List<GlobalPhoneNumberModel>()
                    };
                    if (selectMobile == true && !string.IsNullOrEmpty(record.Mobile))
                    {
                        recpient.PhoneNumbers.Add(new GlobalPhoneNumberModel()
                        {
                            DialCode = string.IsNullOrEmpty(record.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : record.Phone_Dialcode,
                            PhoneNumber = record.Mobile,
                        });
                    }
                    if (selectWorkphone == true && !string.IsNullOrEmpty(record.WorkPhone))
                    {
                        recpient.PhoneNumbers.Add(new GlobalPhoneNumberModel()
                        {
                            DialCode = string.IsNullOrEmpty(record.WorkPhone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : record.WorkPhone_Dialcode,
                            PhoneNumber = record.WorkPhone,
                        });
                    }
                    recepients.Add(recpient);
                }
            }
            return recepients;
        }


        [HttpPost]
        [Route("bulk_sms_send")]
        public async Task<ActionResult<Dictionary<int, int>>> BulkShare(
                                                    [FromServices] ISmsServices smsServices,
                                                    [FromServices] IDefaultMailContentServices defaultMailContentServices,
                                                    [FromServices] IOfferServices _offerServices,
                                                    [FromServices] IDBRepository<Customer> customerRepo,
                                                    [FromServices] IDBRepository<Contact> contactRepo,
                                                    [FromServices] IDBRepository<Order> orderRepo,
                                                    [FromServices] IDBRepository<Equipment> equipmentRepo,
                                                    [FromServices] IDBRepository<Lead> leadRepo,
                                                    [FromServices] IDBRepository<Invoice> invoiceRepo,
                                                    [FromServices] IDBRepository<Offer> _offerRepository,
                                                    EquipmentCustomerSendSmsModel model)
        {
            try
            {
                var smsList = new List<SmsSendModel>();
                if (model.ModuleId == (int)ModuleIdConstants.CUSTOMER)
                {
                    var objs = await customerRepo.GetMultipleWithProjection<DTO_CustomerSimplifiedModelWithPhone>(x => model.ids.Contains(x.Id));
                    if (objs != null && objs.Any())
                    {
                        foreach (var obj in objs)
                        {
                            if (!string.IsNullOrEmpty(obj.Phone))
                            {
                                var dialCode = string.IsNullOrEmpty(obj.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : obj.Phone_Dialcode;
                                var smsModel = new SmsSendModel();
                                smsModel.PhoneNumbers = new List<string>() { $"{dialCode}{obj.Phone}" };
                                smsModel.SmsContent = await defaultMailContentServices.ReplacePlaceHoldersValues(model.Body, (int)ModuleIdConstants.CUSTOMER, obj.Id);
                                smsModel.ModuleId = (int)ModuleIdConstants.CUSTOMER;
                                smsModel.RecordId = obj.Id;
                                smsModel.ScheduleType = model.ScheduleType;
                                smsModel.SendAfterHours = model.SendAfterHours;
                                smsModel.SendAtSpecificTime = model.SendAtSpecificTime;
                                smsModel.SendFromOwnNumber = model.SendFromOwnNumber;
                                smsList.Add(smsModel);
                            }
                        }
                    }
                }
                else if (model.ModuleId == (int)ModuleIdConstants.CONTACT)
                {
                    var objs = await contactRepo.GetMultiple(x => model.ids.Contains(x.Id));
                    if (objs != null && objs.Any())
                    {
                        foreach (var obj in objs)
                        {
                            if (!string.IsNullOrEmpty(obj.MobilePhone))
                            {
                                var dialCode = string.IsNullOrEmpty(obj.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : obj.Phone_Dialcode;
                                var smsModel = new SmsSendModel();
                                smsModel.PhoneNumbers = new List<string>() { $"{dialCode}{obj.MobilePhone}" };
                                smsModel.SmsContent = await defaultMailContentServices.ReplacePlaceHoldersValues(model.Body, (int)ModuleIdConstants.CONTACT, obj.Id);
                                smsModel.ModuleId = (int)ModuleIdConstants.CONTACT;
                                smsModel.RecordId = obj.Id;
                                smsModel.ScheduleType = model.ScheduleType;
                                smsModel.SendAfterHours = model.SendAfterHours;
                                smsModel.SendAtSpecificTime = model.SendAtSpecificTime;
                                smsModel.SendFromOwnNumber = model.SendFromOwnNumber;
                                smsList.Add(smsModel);
                            }
                        }
                    }
                }
                else if (model.ModuleId == (int)ModuleIdConstants.OFFER)
                {
                    var objs = await _offerRepository.GetMultiple(x => model.ids.Contains(x.Id));
                    if (objs != null && objs.Any())
                    {
                        var customerIds = objs.Select(x => x.Customer_Id);
                        var allCustomers = await _customerRepository.GetMultiple(x => customerIds.Contains(x.Id));
                        foreach (var obj in objs)
                        {
                            var customerObj = allCustomers.FirstOrDefault(x => x.Id == obj.Customer_Id);
                            if (customerObj != null && !string.IsNullOrEmpty(customerObj.Phone))
                            {
                                var dialCode = string.IsNullOrEmpty(customerObj.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : customerObj.Phone_Dialcode;
                                var smsModel = new SmsSendModel();
                                smsModel.PhoneNumbers = new List<string>() { $"{dialCode}{customerObj.Phone}" };
                                smsModel.ModuleId = (int)ModuleIdConstants.CUSTOMER;
                                smsModel.RecordId = customerObj.Id;
                                smsModel.ScheduleType = model.ScheduleType;
                                smsModel.SendAfterHours = model.SendAfterHours;
                                smsModel.SendAtSpecificTime = model.SendAtSpecificTime;
                                smsModel.SendFromOwnNumber = model.SendFromOwnNumber;
                                smsModel.SmsContent = await defaultMailContentServices.ReplacePlaceHoldersValues(model.Body, (int)ModuleIdConstants.ORDER, obj.Id);
                                smsModel.ModuleRecordId = obj.Id;
                                smsList.Add(smsModel);
                            }
                        }
                    }
                }
                else if (model.ModuleId == (int)ModuleIdConstants.ORDER)
                {
                    var objs = await _orderRepository.GetMultiple(x => model.ids.Contains(x.Id));
                    if (objs != null && objs.Any())
                    {
                        var customerIds = objs.Select(x => x.CustomerId);
                        var allCustomers = await _customerRepository.GetMultiple(x => customerIds.Contains(x.Id));
                        foreach (var obj in objs)
                        {
                            var customerObj = allCustomers.FirstOrDefault(x => x.Id == obj.CustomerId);
                            if (customerObj != null && !string.IsNullOrEmpty(customerObj.Phone))
                            {
                                var dialCode = string.IsNullOrEmpty(customerObj.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : customerObj.Phone_Dialcode;
                                var smsModel = new SmsSendModel();
                                smsModel.PhoneNumbers = new List<string>() { $"{dialCode}{customerObj.Phone}" };
                                smsModel.ModuleId = (int)ModuleIdConstants.CUSTOMER;
                                smsModel.RecordId = customerObj.Id;
                                smsModel.ScheduleType = model.ScheduleType;
                                smsModel.SendAfterHours = model.SendAfterHours;
                                smsModel.SendAtSpecificTime = model.SendAtSpecificTime;
                                smsModel.SendFromOwnNumber = model.SendFromOwnNumber;
                                smsModel.SmsContent = await defaultMailContentServices.ReplacePlaceHoldersValues(model.Body, (int)ModuleIdConstants.ORDER, obj.Id);
                                smsList.Add(smsModel);
                            }
                        }
                    }
                }
                else if (model.ModuleId == (int)ModuleIdConstants.EQUIPMENT)
                {
                    var objs = await equipmentRepo.GetMultiple(x => model.ids.Contains(x.Id));
                    if (objs != null && objs.Any())
                    {
                        var customerIds = objs.Select(x => x.Customer_Id).ToList();
                        var allCustomers = await _customerRepository.GetMultipleWithProjection<DTO_CustomerSimplifiedModelWithPhone>(x => customerIds.Contains(x.Id));
                        foreach (var obj in objs)
                        {
                            if (obj.Customer_Id != null)
                            {
                                var customerObj = allCustomers.FirstOrDefault(x => x.Id == obj.Customer_Id);
                                if (customerObj != null && !string.IsNullOrEmpty(customerObj.Phone))
                                {
                                    var dialCode = string.IsNullOrEmpty(customerObj.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : customerObj.Phone_Dialcode;
                                    var smsModel = new SmsSendModel();
                                    smsModel.PhoneNumbers = new List<string>() { $"{dialCode}{customerObj.Phone}" };
                                    smsModel.ModuleId = (int)ModuleIdConstants.EQUIPMENT;
                                    smsModel.RecordId = obj.Id;
                                    smsModel.ScheduleType = model.ScheduleType;
                                    smsModel.SendAfterHours = model.SendAfterHours;
                                    smsModel.SendAtSpecificTime = model.SendAtSpecificTime;
                                    smsModel.SendFromOwnNumber = model.SendFromOwnNumber;
                                    smsModel.SmsContent = await defaultMailContentServices.ReplacePlaceHoldersValues(model.Body, (int)ModuleIdConstants.EQUIPMENT, obj.Id);
                                    smsList.Add(smsModel);
                                }
                            }
                        }
                    }

                }
                else if (model.ModuleId == (int)ModuleIdConstants.LEAD)
                {
                    if (model.ids != null && model.ids.Any()) // This is the old code block
                    {
                        var objs = await _leadRepo.GetMultipleWithProjection<DTO_LeadSimplifiedModelWithPhone>(x => model.ids.Contains(x.Id));
                        if (objs != null && objs.Any())
                        {
                            foreach (var obj in objs)
                            {
                                if (!string.IsNullOrEmpty(obj.Phone))
                                {
                                    var dialCode = string.IsNullOrEmpty(obj.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : obj.Phone_Dialcode;
                                    var smsModel = new SmsSendModel();
                                    smsModel.PhoneNumbers = new List<string>() { $"{dialCode}{obj.Phone}" };
                                    smsModel.ModuleId = (int)ModuleIdConstants.LEAD;
                                    smsModel.RecordId = obj.Id;
                                    smsModel.ScheduleType = model.ScheduleType;
                                    smsModel.SendAfterHours = model.SendAfterHours;
                                    smsModel.SendAtSpecificTime = model.SendAtSpecificTime;
                                    smsModel.SendFromOwnNumber = model.SendFromOwnNumber;
                                    smsModel.SmsContent = model.Body; // await defaultMailContentServices.GetSmsBodyContent(new MailContentGetModel() { Action = "sms_to_lead", Module = (int)ModuleIdConstants.LEAD, RecordId = obj.Id });
                                    smsList.Add(smsModel);
                                }
                            }
                        }
                    }
                }
                else if (model.ModuleId == (int)ModuleIdConstants.INVOICE)
                {
                    var objs = await invoiceRepo.GetMultiple(x => model.ids.Contains(x.Id));
                    if (objs != null && objs.Count() > 0)
                    {
                        var customerIds = objs.Select(x => x.Customer_Id);
                        var allCustomers = await _customerRepository.GetMultiple(x => customerIds.Contains(x.Id));
                        foreach (var obj in objs)
                        {
                            var customerObj = allCustomers.FirstOrDefault(x => x.Id == obj.Customer_Id);
                            if (customerObj != null && !string.IsNullOrEmpty(customerObj.Phone))
                            {
                                var dialCode = string.IsNullOrEmpty(customerObj.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : customerObj.Phone_Dialcode;
                                var smsModel = new SmsSendModel();
                                smsModel.PhoneNumbers = new List<string>() { $"{dialCode}{customerObj.Phone}" };
                                smsModel.ModuleId = (int)ModuleIdConstants.CUSTOMER;
                                smsModel.RecordId = customerObj.Id;
                                smsModel.ScheduleType = model.ScheduleType;
                                smsModel.SendAfterHours = model.SendAfterHours;
                                smsModel.SendAtSpecificTime = model.SendAtSpecificTime;
                                smsModel.SendFromOwnNumber = model.SendFromOwnNumber;
                                smsModel.SmsContent = await defaultMailContentServices.ReplacePlaceHoldersValues(model.Body, (int)ModuleIdConstants.INVOICE, obj.Id);
                                smsList.Add(smsModel);
                            }
                        }
                    }
                }
                else if (model.ModuleId == (int)ModuleIdConstants.EMPLOYEE)
                {
                    var objs = await _userRepository.GetMultiple(x => model.ids.Contains(x.Id));
                    if (objs != null && objs.Any())
                    {
                        foreach (var obj in objs)
                        {
                            if (!string.IsNullOrEmpty(obj.Mobile) && model.SelectMobile == true)
                            {
                                var dialCode = string.IsNullOrEmpty(obj.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : obj.Phone_Dialcode;
                                var smsModel = new SmsSendModel();
                                smsModel.PhoneNumbers = new List<string>() { $"{dialCode}{obj.Mobile}" };
                                smsModel.SmsContent = await defaultMailContentServices.ReplacePlaceHoldersValues(model.Body, (int)ModuleIdConstants.EMPLOYEE, obj.Id);
                                smsModel.ModuleId = (int)ModuleIdConstants.EMPLOYEE;
                                smsModel.RecordId = obj.Id;
                                smsModel.ScheduleType = model.ScheduleType;
                                smsModel.SendAfterHours = model.SendAfterHours;
                                smsModel.SendAtSpecificTime = model.SendAtSpecificTime;
                                smsModel.SendFromOwnNumber = model.SendFromOwnNumber;
                                smsList.Add(smsModel);
                            }

                            if (!string.IsNullOrEmpty(obj.WorkPhone) && model.SelectWorkphone == true)
                            {
                                var dialCode = string.IsNullOrEmpty(obj.WorkPhone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : obj.WorkPhone_Dialcode;
                                var smsModel = new SmsSendModel();
                                smsModel.PhoneNumbers = new List<string>() { $"{dialCode}{obj.WorkPhone}" };
                                smsModel.SmsContent = await defaultMailContentServices.ReplacePlaceHoldersValues(model.Body, (int)ModuleIdConstants.EMPLOYEE, obj.Id);
                                smsModel.ModuleId = (int)ModuleIdConstants.EMPLOYEE;
                                smsModel.RecordId = obj.Id;
                                smsModel.ScheduleType = model.ScheduleType;
                                smsModel.SendAfterHours = model.SendAfterHours;
                                smsModel.SendAtSpecificTime = model.SendAtSpecificTime;
                                smsModel.SendFromOwnNumber = model.SendFromOwnNumber;
                                smsList.Add(smsModel);
                            }
                        }
                    }
                }
                else if (model.ModuleId == (int)ModuleIdConstants.PRODUCTION_ORDER)
                {
                    var objs = await _productionOrderRepository.GetMultiple(x => model.ids.Contains(x.Id));
                    if (objs != null && objs.Any())
                    {
                        var allSaleOrderIds = objs.Where(x => x.SaleOrderId != null && x.SaleOrderId > 0).Select(x => x.SaleOrderId ?? 0);
                        if (allSaleOrderIds != null && allSaleOrderIds.Any())
                        {
                            var saleOrders = await _orderRepository.GetMultiple(x => allSaleOrderIds.Contains(x.Id));
                            if (saleOrders != null && saleOrders.Any())
                            {
                                var customerIds = saleOrders.Select(x => x.CustomerId);
                                var allCustomers = await _customerRepository.GetMultiple(x => customerIds.Contains(x.Id));
                                foreach (var obj in objs)
                                {
                                    var orderObj = saleOrders.FirstOrDefault(x => x.Id == (obj.SaleOrderId ?? 0));
                                    if (orderObj != null)
                                    {
                                        var customerObj = allCustomers.FirstOrDefault(x => x.Id == orderObj.CustomerId);
                                        if (customerObj != null && !string.IsNullOrEmpty(customerObj.Phone))
                                        {
                                            var dialCode = string.IsNullOrEmpty(customerObj.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : customerObj.Phone_Dialcode;
                                            var smsModel = new SmsSendModel();
                                            smsModel.PhoneNumbers = new List<string>() { $"{dialCode}{customerObj.Phone}" };
                                            smsModel.ModuleId = (int)ModuleIdConstants.PRODUCTION_ORDER;
                                            smsModel.RecordId = customerObj.Id;
                                            smsModel.ScheduleType = model.ScheduleType;
                                            smsModel.SendAfterHours = model.SendAfterHours;
                                            smsModel.SendAtSpecificTime = model.SendAtSpecificTime;
                                            smsModel.SendFromOwnNumber = model.SendFromOwnNumber;
                                            smsModel.SmsContent = await defaultMailContentServices.ReplacePlaceHoldersValues(model.Body, (int)ModuleIdConstants.PRODUCTION_ORDER, obj.Id);
                                            smsList.Add(smsModel);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                if (smsList.Any())
                {
                    await smsServices.SendMessage(smsList);
                    if (model.ModuleId == (int)ModuleIdConstants.OFFER)
                    {
                        foreach (var sms in smsList)
                        {
                            var offerObj = await _offerRepository.GetSingle(x => x.Id == sms.ModuleRecordId);
                            if (offerObj != null)
                            {
                                string receipents = sms.PhoneNumbers != null ? JsonConvert.SerializeObject(sms.PhoneNumbers) : null;
                                await _offerServices.addHistory(offerObj, "Followup Sms Sent", receipents, null, true, model.SmsTemplateId, Constants.OFFER_HISTORY_TYPE_SMS);
                            }
                        }
                    }
                }
            }
            catch
            {
            }
            return null;
        }

        [HttpPost]
        [Route("send_sms")]
        public async Task<ActionResult> SendSms(
            [FromServices] IDefaultMailContentServices defaultMailContentServices,
            SmsSendModel model)
        {
            if (model.RecordId != null && model.RecordId > 0 && model.ModuleId != null && model.ModuleId > 0)
            {
                model.SmsContent = await defaultMailContentServices.ReplacePlaceHoldersValues(model.SmsContent, (int)model.ModuleId, (int)model.RecordId);
            }
            await _smsServices.SendMessage(new List<SmsSendModel>() { model });
            
            return Ok(true);
        }

        [HttpPost]
        [Route("paginate_filter")]
        public async Task<PaginationResponse<SmsSentTrackPaginationModel>> PaginateAndFilter(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            SmsSentTrackPaginationRequest paginationRequest)
        {
            int start = paginationRequest.page;
            int length = paginationRequest.rowsPerPage;

            if (length <= 0) length = Int32.MaxValue;

            int offset = (start * length) - length;
            if (offset < 0)
            {
                offset = 0;
            }

            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@search", paginationRequest.search);
            parameters.Add("@offset", offset);
            parameters.Add("@limit", paginationRequest.rowsPerPage);

            parameters.Add("@sortcolumn", paginationRequest.sortBy);
            parameters.Add("@order", paginationRequest.descending);

            parameters.Add("@senton_from", paginationRequest.SentOnFrom);
            parameters.Add("@senton_to", paginationRequest.SentOnTo);

            string moduleIds = string.Empty;
            if (paginationRequest.ModuleIds != null && paginationRequest.ModuleIds.Any())
            {
                moduleIds = JsonConvert.SerializeObject(paginationRequest.ModuleIds);
            }
            parameters.Add("@moduleIds", moduleIds);

            PaginationResponse<SmsSentTrackPaginationModel> paginationResult = new PaginationResponse<SmsSentTrackPaginationModel>();
            paginationResult.items = await dBProcedureRepository.PaginateSmsSentTrack(parameters);
            paginationResult.total = paginationResult.items != null && paginationResult.items.Count() > 0 ? (int)paginationResult.items.FirstOrDefault().Total : 0;
            return paginationResult;
        }
    }
}