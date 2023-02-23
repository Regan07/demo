using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    //dont have authorize here, it is open api for user approval/Decline
    [Route("api/[controller]")]
    [ApiController]
    public class OfferOpenController : ControllerBase
    {
        private readonly IAdminDBRepository<Tenant> _adminDBRepository;
        private readonly IConfiguration _configuration;
        private readonly ISmtpConfiguration _smtpConfiguration;
        public OfferOpenController(
            IAdminDBRepository<Tenant> adminDBRepository,
            IConfiguration configuration,
            ISmtpConfiguration smtpConfiguration)
        {
            _configuration = configuration;
            _adminDBRepository = adminDBRepository;
            _smtpConfiguration = smtpConfiguration;
        }

        [HttpPost]
        [Route("verify_token")]
        public async Task<ActionResult> VerifyToken(OfferOpenApiModel model)
        {
            var tenant = await getTenant(model);
            if (tenant == null)
            {
                return StatusCode(Constants.INVALID_TOKEN_STATUS_CODE);//invalid token
            }

            IDBRepository<Offer> offersRepository = new DBRepository<Offer>(_configuration, tenant.DbName);
            var offerObj = await offersRepository.GetById(tenant.OfferId);
            if (offerObj != null)
            {
                if (offerObj.IsUserActionSubmitted != null && (bool)offerObj.IsUserActionSubmitted)
                {
                    return StatusCode(Constants.INVALID_TOKEN_STATUS_CODE);
                }
            }
            return Ok();
        }

        [HttpPost]
        [Route("set_as_accepted")]
        public async Task<ActionResult> SetAsAccepted(OfferOpenApiModel model)
        {
            var tenant = await getTenant(model);
            if (tenant == null)
            {
                return StatusCode(Constants.INVALID_TOKEN_STATUS_CODE);
            }

            IDBRepository<Offer> offersRepository = new DBRepository<Offer>(_configuration, tenant.DbName);
            var offerObj = await offersRepository.GetById(tenant.OfferId);
            if (offerObj != null)
            {
                if (offerObj.IsUserActionSubmitted != null && (bool)offerObj.IsUserActionSubmitted)
                {
                    return StatusCode(Constants.INVALID_TOKEN_STATUS_CODE);
                }

                offerObj.Status = Constants.OFFER_STATE_ACCEPTED;
                offerObj.IsUserActionSubmitted = true;
                await offersRepository.Update(offerObj);

                //add history
                IDBRepository<OfferHistory> offersHistoryRepository = new DBRepository<OfferHistory>(_configuration, tenant.DbName);
                await addHistory(offersHistoryRepository, offerObj);

                //notify the offer creater on acceptance
                if (offerObj.Created_By != null)
                {
                    await notifyCreatorOfTheOffer(tenant, offerObj);
                }
            }
            else
            {
                return StatusCode(Constants.INVALID_TOKEN_STATUS_CODE);
            }

            return Ok();
        }

        [HttpPost]
        [Route("set_as_declined")]
        public async Task<ActionResult> SetAsDeclined(OfferOpenApiModel model)
        {
            var tenant = await getTenant(model);
            if (tenant == null)
            {
                return StatusCode(Constants.INVALID_TOKEN_STATUS_CODE);
            }
            IDBRepository<Offer> offersRepository = new DBRepository<Offer>(_configuration, tenant.DbName);
            var offerObj = await offersRepository.GetById(tenant.OfferId);
            if (offerObj != null)
            {
                if (offerObj.IsUserActionSubmitted != null && (bool)offerObj.IsUserActionSubmitted)
                {
                    return StatusCode(Constants.INVALID_TOKEN_STATUS_CODE);
                }

                offerObj.Status = Constants.OFFER_STATE_DECLINED;
                offerObj.DeclinedComments = model.DeclinedComments;
                offerObj.IsUserActionSubmitted = true;
                await offersRepository.Update(offerObj);

                //add history
                IDBRepository<OfferHistory> offersHistoryRepository = new DBRepository<OfferHistory>(_configuration, tenant.DbName);
                await addHistory(offersHistoryRepository, offerObj);

                //notify the offer creater on declined
                if (offerObj.Created_By != null)
                {
                    await notifyCreatorOfTheOffer(tenant, offerObj);
                }
            }
            else
            {
                return StatusCode(Constants.INVALID_TOKEN_STATUS_CODE);
            }

            return Ok();
        }

        private async Task notifyCreatorOfTheOffer(OfferOpenApiLinkWithDBName tenant, Offer offer)
        {
            IDBRepository<User> usersRepository = new DBRepository<User>(_configuration, tenant.DbName);
            var userObj = await usersRepository.GetById(offer.Created_By ?? 0);
            if (userObj != null && !string.IsNullOrEmpty(userObj.Email))
            {
                string status = string.Empty;
                if (offer.Status == Constants.OFFER_STATE_DECLINED)
                {
                    status = "Avslått";
                }
                else if (offer.Status == Constants.OFFER_STATE_ACCEPTED)
                {
                    status = "Akseptert";
                }
                string offerNumber = string.Empty;
                if (offer.Number != null)
                {
                    offerNumber = $"Tilbud: {offer.Number} - {status}";
                }
                string webUrl = _configuration["WebUrl"];
                string offerUrl = $"{webUrl}offers/{offer.Id}/detail";
                string body = $"Hei, tilbudsnr <a href='{offerUrl}'>{offer.Number}</a> er blitt {status.ToLower()}.";
                MailSender.SendMailAsync(_smtpConfiguration, _smtpConfiguration.From, new System.Collections.Generic.List<string> { userObj.Email }, null, null, offerNumber, body, null);
            }
        }

        private async Task<OfferOpenApiLinkWithDBName> getTenant(OfferOpenApiModel model)
        {
            if (!string.IsNullOrEmpty(model.AuthToken))
            {
                //need to implement the logic to get tenant here
                string linkAsBase64Str = CommonHelper.Base64Decode(model.AuthToken);
                var offerOpenApiLinkWithDBName = JsonConvert.DeserializeObject<OfferOpenApiLinkWithDBName>(linkAsBase64Str);
                if (offerOpenApiLinkWithDBName != null)
                {
                    var tenant = await _adminDBRepository.GetById(offerOpenApiLinkWithDBName.TenantId);
                    if (tenant == null)
                    {
                        return null;
                    }
                    offerOpenApiLinkWithDBName.DbName = tenant.DBName;
                    return offerOpenApiLinkWithDBName;
                }
            }
            return null;
        }

        private async Task addHistory(
            IDBRepository<OfferHistory> _offerHistoriesRepository,
            Offer obj, string comments = null, string receipents = null)
        {
            OfferHistory offerHistory = new OfferHistory();
            offerHistory.OfferId = obj.Id;
            offerHistory.Status = obj.Status;
            offerHistory.UpdatedOn = DateTime.Now;
            if (!string.IsNullOrEmpty(receipents))
            {
                offerHistory.Recipients = receipents;
            }

            if (!string.IsNullOrEmpty(comments))
            {
                offerHistory.Comments = comments;
            }
            else
            {
                offerHistory.Comments = "Updated";
            }
            await _offerHistoriesRepository.Add(offerHistory);
        }
    }
}
