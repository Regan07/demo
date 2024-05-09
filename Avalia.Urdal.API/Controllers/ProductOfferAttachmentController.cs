using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class ProductOfferAttachmentController : ControllerBase
    {
        private readonly IDBRepository<ProductOfferAttachment> _commonManipulations;
        private readonly IConfiguration _configuration;

        public ProductOfferAttachmentController(IDBRepository<ProductOfferAttachment> commonManipulations, IConfiguration configuration)
        {
            _commonManipulations = commonManipulations;
            _configuration = configuration;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductOfferAttachment>> Get(int id)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet]
        [Route("get_auto_added_attachments/{productid}")]
        public async Task<IEnumerable<ProductOfferAttachment>> GetByOrder(int productid)
        {
            return await _commonManipulations.GetMultiple(x => x.ProductId == productid);
        }

        [HttpPost]
        public async Task<ActionResult<bool>> SaveProductInvoiceAttachment(ProductOfferAttachment obj)
        {
            var existingObj = await _commonManipulations.GetSingle(x => x.FileStorageReference == obj.FileStorageReference && x.ProductId == obj.ProductId);
            if (existingObj != null)
            {
                await _commonManipulations.Delete(existingObj);
                return true;
            } else
            {
                var newObj = await _commonManipulations.Add(obj);
                return true;
            }
        }

    }
}
