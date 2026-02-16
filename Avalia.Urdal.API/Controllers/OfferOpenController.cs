using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Interfaces;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Humanizer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Avalia.Urdal.API.Controllers
{
    //dont have authorize here, it is open api for user approval/Decline
    [Route("api/[controller]")]
    [ApiController]
    public class OfferOpenController : ControllerBase
    {
        private readonly IAdminDBRepository<Tenant> _adminDBRepository;
        private readonly IAdminDBRepository<SharePointCredential> _sharePointCredentialRepository;
        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly ISmtpConfiguration _smtpConfiguration;
        private readonly IGraphAPIConfiguration _graphAPIConfiguration;
        private readonly IMailServices _mailServices;
        private readonly ISmtpMailboxServices _smtpMailboxServices;
        private readonly ILoggerManager _loggerManager;
        public OfferOpenController(
            IAdminDBRepository<Tenant> adminDBRepository,
            IAdminDBRepository<SharePointCredential> sharePointCredentialRepository,
            IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider,
            IDBBackgroundActionsManager backgroundActionsManager,
            ISmtpConfiguration smtpConfiguration,
            IGraphAPIConfiguration graphAPIConfiguration,
            IMailServices mailServices,
            ISmtpMailboxServices smtpMailboxServices,
            ILoggerManager loggerManager)
        {
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _adminDBRepository = adminDBRepository;
            _sharePointCredentialRepository = sharePointCredentialRepository;
            _smtpConfiguration = smtpConfiguration;
            _graphAPIConfiguration = graphAPIConfiguration;
            _mailServices = mailServices;
            _smtpMailboxServices = smtpMailboxServices;
            _loggerManager = loggerManager;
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

            var tenantObj = await getTenantByDbName(tenant.DbName);

            IDBRepository<Offer> offersRepository = new DBRepository<Offer>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);
            var offerObj = await offersRepository.GetById(tenant.OfferId);
            if (offerObj != null)
            {
                if (offerObj.IsUserActionSubmitted == true)
                {
                    return StatusCode(Constants.INVALID_TOKEN_STATUS_CODE);
                }
            }
            return Ok();
        }

        [HttpGet("tenant_translations")]
        public async Task<ActionResult<List<DAL.Models.Translation>>> GetTranslations(string authToken)
        {
            var tenant = await getTenant(new OfferOpenApiModel()
            {
                AuthToken = authToken
            });
            
            if (tenant == null)
            {
                return StatusCode(Constants.INVALID_TOKEN_STATUS_CODE);//invalid token
            }

            var tenantObj = await getTenantByDbName(tenant.DbName);
            IDBRepository<DAL.Models.Translation> translationsRepo = new DBRepository<DAL.Models.Translation>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);

            var result = await translationsRepo.GetAll();
            return result.OrderBy(x => x.SectionKey).ToList();
        }

        [HttpPost]
        [Route("verify_order_token")]
        public async Task<ActionResult> VerifyOrderToken(OfferOpenApiModel model)
        {
            var tenant = await getTenant(model);
            if (tenant == null)
            {
                return StatusCode(Constants.INVALID_TOKEN_STATUS_CODE);//invalid token
            }

            var tenantObj = await getTenantByDbName(tenant.DbName);

            IDBRepository<Order> ordersRepository = new DBRepository<Order>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);
            var offerObj = await ordersRepository.GetById(tenant.OfferId);
            if (offerObj != null)
            {
                if (offerObj.IsUserActionSubmitted == true)
                {
                    return StatusCode(Constants.INVALID_TOKEN_STATUS_CODE);
                }
            }
            return Ok();
        }

        [HttpPost]
        [Route("get_content_template")]
        public async Task<ActionResult<OfferMailStatusTemplate>> GetOfferStatusTemplate(OfferOpenApiModel model)
        {
            var tenant = await getTenant(model);
            if (tenant != null)
            {
                var tenantObj = await getTenantByDbName(tenant.DbName);

                IDBRepository<OfferMailStatusTemplate> offersTemplateRepository = new DBRepository<OfferMailStatusTemplate>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);
                var offerTemplateObj = await offersTemplateRepository.GetSingle(x => x.Id != 0);
                if (offerTemplateObj != null)
                {
                    return offerTemplateObj;
                }
            }
            return null;
        }

        private async Task<Tenant> getTenantByDbName(string dbName)
        {
            IAdminDBRepository<Tenant> adminDBRepository = new AdminDBRepository<Tenant>(_configuration);
            var tenantObj = await adminDBRepository.GetSingle(x => x.DBName.ToLower().Trim() == dbName.ToLower().Trim());
            return tenantObj;
        }

        [HttpPost]
        [Route("set_status/{status}")]
        public async Task<ActionResult> SetAsAccepted(OfferOpenApiModel model, int status)
        {
            var tenant = await getTenant(model);
            if (tenant == null)
            {
                return StatusCode(Constants.INVALID_TOKEN_STATUS_CODE);
            }

            var tenantObj = await getTenantByDbName(tenant.DbName);

            IDBRepository<Offer> offersRepository = new DBRepository<Offer>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);
            IDBRepository<OfferStatusList> offerStatusListRepository = new DBRepository<OfferStatusList>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);
            var offerObj = await offersRepository.GetById(tenant.OfferId);
            if (offerObj != null
                && new List<int>() { Constants.OFFER_STATE_ACCEPTED, Constants.OFFER_STATE_DECLINED, Constants.OFFER_STATE_CONTACT_ME }.Contains(status))
            {
                if (offerObj.IsUserActionSubmitted == true)
                {
                    return StatusCode(Constants.INVALID_TOKEN_STATUS_CODE);
                }

                int oldOfferStatus = offerObj.Status ?? 0;
                int newOfferStatus = status;
                if (oldOfferStatus != newOfferStatus)
                {
                    offerObj.StatusUpdatedOn = DateTime.Now;
                }

                offerObj.Status = status;
                if (offerObj.Status == Constants.OFFER_STATE_DECLINED) offerObj.DeclinedComments = model.DeclinedComments;
                offerObj.IsUserActionSubmitted = true;
                await offersRepository.Update(offerObj);

                var offerStatus = await offerStatusListRepository.GetSingle(x => x.Id == offerObj.Status);
                if (offerStatus != null)
                {
                    offerObj.Probability = offerStatus.Probability;
                    await offersRepository.Update(offerObj);
                }

                //add history
                IDBRepository<OfferHistory> offersHistoryRepository = new DBRepository<OfferHistory>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);
                await addHistory(offersHistoryRepository, offerObj, null, null);

                //notify the offer creater on acceptance
                if (offerObj.Created_By != null)
                {
                    await notifyCreatorOfTheOffer(tenantObj, offerObj);
                }
            }
            else
            {
                return StatusCode(Constants.INVALID_TOKEN_STATUS_CODE);
            }

            return Ok();
        }

        [HttpPost]
        [Route("set_order_status/{status}")]
        public async Task<ActionResult> SetAsOrderAccepted(OfferOpenApiModel model, int status)
        {
            var tenant = await getTenant(model);
            if (tenant == null)
            {
                return StatusCode(Constants.INVALID_TOKEN_STATUS_CODE);
            }

            var tenantObj = await getTenantByDbName(tenant.DbName);

            IDBRepository<Order> offersRepository = new DBRepository<Order>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);
            IDBRepository<OrderStatusList> orderStatusRepository = new DBRepository<OrderStatusList>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);

            var offerObj = await offersRepository.GetById(tenant.OfferId);
            if (offerObj != null
                && new List<int>() { Constants.CUSTOMER_OFFER_STATUS_ACCEPTED, Constants.CUSTOMER_OFFER_STATUS_DECLINED, Constants.CUSTOMER_OFFER_STATUS_CONTACT_ME }.Contains(status))
            {
                if (offerObj.IsUserActionSubmitted == true)
                {
                    return StatusCode(Constants.INVALID_TOKEN_STATUS_CODE);
                }

                // 25844 : No need to update status when accepted, declined. Just add to history
                //int oldOfferStatus = offerObj.Status ?? 0;
                //int newOfferStatus = status;
                //if (oldOfferStatus != newOfferStatus)
                //{
                //offerObj.StatusUpdatedOn = DateTime.Now;
                //}

                if (offerObj.Status == Constants.CUSTOMER_OFFER_STATUS_DECLINED) offerObj.DeclinedComments = model.DeclinedComments;
                offerObj.IsUserActionSubmitted = true;

                var acceptOrderStatus = await orderStatusRepository.GetSingle(x => x.SetStatusOnAccept == true);
                var declineOrderStatus = await orderStatusRepository.GetSingle(x => x.SetStatusOnDecline == true);
                if (status == Constants.CUSTOMER_OFFER_STATUS_ACCEPTED && acceptOrderStatus != null)
                {
                    offerObj.Status = acceptOrderStatus.Id;
                }
                else if (status == Constants.CUSTOMER_OFFER_STATUS_DECLINED && declineOrderStatus != null)
                {
                    offerObj.Status = declineOrderStatus.Id;
                }

                await offersRepository.Update(offerObj);

                //add history
                IDBRepository<OrderHistory> orderHistoryRepository = new DBRepository<OrderHistory>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);
                await addOrderHistory(orderHistoryRepository, offerObj);

                //notify the offer creater on acceptance
                if (offerObj.Created_By != null)
                {
                    await notifyCreatorOfTheOrder(tenantObj, offerObj);
                }
            }
            else
            {
                return StatusCode(Constants.INVALID_TOKEN_STATUS_CODE);
            }

            return Ok();
        }

        private async Task notifyCreatorOfTheOrder(Tenant tenant, Order offer)
        {
            IDBRepository<User> usersRepository = new DBRepository<User>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<DefaultMailContent> defaultMailContentRepository = new DBRepository<DefaultMailContent>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IModuleServices moduleServices = new ModuleServices(tenant.DBName, _configuration, _backgroundActionsManager, _connectionStringProvider, _loggerManager);

            var userObj = await usersRepository.GetById(offer.Created_By ?? 0);
            if (userObj != null && !string.IsNullOrEmpty(userObj.Email))
            {
                var userId = 0;
                string subject = string.Empty;
                string body = string.Empty;

                MailContentGetModel mailContentGetModel = new MailContentGetModel();
                mailContentGetModel.RecordId = offer.Id;
                mailContentGetModel.Action = Constants.ORDER_ORDER_NOTIFICATION;
                mailContentGetModel.Module = (int)ModuleIdConstants.OFFER;

                var defaultMailContent = await defaultMailContentRepository.GetSingle(x => x.Action.Equals(mailContentGetModel.Action));
                var moduleFieldValues = await moduleServices.GetModuleRecordPlaceholderValues((int)ModuleIdConstants.ORDER, offer.Id, userId, new Dictionary<string, string>());

                if (defaultMailContent != null)
                {
                    subject = defaultMailContent.Subject ?? string.Empty;
                    body = defaultMailContent.Content ?? string.Empty;

                    foreach (var item in moduleFieldValues)
                    {
                        body = body.Replace("{" + item.Key + "}", item.Value != null ? item.Value.ToString() : string.Empty);
                        subject = subject.Replace("{" + item.Key + "}", item.Value != null ? item.Value.ToString() : string.Empty);
                    }

                    // Process standard footer placeholder
                    var processedFooter = await processStandardFooterPlaceholder(defaultMailContentRepository, moduleServices, userId, tenant);
                    body = body.Replace("{standard_footer}", processedFooter);
                }

                var from = _smtpConfiguration.From;
                var to = new List<string>() { userObj.Email };
                
                ISmtpMailboxServices _smtpMailboxServices = new SmtpMailboxServices(_smtpConfiguration, _configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IMailHistoryTrackingServices mailHistoryTrackingServices = new MailHistoryTrackingServices(_configuration, _connectionStringProvider, _backgroundActionsManager, tenant);

                var smtpConfiguration = await _smtpMailboxServices.GetSmtpConfiguration();
                var mailId = await _mailServices.SendMail(smtpConfiguration, smtpConfiguration.From, to, null, null, subject, body, null, true, (int)ModuleIdConstants.ORDER, offer.Id);

                //log the mail sent history
                await mailHistoryTrackingServices.LogTracking((int)ModuleIdConstants.ORDER, offer.Id, smtpConfiguration.From, to, null, null, subject, body, mailId, 0);
            }
        }

        private async Task notifyCreatorOfTheOffer(Tenant tenant, Offer offer)
        {
            IDBRepository<User> usersRepository = new DBRepository<User>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<DefaultMailContent> defaultMailContentRepository = new DBRepository<DefaultMailContent>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IModuleServices moduleServices = new ModuleServices(tenant.DBName, _configuration, _backgroundActionsManager, _connectionStringProvider, _loggerManager);

            var userObj = await usersRepository.GetById(offer.Created_By ?? 0);
            if (userObj != null && !string.IsNullOrEmpty(userObj.Email))
            {
                var userId = 0;
                string subject = string.Empty;
                string body = string.Empty;

                MailContentGetModel mailContentGetModel = new MailContentGetModel();
                mailContentGetModel.RecordId = offer.Id;
                mailContentGetModel.Action = Constants.OFFER_OFFER_NOTIFICATION;
                mailContentGetModel.Module = (int)ModuleIdConstants.OFFER;

                var defaultMailContent = await defaultMailContentRepository.GetSingle(x => x.Action.Equals(mailContentGetModel.Action));
                var moduleFieldValues = await moduleServices.GetModuleRecordPlaceholderValues((int)ModuleIdConstants.OFFER, offer.Id, userId, new Dictionary<string, string>());

                if (defaultMailContent != null)
                {
                    subject = defaultMailContent.Subject ?? string.Empty;
                    body = defaultMailContent.Content ?? string.Empty;

                    foreach (var item in moduleFieldValues)
                    {
                        body = body.Replace("{" + item.Key + "}", item.Value != null ? item.Value.ToString() : string.Empty);
                        subject = subject.Replace("{" + item.Key + "}", item.Value != null ? item.Value.ToString() : string.Empty);
                    }

                    // Process standard footer placeholder
                    var processedFooter = await processStandardFooterPlaceholder(defaultMailContentRepository, moduleServices, userId, tenant);
                    body = body.Replace("{standard_footer}", processedFooter);
                }

                var standardFooterObj = await defaultMailContentRepository.GetSingle(x => x.Action == "standard_footer");
                var standardFooter = standardFooterObj?.Content ?? string.Empty;
                var footerFieldValues = await moduleServices.GetModuleRecordPlaceholderValues((int)ModuleIdConstants.FOOTER, 0, userId, new Dictionary<string, string>());
                foreach (var item in footerFieldValues)
                {
                    standardFooter = standardFooter.Replace("{" + item.Key + "}", item.Value != null ? item.Value.ToString() : string.Empty);
                }

                body = body.Replace("{standard_footer}", standardFooter);

                var to = new List<string>() { userObj.Email };
                
                ISmtpMailboxServices _smtpMailboxServices = new SmtpMailboxServices(_smtpConfiguration, _configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IMailHistoryTrackingServices mailHistoryTrackingServices = new MailHistoryTrackingServices(_configuration, _connectionStringProvider, _backgroundActionsManager, tenant);

                var smtpConfiguration = await _smtpMailboxServices.GetSmtpConfiguration();
                var mailId = await _mailServices.SendMail(smtpConfiguration, smtpConfiguration.From, new List<string>() { userObj.Email }, null, null, subject, body, null, true, (int)ModuleIdConstants.OFFER, offer.Id);

                //log the mail sent history
                await mailHistoryTrackingServices.LogTracking((int)ModuleIdConstants.OFFER, offer.Id, smtpConfiguration.From, to, null, null, subject, body, mailId, 0);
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

        private async Task addOrderHistory(IDBRepository<OrderHistory> orderHistoryRepository, Order obj, string comments = null, string receipents = null)
        {
            OrderHistory orderHistory = new OrderHistory();
            orderHistory.OrderId = obj.Id;
            orderHistory.Status = obj.Status;
            orderHistory.UpdatedOn = DateTime.Now;
            orderHistory.UpdatedBy = null;
            orderHistory.UpdatedByCustomerId = obj.CustomerId;
            if (!string.IsNullOrEmpty(receipents))
            {
                orderHistory.Recipients = receipents;
            }

            if (!string.IsNullOrEmpty(comments))
            {
                orderHistory.Comments = comments;
            }
            else
            {
                orderHistory.Comments = "Updated";
            }
            await orderHistoryRepository.Add(orderHistory);
        }

        private async Task addHistory(
            IDBRepository<OfferHistory> _offerHistoriesRepository,
            Offer obj, string comments = null, string receipents = null)
        {
            OfferHistory offerHistory = new OfferHistory();
            offerHistory.OfferId = obj.Id;
            offerHistory.Status = obj.Status;
            offerHistory.UpdatedOn = DateTime.Now;
            offerHistory.UpdatedBy = null;
            offerHistory.UpdatedByCustomerId = obj.Customer_Id;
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

        private async Task<string> processStandardFooterPlaceholder(
            IDBRepository<DefaultMailContent> defaultMailContentRepository,
            IModuleServices moduleServices,
            int userId,
            Tenant tenant)
        {
            var standardFooterObj = await defaultMailContentRepository.GetSingle(x => x.Action == "standard_footer");
            var standardFooter = standardFooterObj?.Content ?? string.Empty;
            var footerFieldValues = await moduleServices.GetModuleRecordPlaceholderValues((int)ModuleIdConstants.FOOTER, 0, userId, new Dictionary<string, string>());
            foreach (var item in footerFieldValues)
            {
                standardFooter = standardFooter.Replace("{" + item.Key + "}", item.Value != null ? item.Value.ToString() : string.Empty);
            }

            return standardFooter;
        }
    }
}
