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
using System.Linq;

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
            //List<int> categoryIds = new List<int>() { 1, 2, 3 };
            //var models = await _reginnServices.GetModels(categoryIds);

            var machineData = new ReginnMachineCreate_MachineData();
            machineData.srRegistrationTag = "DEM450";
            machineData.serialNumber = "248998859";
            machineData.resellerOrgNr = "926918281";
            machineData.manufactoryData = new ReginnMachineCreate_ManufactoryData()
            {
                model_data = new ReginnMachineCreate_ModelData()
                {
                    id = 1
                }
            };
            machineData.hourCounter = 1;
            var machineObj = await _reginnServices.CreateMachine(machineData);
            //var machineGetObj = await _reginnServices.GetMachine(machineCreateObj.Machine_Id);

            //var oda = await _reginnServices.FindManufacturer("Astra");
            // MODEL
            //var modelData = new ReginnModelCreate_Data();
            //modelData.modelName = "DigitoolModel";
            //modelData.manufacturerId = 1;
            //modelData.categoryId = 0;
            //var modelObj = await _reginnServices.CreateModel(modelData);

            // 126928 126929 126930
            // 126931
            // 126932
            //if (machineObj != null)
            //{
            //    var ownershipObj = await _reginnServices.UpdateOwnership(machineObj.Machine_Id, "923413804");
            //}

            //var categoryGroups = await _reginnServices.GetCategoryGroups();
            //var categoryGroupIds = categoryGroups.Select(x => x.Category_Group_Id).ToList();
            //var categories = await _reginnServices.GetCategories(categoryGroupIds);
            //var categoryIds = categories.Select(x => x.Category_Id).ToList();
            //var models = await _reginnServices.GetModels(categoryIds);

            //var ownershipObj = await _reginnServices.UpdateOwnership(126932, "923413804");
            //var machineGetObj = await _reginnServices.GetMachine(126931);
            //var manufacturerObj = await _reginnServices.FindManufacturer("takeuchi mfg");
            //var modelObj = await _reginnServices.FindModel("1 part 10 mm");

            //var inspections = await _reginnServices.GetInspectionReport("EFB7885C95BE4411B970ABC088165F6E");
            //var machines = await _reginnServices.GetMachines();

            return await _norgesBankCurrencyServices.ReadCurrencyRates();
        }
    }
}
