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
                await addOfferHistory(offersHistoryRepository, offerObj);

                //notify the offer creater on acceptance
                await notifyOrderOfferAuthor(tenantObj, offerObj.Created_By ?? 0, offerObj.Id, (int)ModuleIdConstants.OFFER, Constants.OFFER_OFFER_NOTIFICATION);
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

            IDBRepository<Order> ordersRepository = new DBRepository<Order>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);
            IDBRepository<OrderStatusList> orderStatusRepository = new DBRepository<OrderStatusList>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);

            var orderObj = await ordersRepository.GetById(tenant.OfferId);
            if (orderObj != null
                && new List<int>() { Constants.CUSTOMER_OFFER_STATUS_ACCEPTED, Constants.CUSTOMER_OFFER_STATUS_DECLINED, Constants.CUSTOMER_OFFER_STATUS_CONTACT_ME }.Contains(status))
            {
                if (orderObj.IsUserActionSubmitted == true)
                {
                    return StatusCode(Constants.INVALID_TOKEN_STATUS_CODE);
                }

                if (orderObj.Status == Constants.CUSTOMER_OFFER_STATUS_DECLINED)
                {
                    orderObj.DeclinedComments = model.DeclinedComments;
                }

                orderObj.IsUserActionSubmitted = true;

                var acceptOrderStatus = await orderStatusRepository.GetSingle(x => x.SetStatusOnAccept == true);
                var declineOrderStatus = await orderStatusRepository.GetSingle(x => x.SetStatusOnDecline == true);
                if (status == Constants.CUSTOMER_OFFER_STATUS_ACCEPTED && acceptOrderStatus != null)
                {
                    orderObj.Status = acceptOrderStatus.Id;
                }
                else if (status == Constants.CUSTOMER_OFFER_STATUS_DECLINED && declineOrderStatus != null)
                {
                    orderObj.Status = declineOrderStatus.Id;
                }

                await ordersRepository.Update(orderObj);

                //add history
                IDBRepository<OrderHistory> orderHistoryRepository = new DBRepository<OrderHistory>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);
                await addOrderHistory(orderHistoryRepository, orderObj);

                //notify the offer creater on acceptance
                await notifyOrderOfferAuthor(tenantObj, orderObj.Created_By ?? 0, orderObj.Id, (int)ModuleIdConstants.ORDER, Constants.ORDER_ORDER_NOTIFICATION);
            }
            else
            {
                return StatusCode(Constants.INVALID_TOKEN_STATUS_CODE);
            }

            return Ok();
        }

        private async Task notifyOrderOfferAuthor(Tenant tenant, int createdByUserId, int recordId, int moduleId, string action)
        {
            IDBRepository<User> usersRepository = new DBRepository<User>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            var userObj = await usersRepository.GetById(createdByUserId);
            if (userObj != null && !string.IsNullOrEmpty(userObj.Email))
            {
                IDefaultMailContentServices defaultMailContentServices = new DefaultMailContentServices(tenant.DBName, _configuration, _backgroundActionsManager, _connectionStringProvider, _loggerManager);
                ISmtpMailboxServices _smtpMailboxServices = new SmtpMailboxServices(_smtpConfiguration, _configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IMailHistoryTrackingServices mailHistoryTrackingServices = new MailHistoryTrackingServices(_configuration, _connectionStringProvider, _backgroundActionsManager, tenant);

                MailContentGetModel mailContentGetModel = new MailContentGetModel { RecordId = recordId, Action = action, Module = moduleId, UserId = 0 };

                var subject = await defaultMailContentServices.GetMailSubjectContent(mailContentGetModel);
                var body = await defaultMailContentServices.GetBodyContent(mailContentGetModel);

                var to = new List<string>() { userObj.Email };
                

                var smtpConfiguration = await _smtpMailboxServices.GetSmtpConfiguration();
                var mailId = await _mailServices.SendMail(smtpConfiguration, smtpConfiguration.From, to, null, null, subject, body, null, true, moduleId, recordId);

                //log the mail sent history
                await mailHistoryTrackingServices.LogTracking(moduleId, recordId, smtpConfiguration.From, to, null, null, subject, body, mailId, 0);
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

        private async Task addOrderHistory(IDBRepository<OrderHistory> orderHistoryRepository, Order obj)
        {
            OrderHistory orderHistory = new OrderHistory();
            orderHistory.OrderId = obj.Id;
            orderHistory.Status = obj.Status;
            orderHistory.UpdatedOn = DateTime.Now;
            orderHistory.UpdatedBy = null;
            orderHistory.UpdatedByCustomerId = obj.CustomerId;
            orderHistory.Comments = "Updated";

            await orderHistoryRepository.Add(orderHistory);
        }

        private async Task addOfferHistory(IDBRepository<OfferHistory> _offerHistoriesRepository, Offer obj)
        {
            OfferHistory offerHistory = new OfferHistory();
            offerHistory.OfferId = obj.Id;
            offerHistory.Status = obj.Status;
            offerHistory.UpdatedOn = DateTime.Now;
            offerHistory.UpdatedBy = null;
            offerHistory.UpdatedByCustomerId = obj.Customer_Id;
            
            offerHistory.Comments = "Updated";

            await _offerHistoriesRepository.Add(offerHistory);
        }
    }
}
