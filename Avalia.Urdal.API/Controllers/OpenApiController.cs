using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using Avalia.Urdal.DAL.AdminModels;
using Microsoft.Extensions.Configuration;
using Avalia.Urdal.DAL;
using Dapper;
using Newtonsoft.Json;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class OpenApiController : ControllerBase
    {
        public OpenApiController()
        {
        }

        [HttpPost]
        [Route("get_equipment_info")]
        public async Task<ActionResult<OpenApiEquipmentResponseModel>> GetEquipmentInfo(
            [FromServices] IAdminDBRepository<Tenant> adminDBRepository,
            [FromServices] IConfiguration configuration,
            OpenApiEquipmentRequestModel model)
        {
            if (model.Secret != configuration["OpenApiSecrectKey"]) return Unauthorized();

            var tenant = await adminDBRepository.GetSingle(x => x.Domain.ToLower() == model.Domain.ToLower());
            if (tenant == null)
            {
                return Unauthorized();
            }

            var result = new OpenApiEquipmentResponseModel();
            IDBProcedureRepository dBProcedureRepository = new DBProcedureRepository(configuration, tenant.DBName);
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@barcode", model.Barcode);
            var record = await dBProcedureRepository.GeEquipmentDetailView(parameters);
            var equipmentObj = record.FirstOrDefault();
            if (equipmentObj != null)
            {
                result = JsonConvert.DeserializeObject<OpenApiEquipmentResponseModel>(JsonConvert.SerializeObject(equipmentObj));
                IDBRepository<SystemConfiguration> systemConfigRepo = new DBRepository<SystemConfiguration>(configuration, tenant.DBName);

                var systemConfig = await systemConfigRepo.GetSingle(x => x.Id != 0);
                if (systemConfig != null)
                {
                    result.Domain_Logo = systemConfig.Logo;
                }

                return result;
            }

            return NotFound();
        }
    }
}