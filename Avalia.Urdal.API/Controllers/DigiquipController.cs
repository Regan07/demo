using System.Collections.Generic;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class DigiquipController : ControllerBase
    {
        private readonly IDigiQuipServices _digiquipService;

        public DigiquipController(
            IDigiQuipServices digiquipService
        )
        {
            _digiquipService = digiquipService;
        }

        //Get method 
        //To find assets by serial number
        [HttpGet("find_asset_by_serial_number")]
        public async Task<List<DigiQuipAssetWithAssetType>> FindAsset(
            [FromServices] IDBRepository<EquipmentFabricate> fabricateRepository,
            [FromServices] IDBRepository<EquipmentModel> modelRepository,
            [FromQuery] string serial_number, int fabricate, int model)
        {
            // Validate inputs
            if (!string.IsNullOrEmpty(serial_number) && fabricate > 0 && model > 0)
            {
                //get fabricate and model objects
                var fabricateObj = await fabricateRepository.GetById(fabricate);
                var modelObj = await modelRepository.GetById(model);
                if (fabricateObj == null || modelObj == null)
                {
                    return new List<DigiQuipAssetWithAssetType>();
                }
                var assets = await _digiquipService.FindAssetsBySerialNumber(serial_number, fabricateObj.Name, modelObj.Name);
                return assets;
            }
            return new List<DigiQuipAssetWithAssetType>();
        }

        //Get method
        //To get identifier details by identity value and qr code source
        [HttpGet("get_identifier")]
        public async Task<DigiQuipIdentifierWithExternalContentAndAsset> GetIdentifier(
            [FromQuery] string barcode)
        {
            // Validate inputs
            if (!string.IsNullOrEmpty(barcode))
            {
                var identifier = await _digiquipService.GetIdentifier(barcode, Constants.DIGIQUIP_DIGIQUIP_QR);
                return identifier;
            }
            return null;
        }
    }
}
