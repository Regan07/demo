using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class WarehouseOrderTrackingsController : ControllerBase
    {
        private readonly IDBRepository<WarehouseOrderTracking> _warehouseOrderTrackingRepository;
        private readonly IDBRepository<WarehouseOrder> _warehouseOrderRepository;
        private readonly IAuthServices _authServices;
        public WarehouseOrderTrackingsController(
            IDBRepository<WarehouseOrderTracking> warehouseOrderTrackingRepository,
            IDBRepository<WarehouseOrder> warehouseOrderRepository,
            IAuthServices authServices)
        {
            _warehouseOrderTrackingRepository = warehouseOrderTrackingRepository;
            _warehouseOrderRepository = warehouseOrderRepository;
            _authServices = authServices;
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<WarehouseOrderTracking> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), query));
            return result;
        }

        [HttpPost]
        [Route("add_download_log/{warehouse_order_id}")]
        public async Task<ActionResult<bool>> AddDownloadLog(int warehouse_order_id)
        {
            var invoiceObj = await _warehouseOrderRepository.GetById(warehouse_order_id);
            if(invoiceObj != null)
            {
                WarehouseOrderTracking warehouseOrderTracking = new WarehouseOrderTracking();
                warehouseOrderTracking.Date_On = DateTime.Now;
                warehouseOrderTracking.WarehouseOrder_Id = warehouse_order_id;
                warehouseOrderTracking.Action = "Download";
                warehouseOrderTracking.UserId = _authServices.GetUserId();
                warehouseOrderTracking.Recepient = "";

                await _warehouseOrderTrackingRepository.Add(warehouseOrderTracking);
            }
            return true;
        }
    }
}