using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class DrainFillsController : ControllerBase
    {
        private readonly IDBRepository<DrainFill> _dBRepository;
        private readonly IDBRepository<User> _userRepository;
        private readonly IDBRepository<Product> _productRepository;
        private readonly IDBRepository<DrainFillHistory> _drainFillHistoryRepository;
        private readonly IMapper _mapper;
        private readonly IAuthServices _authServices;
        private readonly IDBRepository<User> _usersRepository;
        public DrainFillsController(
            IDBRepository<DrainFill> dBRepository,
            IDBRepository<DrainFillHistory> drainFillHistoryRepository,
            IDBRepository<Product> productRepository,
            IDBRepository<User> userRepository,
            IMapper mapper,
            IAuthServices authServices,
            IDBRepository<User> usersRepository)
        {
            _dBRepository = dBRepository;
            _productRepository = productRepository;
            _drainFillHistoryRepository = drainFillHistoryRepository;
            _userRepository = userRepository;
            _mapper = mapper;
            _authServices = authServices;
            _usersRepository = usersRepository;
        }

        [HttpGet]
        [Route("get_by_checklist/{checklist_id}")]
        public async Task<ActionResult<DrainFill>> GetByChecklist(int checklist_id)
        {
            return await _dBRepository.GetSingle(x => x.ChecklistId == checklist_id);
        }

        [HttpGet]
        [Route("get_by_equipment/{equipment_id}")]
        public async Task<IEnumerable<DrainFill>> GetByEquipment(
            [FromServices] IDBRepository<EquipmentChecklist> equipmentChecklistsRepository,
            int equipment_id)
        {
            var checklists = await equipmentChecklistsRepository.GetMultiple(x => x.Equipment_Id == equipment_id);
            var checklistIds = checklists.Select(x => x.Id).ToList();
            if (checklistIds != null)
            {
                return await _dBRepository.GetMultiple(x => checklistIds.Contains(x.ChecklistId));
            }
            return new List<DrainFill>();
        }

        [HttpGet]
        [Route("get_dataset_for_cooling_report/{equipment_id}")]
        public async Task<ActionResult<DrainFillReportResult>> GetCoolingReportResult(
            [FromServices] IDBRepository<EquipmentChecklist> equipmentChecklistsRepository,
            [FromServices] IDBRepository<Equipment> equipmentsRepository,
            [FromServices] IDBRepository<EquipmentType> equipmentTypesRepository,
            [FromServices] IDBRepository<EquipmentModel> equipmentModelsRepository,
            [FromServices] IDBRepository<EquipmentFabricate> equipmentFabricatesRepository,
            [FromServices] IDBRepository<Refrigerant> refrigerantsRepository,
            [FromServices] IDBRepository<Building> buildingsRepository,
            [FromServices] IDBRepository<Customer> customersRepository,
            int equipment_id)
        {
            DrainFillReportResult result = new DrainFillReportResult();
            var equipment = await equipmentsRepository.GetById(equipment_id);
            if (equipment == null)
            {
                return NotFound();
            }
            result.Equipment = equipment;
            result.Customer = await customersRepository.GetById(result.Equipment.Customer_Id ?? 0);
            if (result.Customer == null)
            {
                result.Customer = new Customer();
            }
            result.EquipmentFabricate = await equipmentFabricatesRepository.GetById(equipment.Fabricate_Id ?? 0);
            if (result.EquipmentFabricate == null)
            {
                result.EquipmentFabricate = new EquipmentFabricate();
            }
            result.EquipmentType = await equipmentTypesRepository.GetById(equipment.Type_Id ?? 0);
            if (result.EquipmentType == null)
            {
                result.EquipmentType = new EquipmentType();
            }
            result.Building = await buildingsRepository.GetById(equipment.Building_Id ?? 0);
            if (result.Building == null)
            {
                result.Building = new Building();
            }
            result.EquipmentModel = await equipmentModelsRepository.GetById(equipment.Model_Id ?? 0);
            if (result.EquipmentModel == null)
            {
                result.EquipmentModel = new EquipmentModel();
            }
            result.Refrigerant = await refrigerantsRepository.GetById(equipment.Refrigerant_Id ?? 0);
            if (result.Refrigerant == null)
            {
                result.Refrigerant = new Refrigerant();
            }

            result.DrainFills = new List<DrainFillViewModel>();
            var users = await _usersRepository.GetAll();

            var checklists = await equipmentChecklistsRepository.GetMultiple(x => x.Equipment_Id == equipment_id);
            var checklistIds = checklists.Select(x => x.Id).ToList();
            if (checklistIds != null)
            {
                var drainFills = await _dBRepository.GetMultiple(x => checklistIds.Contains(x.ChecklistId));
                if (drainFills != null)
                {
                    foreach (var drainFill in drainFills)
                    {
                        var viewModel = _mapper.Map<DrainFillViewModel>(drainFill);
                        var userObj = users.FirstOrDefault(x => x.Id == drainFill.UserId);
                        if (userObj != null)
                        {
                            viewModel.UserInitial = userObj.Initial;
                        }
                        result.DrainFills.Add(viewModel);
                    }
                }
            }
            return result;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DrainFillViewModel>> Get(
            [FromServices] IDBRepository<Product> productsRepository,
            int id)
        {
            var drainAndFill = await _dBRepository.GetById(id);
            if (drainAndFill == null)
            {
                return NotFound();
            }
            var drainAndFillView = _mapper.Map<DrainFillViewModel>(drainAndFill);
            var drainProduct = await productsRepository.GetById(drainAndFill.DrainProductId);
            if (drainProduct != null)
            {
                drainAndFillView.DrainProductNumber = drainProduct.Number;
            }
            var fillProduct = await productsRepository.GetById(drainAndFill.FillProductId);
            if (fillProduct != null)
            {
                drainAndFillView.FillProductNumber = fillProduct.Number;
            }
            return drainAndFillView;
        }

        [HttpGet]
        [Route("get_histories/{id}")]
        public async Task<IEnumerable<DrainFillHistory>> GetHistories(int id)
        {
            return await _drainFillHistoryRepository.GetMultiple(x => x.DrainFillId == id);
        }

        [HttpPost]
        public async Task<ActionResult<DrainFill>> Post(DrainFill obj)
        {
            var existingObj = await _dBRepository.GetSingle(x => x.ChecklistId == obj.ChecklistId);
            obj.UserId = _authServices.GetUserId();
            var userObj = await _usersRepository.GetById(obj.UserId);
            if (userObj != null)
            {
                obj.CertificateNumber = userObj.CertificateNumber;
            }
            DrainFill newObj = new DrainFill();
            if (existingObj == null)
            {
                newObj = await _dBRepository.Add(obj);
            }
            else
            {
                obj.Id = existingObj.Id;
                newObj = await _dBRepository.Update(obj);
            }

            await addHistory(newObj);
            return newObj;
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                return await _dBRepository.Delete(obj);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                return await _dBRepository.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }


        [HttpPost]
        [Route("generate_report")]
        public async Task<IEnumerable<DrainFillReportsResult>> GetReports(DrainFillReportsRequest request)
        {
            return await FilterDrainFillsForReport(request);
        }

        private async Task<List<DrainFillReportsResult>> FilterDrainFillsForReport(DrainFillReportsRequest request)
        {
            var alldrainFills = await _dBRepository.GetMultiple(x => x.DrainProductId > 0 || x.FillProductId > 0);
            if (request.UserId != null && request.UserId > 0)
            {
                alldrainFills = alldrainFills.Where(x => x.UserId == request.UserId);
            }

            if (request.DrainFillType != null && request.DrainFillType > 0)
            {
                alldrainFills = alldrainFills.Where(x => x.DrainFillType == request.DrainFillType);
            }

            if (request.ProductIds != null && request.ProductIds.Count > 0)
            {
                alldrainFills = alldrainFills.Where(x => request.ProductIds.Contains(x.FillProductId) || request.ProductIds.Contains(x.DrainProductId));
            }

            if (request.FromDate != null)
            {
                alldrainFills = alldrainFills.Where(x => x.DateOn >= request.FromDate);
            }

            if (request.TillDate != null)
            {
                alldrainFills = alldrainFills.Where(x => x.DateOn <= request.TillDate);
            }

            var allUsers = await _userRepository.GetAll();
            var allGasTypeProducts = await _productRepository.GetMultiple(x => x.Type == Constants.PRODUCT_TYPE_GAS);
            var result = new List<DrainFillReportsResult>();
            foreach (var fills in alldrainFills)
            {
                var fillViewModel = JsonConvert.DeserializeObject<DrainFillReportsResult>(JsonConvert.SerializeObject(fills));

                fillViewModel.FillProduct_Name = fillViewModel.FillProductId > 0 ? allGasTypeProducts.FirstOrDefault(x => x.Id == fillViewModel.FillProductId)?.Name : string.Empty;
                fillViewModel.DrainProduct_Name = fillViewModel.DrainProductId > 0 ? allGasTypeProducts.FirstOrDefault(x => x.Id == fillViewModel.DrainProductId)?.Name : string.Empty;
                fillViewModel.UserName = fillViewModel.UserId > 0 ? allUsers.FirstOrDefault(x => x.Id == fillViewModel.UserId)?.Name : string.Empty;

                result.Add(fillViewModel);
            }

            return result;
        }

        /*[HttpPost]
        [Route("generate_xlsx")]
        public async Task<ActionResult<string>> GenerateXlsxReport(ReportsOfferRequestModel filter)
        {
            var results = await FilterOffersForReport(filter);
            return Path.GetFileName(_offerServices.GenerateReportExcel("Rapport_Tilbud_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx", results, filter.Columns));
        }*/

        private async Task addHistory(DrainFill obj)
        {
            DrainFillHistory drainFillHistory = _mapper.Map<DrainFillHistory>(obj);
            drainFillHistory.DrainFillId = obj.Id;
            await _drainFillHistoryRepository.Add(drainFillHistory);
        }
    }
}