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
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.DAL;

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
        private readonly IDBRepository<Order> _orderRepository;
        private readonly IDBRepository<Equipment> _equipmentRepository;
        private readonly IDBRepository<SmsSentTrack> _smsSentTrackRepository;
        private readonly IDBRepository<Offer> _offerRepository;
        public SmsController(ISmsServices smsServices,
            IDBRepository<Lead> leadRepo,
            IDBRepository<Customer> customerRepository,
            IDBRepository<Order> orderRepository,
            IDBRepository<Equipment> equipmentRepository,
            IDBRepository<SmsSentTrack> smsSentTrackRepository,
            IDBRepository<Offer> offerRepository)
        {
            _smsServices = smsServices;
            _leadRepo = leadRepo;
            _customerRepository = customerRepository;
            _orderRepository = orderRepository;
            _equipmentRepository = equipmentRepository;
            _smsSentTrackRepository = smsSentTrackRepository;
            _offerRepository = offerRepository;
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

            return smsSentTracks;
        }

        [HttpPost]
        [Route("get_sms_recepients")]
        public async Task<ActionResult<List<ModuleReceordAndRecepients>>> GetMailRecepients(
            [FromBody] MailSentHistoryWrapper share
            )
        {
            var recepients = new List<ModuleReceordAndRecepients>();

            if (share.RecordIds != null && share.RecordIds.Any())
            {
                share.RecordIds = share.RecordIds.Distinct().ToList();

                recepients = await readRecepients(share.ModuleId, share.RecordIds);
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
                    smsSentTracks = smsSentTracks.OrderByDescending(x => x.DateOn);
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

        private async Task<List<ModuleReceordAndRecepients>> readRecepients(int moduleId, List<int> recordIds)
        {
            var recepients = new List<ModuleReceordAndRecepients>();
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
            return recepients;
        }


        //[HttpPost]
        //[Route("get_messages")]
        //public async Task<List<SmsViewModel>> GetMessage(SmsRequestModel obj)
        //{
        //    // Return all messages
        //    var result = new List<SmsViewModel>();
        //    var smsSentTracks = await _smsSentTrackRepository.GetMultiple(x => !string.IsNullOrEmpty(x.To) && x.To == obj.Phone);
        //    if (smsSentTracks != null && smsSentTracks.Count() > 0)
        //    {
        //        smsSentTracks = smsSentTracks.OrderByDescending(x => x.DateOn);
        //        foreach (var smsTrack in smsSentTracks)
        //        {
        //            if (!string.IsNullOrEmpty(smsTrack.SmsModel))
        //            {
        //                var model = JsonConvert.DeserializeObject<SmsViewModel>(smsTrack.SmsModel);
        //                result.Add(model);
        //            }
        //        }
        //    }
        //    return result;
        //}

        [HttpPost]
        [Route("bulk_share")]
        public async Task<ActionResult<Dictionary<int, int>>> BulkShare(
                                                    [FromServices] ISmtpMailboxServices smtpMailboxServices,
                                                    MailSentHistoryWrapper share)
        {
            try
            {
                var _smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();
                var mailTemplateObj = await _dBRepository.GetSingle(x => x.Id == share.MailTemplateId);

                Dictionary<int, int> historyPairs = new Dictionary<int, int>();

                share.SendSeparateMailEachRecipient = true;
                share.To = null;//the value passed here should not be considered, the email should be taken from each record

                if (share.RecordIds != null && share.RecordIds.Any())
                {
                    share.RecordIds = share.RecordIds.Distinct().ToList();

                    var recepients = await readRecepients(share.ModuleId, share.RecordIds);

                    foreach (var recordId in share.RecordIds)
                    {
                        var shareCloneObj = CommonHelper.Clone(share);

                        shareCloneObj.RecordId = recordId;

                        var recepient = recepients.FirstOrDefault(x => x.RecordId == shareCloneObj.RecordId);
                        if (recepient != null && recepient.Emails.Any())
                        {
                            shareCloneObj.To = JsonConvert.SerializeObject(recepient.Emails);
                            var mailSentHistory = await sendMail(mailTemplateObj, shareCloneObj, _smtpConfiguration);
                        }
                    }
                }
                return historyPairs;
            }
            catch
            {
                return null;
            }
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