using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class OfferHistoriesController : ControllerBase
    {
        private readonly IDBRepository<OfferHistory> _offerHistoriesRepository;
        private readonly IDBRepository<SmsTemplate> _smsTemplateRepository;
        private readonly IDBRepository<MailTemplate> _mailTemplateRepository;
        private readonly IDBRepository<Customer> _customerRepository;
        public OfferHistoriesController(IDBRepository<OfferHistory> offerHistoriesRepository, IDBRepository<SmsTemplate> smsTemplateRepository, IDBRepository<MailTemplate> mailTemplateRepository, IDBRepository<Customer> customerRepository)
        {
            _offerHistoriesRepository = offerHistoriesRepository;
            _smsTemplateRepository = smsTemplateRepository;
            _mailTemplateRepository = mailTemplateRepository;
            _customerRepository = customerRepository;
        }


        [HttpGet("{offer_id}")]
        public async Task<IEnumerable<OfferHistoryModel>> Get(int offer_id)
        {
            var offerHistories = await _offerHistoriesRepository.GetMultiple(x => x.OfferId == offer_id);

            var offerHistoryModels = await MapToOfferHistoryModels(offerHistories);

            return offerHistoryModels.OrderByDescending(x => x.UpdatedOn);
        }

        private async Task<List<OfferHistoryModel>> MapToOfferHistoryModels(IEnumerable<OfferHistory> offerHistories)
        {
            var offerHistoryModels = new List<OfferHistoryModel>();

            var smsTemplates = await _smsTemplateRepository.GetAll();
            var mailTemplates = await _mailTemplateRepository.GetAll();

            foreach (var offerHistory in offerHistories)
            {
                var templateName = string.Empty;

                if (offerHistory.Type == Constants.OFFER_HISTORY_TYPE_SMS)
                {
                    var templateObj = smsTemplates.FirstOrDefault(x => x.Id == offerHistory.TemplateId);
                    if (templateObj != null)
                    {
                        templateName = templateObj.Title;
                    }
                }
                else if (offerHistory.Type == Constants.OFFER_HISTORY_TYPE_MAIL)
                {
                    var templateObj = mailTemplates.FirstOrDefault(x => x.Id == offerHistory.TemplateId);
                    if (templateObj != null)
                    {
                        templateName = templateObj.Title;
                    }
                }

                string updatedByCustomerName = string.Empty;
                if (offerHistory.UpdatedByCustomerId != null)
                {
                    var customerObj = await _customerRepository.GetById((int)offerHistory.UpdatedByCustomerId);
                    if (customerObj != null)
                    {
                        updatedByCustomerName = customerObj.Name;
                    }
                }
                
                offerHistoryModels.Add(new OfferHistoryModel
                {
                    Id = offerHistory.Id,
                    OfferId = offerHistory.OfferId,
                    Status = offerHistory.Status,
                    Comments = offerHistory.Comments,
                    UpdatedBy = offerHistory.UpdatedBy,
                    UpdatedOn = offerHistory.UpdatedOn,
                    UpdatedByCustomerId = offerHistory.UpdatedByCustomerId,
                    UpdatedByCustomerName = updatedByCustomerName,
                    Recipients = offerHistory.Recipients,
                    MailId = offerHistory.MailId,
                    MailStatus = offerHistory.MailStatus,
                    IsFollowup = offerHistory.IsFollowup,
                    Type = offerHistory.Type,
                    TemplateId = offerHistory.TemplateId,
                    TemplateName = templateName
                });
            }

            return offerHistoryModels;
        }

    }
}
