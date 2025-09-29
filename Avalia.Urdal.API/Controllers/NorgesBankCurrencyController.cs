using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using Avalia.Urdal.API.Services;
using System.Data;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class NorgesBankCurrencyController : ControllerBase
    {

        private readonly INorgesBankCurrencyServices _norgesBankCurrencyServices;
        private readonly IReginnServices _reginnServices;
        public NorgesBankCurrencyController(INorgesBankCurrencyServices norgesBankCurrencyServices, IReginnServices reginnServices)
        {
            _norgesBankCurrencyServices = norgesBankCurrencyServices;
            _reginnServices = reginnServices;
        }



        [HttpGet]
        [Route("read_from_live")]
        public async Task<ActionResult<List<NorgesBankResponseModel>>> ReadCurrencyRates()
        {
            List<int> categoryGroupIds = new List<int>() { 1, 2, 3 };
            List<int> categoryIds = new List<int>() { 1, 2, 3 };

            var machineData = new ReginnMachineCreate_MachineData();
            machineData.srRegistrationTag = "DEM411";
            machineData.serialNumber = "82460011";
            machineData.resellerOrgNr = "926918281";
            machineData.emissionStage = "EL";
            machineData.manufactoryData = new ReginnMachineCreate_ManufactoryData()
            {
                model_data = new ReginnMachineCreate_ModelData()
                {
                    id = 15
                }
            };
            var machineCreateObj = await _reginnServices.CreateMachine(machineData);
            //var machineGetObj = await _reginnServices.GetMachine(machineCreateObj.Machine_Id);
            var machineGetObj = await _reginnServices.GetMachine(126658);

            var ownershipData = new ReginnOwnershipUpdate_MachineData();
            ownershipData.machineId = 126658;
            ownershipData.machineOwnershipVatId = "926918281";
            var ownershipObj = await _reginnServices.UpdateOwnership(ownershipData);

            var list = await _reginnServices.GetMachines();

            return await _norgesBankCurrencyServices.ReadCurrencyRates();
        }
    }
}
