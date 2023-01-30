using Avalia.Urdal.API.Models.CoBuilder;
using Avalia.Urdal.API.Services.CoBuilder;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Avalia.Urdal.API.Filters;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class CoBuilderController : ControllerBase
    {
        private readonly ICoBuilderService _coBuilderService;
        private readonly IDBRepository<Order> _orderRepository;
        
        public CoBuilderController(ICoBuilderService coBuilderService, IDBRepository<Order> orderRepository)
        {
            _orderRepository = orderRepository;
            _coBuilderService = coBuilderService;
        }
        [HttpPost]
        [Route("sync_coBuilder_docs")]
        public async Task<ActionResult<bool>> SyncDocumentFromCoBuilder(CoBuilderRequest request)
        {
            if (request.productNumbers.Count == 0)
            {
                return false;
            }
            var orderObj = await _orderRepository.GetById(Convert.ToInt32(request.orderId));
            string sharePointId = orderObj != null ? orderObj.CoBuilder_Folder_SharePoint_Id : "";
            if (!string.IsNullOrEmpty(sharePointId))
            {
                foreach (var productNumber in request.productNumbers)
                {
                     await _coBuilderService.SyncDocumentFromCoBuilder(productNumber, sharePointId);
                }
                return true;
               
            }
            return false;
        }
    }
}
