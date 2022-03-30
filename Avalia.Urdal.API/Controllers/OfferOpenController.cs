using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;

namespace Avalia.Urdal.API.Controllers
{
    //dont have authorize here, it is open api for user approval/Decline
    [Route("api/[controller]")]
    [ApiController]
    public class OfferOpenController : ControllerBase
    {
        private readonly IDBRepository<Offer> _offersRepository;
        public OfferOpenController(IDBRepository<Offer> offersRepository)
        {
            _offersRepository = offersRepository;
        }

        [HttpPost]
        [Route("verify_token")]
        public ActionResult VerifyToken(OfferOpenApiModel model)
        {

            OfferOpenApiLink offerOpenApiLink = new OfferOpenApiLink();
            offerOpenApiLink.TenantId = 0;
            offerOpenApiLink.CustomerDomain = null;
            offerOpenApiLink.OfferId = 1;
            offerOpenApiLink.SentAt = DateTime.Now;

            string linkAsStr = JsonConvert.SerializeObject(offerOpenApiLink);
            string linkAsBase64Str = CommonHelper.Base64Encode(linkAsStr);

            model.AuthToken = linkAsBase64Str;
            var tenant = getTenant(model);
            if(tenant == null)
            {
                return Unauthorized();
            }
            return Ok();
        }

        [HttpPost]
        [Route("set_as_accepted")]
        public ActionResult SetAsAccepted(OfferOpenApiModel model)
        {
            var tenant = getTenant(model);
            if (tenant == null)
            {
                return Unauthorized();
            }

            var offerObj = _offersRepository.GetById(tenant.OfferId);
            if(offerObj != null)
            {
                offerObj.Status = Constants.OFFER_STATE_ACCEPTED;
                _offersRepository.Update(offerObj);

                //notify the offer creater on acceptance
                if(offerObj.Created_By != null)
                {

                }
            }
            else
            {
                return NotFound();
            }

            return Ok();
        }

        [HttpPost]
        [Route("set_as_declined")]
        public ActionResult SetAsDeclined(OfferOpenApiModel model)
        {
            var tenant = getTenant(model);
            if (tenant == null)
            {
                return Unauthorized();
            }

            var offerObj = _offersRepository.GetById(tenant.OfferId);
            if (offerObj != null)
            {
                offerObj.Status = Constants.OFFER_STATE_DECLINED;
                offerObj.DeclinedComments = model.DeclinedComments;
                _offersRepository.Update(offerObj);

                //notify the offer creater on declined
                if (offerObj.Created_By != null)
                {

                }
            }
            else
            {
                return NotFound();
            }

            return Ok();
        }

        private OfferOpenApiLinkWithDBName getTenant(OfferOpenApiModel model)
        {
            if(!string.IsNullOrEmpty(model.AuthToken))
            {
                //need to implement the logic to get tenant here
                string linkAsBase64Str = CommonHelper.Base64Decode(model.AuthToken);
                var offerOpenApiLinkWithDBName = JsonConvert.DeserializeObject<OfferOpenApiLinkWithDBName>(linkAsBase64Str);
                if(offerOpenApiLinkWithDBName != null)
                {
                    offerOpenApiLinkWithDBName.DbName = "Urdal";
                    return offerOpenApiLinkWithDBName;
                }
            }
            return null;
        }
    }
}
