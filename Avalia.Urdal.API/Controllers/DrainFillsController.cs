using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
using Dapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using OfficeOpenXml;
using OfficeOpenXml.Drawing;
using OfficeOpenXml.Style;
using Shark.PdfConvert;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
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
        private readonly IMapper _mapper;
        private readonly IAuthServices _authServices;
        private readonly IConfiguration _configuration;
        private readonly IDBRepository<User> _userRepository;
        private readonly IDBRepository<DrainFill> _dBRepository;
        private readonly IDBRepository<DrainFillHistory> _drainFillHistoryRepository;
        private readonly IDBRepository<Translation> _translationRepository;
        private readonly IDBRepository<CommonSetting> _commonSettingRepository;
        private readonly IDBRepository<EquipmentRefrigerantDetail> _refrigerantRepository;
        private readonly IDBProcedureRepository _dBProcedureRepository;
        private readonly IDBRepository<EquipmentChecklist> _equipmentChecklistsRepository;
        private readonly IDBRepository<Equipment> _equipmentsRepository;
        private readonly IDBRepository<EquipmentType> _equipmentTypesRepository;
        private readonly IDBRepository<EquipmentModel> _equipmentModelsRepository;
        private readonly IDBRepository<EquipmentFabricate> _equipmentFabricatesRepository;
        private readonly IDBRepository<Refrigerant> _refrigerantsRepository;
        private readonly IDBRepository<Building> _buildingsRepository;
        private readonly IDBRepository<Customer> _customersRepository;
        private readonly IDBRepository<Expertise> _expertisesRepository;
        private readonly IDBRepository<ExpertiseType> _expertiseTypesRepository;
        private readonly IDBRepository<EquipmentRefrigerantDetail> _equipmentRefrigerantRepository;
        private readonly IDBRepository<ChecklistLeakageOrRepair> _leakageOrDisposalRepository;
        private readonly IDBRepository<Contact> _contactRepository;
        public DrainFillsController(
            IDBRepository<User> userRepository,
            IDBRepository<DrainFill> dBRepository,
            IDBRepository<DrainFillHistory> drainFillHistoryRepository,
            IDBRepository<Translation> translationRepository,
            IDBRepository<CommonSetting> commonSettingRepository,
            IDBRepository<EquipmentRefrigerantDetail> refrigerantRepository,
            IDBRepository<EquipmentChecklist> equipmentChecklistsRepository,
            IDBRepository<EquipmentType> equipmentTypesRepository,
            IDBRepository<Equipment> equipmentsRepository,
            IDBRepository<EquipmentModel> equipmentModelsRepository,
            IDBRepository<EquipmentFabricate> equipmentFabricatesRepository,
            IDBRepository<Refrigerant> refrigerantsRepository,
            IDBRepository<Customer> customersRepository,
            IDBRepository<Building> buildingsRepository,
            IDBRepository<Expertise> expertisesRepository,
            IDBRepository<ExpertiseType> expertiseTypesRepository,
            IDBRepository<EquipmentRefrigerantDetail> equipmentRefrigerantRepository,
            IDBRepository<ChecklistLeakageOrRepair> leakageOrDisposalRepository,
            IDBRepository<Contact> contactRepository,
            IDBProcedureRepository dBProcedureRepository,
            IMapper mapper,
            IAuthServices authServices,
            IConfiguration configuration)
        {
            _dBRepository = dBRepository;
            _userRepository = userRepository;
            _userRepository = userRepository;
            _translationRepository = translationRepository;
            _commonSettingRepository = commonSettingRepository;
            _drainFillHistoryRepository = drainFillHistoryRepository;
            _dBProcedureRepository = dBProcedureRepository;
            _refrigerantRepository = refrigerantRepository;
            _equipmentChecklistsRepository = equipmentChecklistsRepository;
            _equipmentsRepository = equipmentsRepository;
            _equipmentTypesRepository = equipmentTypesRepository;
            _equipmentModelsRepository = equipmentModelsRepository;
            _equipmentFabricatesRepository = equipmentFabricatesRepository;
            _refrigerantsRepository = refrigerantsRepository;
            _buildingsRepository = buildingsRepository;
            _customersRepository = customersRepository;
            _expertisesRepository = expertisesRepository;
            _expertiseTypesRepository = expertiseTypesRepository;
            _equipmentRefrigerantRepository = equipmentRefrigerantRepository;
            _leakageOrDisposalRepository = leakageOrDisposalRepository;
            _contactRepository = contactRepository;
            _mapper = mapper;
            _authServices = authServices;
            _configuration = configuration;
        }

        [HttpGet]
        [Route("get_by_checklist/{checklist_id}/{moduleId}")]
        public async Task<IEnumerable<DrainFillViewModel>> GetByChecklist(int checklist_id, int moduleId)
        {
            //return await _dBRepository.GetSingle(x => x.ChecklistId == checklist_id && x.ModuleId == moduleId);
            var drainFills = await _dBRepository.GetMultiple(x => x.ChecklistId == checklist_id && x.ModuleId == moduleId);
            var users = await _userRepository.GetAllWithProjection<DTO_UserSimplifiedModel>();
            var expertiseTypesForProtocol = await _expertiseTypesRepository.GetMultiple(x => x.IsDefaultInProtocol != null && (bool)x.IsDefaultInProtocol);
            IEnumerable<DTO_ExpertiseSimplifiedModelWithCertNumber> allExpertises = new List<DTO_ExpertiseSimplifiedModelWithCertNumber>();
            if (expertiseTypesForProtocol != null)
            {
                var listOfIds = expertiseTypesForProtocol.Select(x => x.Id).ToList();
                if (listOfIds != null && listOfIds.Any())
                {
                    allExpertises = await _expertisesRepository.GetMultipleWithProjection<DTO_ExpertiseSimplifiedModelWithCertNumber>(x => x.ExpertiseType != null && x.ExpertiseType != 0 && listOfIds.Contains(x.ExpertiseType ?? 0));
                }
            }

            var result = new List<DrainFillViewModel>();
            foreach (var drainFill in drainFills)
            {
                var viewModel = _mapper.Map<DrainFillViewModel>(drainFill);
                var userObj = users.FirstOrDefault(x => x.Id == drainFill.UserId);
                if (userObj != null)
                {
                    viewModel.UserInitial = userObj.Initial;

                    var expertiseObj = allExpertises.FirstOrDefault(x => x.UserId == userObj.Id);
                    if (expertiseObj != null)
                    {
                        viewModel.ExpertiseCertNumber = expertiseObj.CertificateNumber;
                    }
                }

                result.Add(viewModel);
            }

            return result;
        }

        [HttpGet]
        [Route("get_no_of_circles/{equipmentId}")]
        public async Task<int> GetNoOfCircles(int equipmentId)
        {
            var refrigerants = await _refrigerantRepository.GetMultiple(x => x.EquipmentId == equipmentId);
            int circles = refrigerants.Count();
            return circles == 0 ? 1 : circles;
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
                return await _dBRepository.GetMultiple(x => checklistIds.Contains(x.ChecklistId) && x.ModuleId == (int)ModuleIdConstants.EQUIPMENT);
            }
            return new List<DrainFill>();
        }

        [HttpGet]
        [Route("get_dataset_for_cooling_report/{equipment_id}")]
        public async Task<ActionResult<DrainFillReportResult>> GetCoolingReportResult(int equipment_id)
        {
            var result = await generateListForCoolingReport(new List<int> { equipment_id });
            if (result != null)
            {
                return result.FirstOrDefault();
            } else
            {
                return null;
            }
        }

        [HttpPost]
        [Route("bulk_get_dataset_for_cooling_report")]
        public async Task<ActionResult<List<DrainFillReportResult>>> GetCoolingReportResult(List<int> equipmentIds)
        {
            var result = await generateListForCoolingReport(equipmentIds);
            return result;
        }

        private async Task<List<DrainFillReportResult>> generateListForCoolingReport(List<int> equipmentIds)
        {
            List<DrainFillReportResult> drainFillReportResults = new List<DrainFillReportResult>();
            if (equipmentIds != null && equipmentIds.Any())
            {
                var users = await _userRepository.GetAllWithProjection<DTO_UserSimplifiedModel>();

                var equipments = await _equipmentsRepository.GetMultiple(x => equipmentIds.Contains(x.Id));

                var allRelatedChecklists = await _equipmentChecklistsRepository.GetMultiple(x => equipmentIds.Contains(x.Equipment_Id));
                if (allRelatedChecklists == null) allRelatedChecklists = new List<EquipmentChecklist>();

                var allRelatedChecklistsIds = allRelatedChecklists.Select(x => x.Id).ToList();
                if (allRelatedChecklistsIds == null) allRelatedChecklistsIds = new List<int>();

                var allEquipmentRefrigerants = await _equipmentRefrigerantRepository.GetMultiple(x => equipmentIds.Contains(x.EquipmentId));

                var allDrainAndFills = await _dBRepository.GetMultiple(x => allRelatedChecklistsIds.Contains(x.ChecklistId) && x.ModuleId == (int)ModuleIdConstants.EQUIPMENT);
                var allLeakageOrDisposals = await _leakageOrDisposalRepository.GetMultiple(x => allRelatedChecklistsIds.Contains(x.ChecklistId) && x.ModuleId == (int)ModuleIdConstants.EQUIPMENT);

                var expertiseTypesForProtocol = await _expertiseTypesRepository.GetMultiple(x => x.IsDefaultInProtocol != null && (bool)x.IsDefaultInProtocol);
                IEnumerable<DTO_ExpertiseSimplifiedModelWithCertNumber> allExpertises = new List<DTO_ExpertiseSimplifiedModelWithCertNumber>();
                if (expertiseTypesForProtocol != null)
                {
                    var listOfIds = expertiseTypesForProtocol.Select(x => x.Id).ToList();
                    if (listOfIds != null && listOfIds.Any())
                    {
                        allExpertises = await _expertisesRepository.GetMultipleWithProjection<DTO_ExpertiseSimplifiedModelWithCertNumber>(x => x.ExpertiseType != null && x.ExpertiseType != 0 && listOfIds.Contains(x.ExpertiseType ?? 0));
                    }
                }

                var allRefrigerents = await _refrigerantsRepository.GetAll();

                var allEquipmentFabricates = await _equipmentFabricatesRepository.GetAll();

                var allEquipmentTypes = await _equipmentTypesRepository.GetAll();

                var allEquipmentModels = await _equipmentModelsRepository.GetAll();

                var customerIds = equipments.Select(x => x.Customer_Id ?? 0).Where(x => x > 0).ToList();
                var allCustomers = await _customersRepository.GetMultiple(x => customerIds.Contains(x.Id));

                foreach (var equipment in equipments)
                {
                    DrainFillReportResult result = new DrainFillReportResult();

                    result.Equipment = equipment;

                    result.Customer = allCustomers.FirstOrDefault(x => x.Id == (equipment.Customer_Id ?? 0));
                    result.Customer ??= new Customer();

                    result.EquipmentFabricate = allEquipmentFabricates.FirstOrDefault(x => x.Id == (equipment.Fabricate_Id ?? 0));
                    result.EquipmentFabricate ??= new EquipmentFabricate();

                    result.EquipmentType = allEquipmentTypes.FirstOrDefault(x => x.Id == (equipment.Type_Id ?? 0));
                    result.EquipmentType ??= new EquipmentType();

                    result.Building = await _buildingsRepository.GetById(equipment.Building_Id ?? 0);
                    result.Building ??= new Building();

                    result.EquipmentModel = allEquipmentModels.FirstOrDefault(x => x.Id == (equipment.Model_Id ?? 0));
                    result.EquipmentModel ??= new EquipmentModel();

                    result.Refrigerant = allRefrigerents.FirstOrDefault(x => x.Id == (equipment.Refrigerant_Id ?? 0));
                    result.Refrigerant ??= new Refrigerant();

                    result.EquipmentRefrigerant = new List<EquipmentRefrigerantDetailViewModel>();

                    result.DrainFills = new List<DrainFillViewModel>();

                    var checklists = allRelatedChecklists.Where(x => x.Equipment_Id == equipment.Id);
                    var checklistIds = checklists.Select(x => x.Id).ToList();

                    if (checklistIds != null)
                    {
                        var drainFills = allDrainAndFills.Where(x => checklistIds.Contains(x.ChecklistId));
                        if (drainFills != null)
                        {
                            var leakageOrDisposals = allLeakageOrDisposals.Where(x => checklistIds.Contains(x.ChecklistId));

                            drainFills = drainFills.OrderBy(x => x.ChecklistId).ThenBy(x => x.CircleNo).ToList();

                            foreach (var drainFill in drainFills)
                            {
                                var viewModel = _mapper.Map<DrainFillViewModel>(drainFill);
                                var userObj = users.FirstOrDefault(x => x.Id == drainFill.UserId);
                                if (userObj != null)
                                {
                                    viewModel.UserInitial = userObj.Initial;

                                    var expertiseObj = allExpertises.FirstOrDefault(x => x.UserId == userObj.Id);
                                    if (expertiseObj != null)
                                    {
                                        viewModel.ExpertiseCertNumber = expertiseObj.CertificateNumber;
                                    }
                                }

                                viewModel.LeakageOrDisposals = new List<ChecklistLeakageOrRepair>();
                                if (leakageOrDisposals != null && leakageOrDisposals.Any())
                                {
                                    var model = leakageOrDisposals.Where(x => x.DrainFillId == drainFill.Id);
                                    if (model != null)
                                    {
                                        viewModel.LeakageOrDisposals.AddRange(model);
                                    }
                                }

                                result.DrainFills.Add(viewModel);
                            }
                        }

                        var equipmentRefrigerants = allEquipmentRefrigerants.Where(x => x.EquipmentId == equipment.Id);
                        if (equipmentRefrigerants != null)
                        {
                            equipmentRefrigerants = equipmentRefrigerants.OrderBy(x => x.CircleNo).ToList();
                            foreach (var equipmentRefrigerant in equipmentRefrigerants)
                            {
                                var viewModel = _mapper.Map<EquipmentRefrigerantDetailViewModel>(equipmentRefrigerant);
                                if (equipmentRefrigerant.Refrigerant_Id != 0 && equipmentRefrigerant.Refrigerant_Id != null)
                                {
                                    var refrigerants = allRefrigerents.FirstOrDefault(x => x.Id == (equipmentRefrigerant.Refrigerant_Id ?? 0));
                                    if (refrigerants != null)
                                    {
                                        viewModel.EquipmentRefrigerantName = refrigerants.Name;
                                    }
                                }
                                result.EquipmentRefrigerant.Add(viewModel);
                            }
                        }
                    }

                    if (result.DrainFills != null)
                    {
                        result.DrainFills = result.DrainFills.OrderByDescending(x => x.DateOn).ToList();
                    }

                    drainFillReportResults.Add(result);
                }
                return drainFillReportResults;
            }
            else return null;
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

        [HttpPost("with_product_numbers")]
        public async Task<ActionResult<List<DrainFillViewModel>>> GetWithProductNumbers(
            [FromServices] IDBRepository<Product> productsRepository,
            List<int> ids)
        {
            List<DrainFillViewModel> listOfDrainFills = new List<DrainFillViewModel>();
            if (ids != null && ids.Any())
            {
                var drainFills = await _dBRepository.GetMultiple(x => ids.Contains(x.Id));
                if (drainFills != null && drainFills.Count() > 0)
                {
                    foreach (var drainFill in drainFills)
                    {
                        var drainAndFill = _mapper.Map<DrainFillViewModel>(drainFill);
                        var drainProduct = await productsRepository.GetById(drainFill.DrainProductId);
                        if (drainProduct != null)
                        {
                            drainAndFill.DrainProductNumber = drainProduct.Number;
                        }
                        var fillProduct = await productsRepository.GetById(drainFill.FillProductId);
                        if (fillProduct != null)
                        {
                            drainAndFill.FillProductNumber = fillProduct.Number;
                        }
                        listOfDrainFills.Add(drainAndFill);
                    }
                }
            }

            return listOfDrainFills;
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
            var drainFills = await _dBRepository.GetMultiple(x => x.ChecklistId == obj.ChecklistId);
            obj.UserId = _authServices.GetUserId();
            var userObj = await _userRepository.GetById(obj.UserId);
            if (userObj != null)
            {
                obj.CertificateNumber = userObj.CertificateNumber;
            }
            // Check if any drainFills have the same circleno as obj
            var found = false;
            foreach (var drainFill in drainFills)
            {
                if (drainFill.CircleNo == obj.CircleNo)
                {
                    // Update obj and set found flag to true
                    await _dBRepository.Update(obj);
                    found = true;
                    break; // No need to continue searching
                }
            }

            // If no matching circleno found, add obj to drainFills
            if (!found)
            {
                await _dBRepository.Add(obj);
            }
            await addHistory(obj);
            return obj;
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

        [HttpPost]
        [Route("generate_f_gas_report")]
        public async Task<List<FGasReportResultModel>> GetFGasReports(FGasReportsRequest request)
        {
            return await GetFGasReportView(request);
        }

        [HttpPost]
        [Route("generate_f_gas_excel_report")]
        public async Task<ActionResult<string>> GetFGasReportsExcel(FGasReportsRequest request)
        {
            var results = await GetFGasReportView(request);
            var lang = _authServices.GetSystemLang();
            return Path.GetFileName(await GenerateFGasReportExcel(results));
        }

        [HttpPost]
        [Route("generate_excel_report")]
        public async Task<ActionResult<string>> GenerateXlsxReport(DrainFillReportsRequest filter)
        {
            var results = await FilterDrainFillsForReport(filter);
            var lang = _authServices.GetSystemLang();

            return Path.GetFileName(await GenerateReportExcel(results));
        }

        [HttpPost]
        [Route("share_report")]
        public async Task<ActionResult<bool>> ShareReport(
            [FromServices] ISmtpMailboxServices smtpMailboxServices,
            [FromServices] IMailServices mailServices,
            DrainFillReportsShareModel shareReportModel)
        {
            List<AttachmentModel> attachments = new List<AttachmentModel>();
            var fileName = "Rapport_DrainFill_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm") + ".pdf";
            var fileTitle = $"{_configuration["SystemName"]} DrainFill Rapport";

            if (shareReportModel.FileSendType == 1 || shareReportModel.FileSendType == 3)//pdf only
            {
                string pdfFile = CommonHelper.GeneratePdf(_configuration, shareReportModel.Content, _authServices.GetDomain(), shareReportModel.IsLandscape, fileName, fileTitle);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(pdfFile);
                attachment.PhysicalPath = pdfFile;
                attachments.Add(attachment);
            }
            if (shareReportModel.FileSendType == 2 || shareReportModel.FileSendType == 3)//only xlsx
            {
                var results = await FilterDrainFillsForReport(shareReportModel);
                string xlsxFile = await GenerateReportExcel(results);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(xlsxFile);
                attachment.PhysicalPath = xlsxFile;
                attachments.Add(attachment);
            }

            var _smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();

            string body = string.Empty;
            string subject = $"{_configuration["SystemName"]} DrainFill rapport";
            await mailServices.SendMail(_smtpConfiguration, _smtpConfiguration.From, shareReportModel.To, null, null, subject, body, attachments);
            return true;
        }

        private async Task addHistory(DrainFill obj)
        {
            DrainFillHistory drainFillHistory = _mapper.Map<DrainFillHistory>(obj);
            drainFillHistory.DrainFillId = obj.Id;
            await _drainFillHistoryRepository.Add(drainFillHistory);
        }

        private async Task<IEnumerable<DrainFillReportsResult>> FilterDrainFillsForReport(DrainFillReportsRequest request)
        {
            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("@userId", (request.UserId != null && request.UserId > 0) ? request.UserId : 0);
            parameters.Add("@customerId", (request.CustomerId != null && request.CustomerId > 0) ? request.CustomerId : 0);
            parameters.Add("@drainFillType", (request.DrainFillType != null && request.DrainFillType > 0) ? request.DrainFillType : 0);

            parameters.Add("@dateFrom", request.FromDate);
            parameters.Add("@dateTill", request.TillDate);

            var productIds = string.Empty;
            if (request.ProductIds != null && request.ProductIds.Any())
            {
                productIds = JsonConvert.SerializeObject(request.ProductIds);
            }
            parameters.Add("@productIds", productIds);

            var equipmentIds = string.Empty;
            if (request.EquipmentIds != null && request.EquipmentIds.Any())
            {
                equipmentIds = JsonConvert.SerializeObject(request.EquipmentIds);
            }
            parameters.Add("@equipmentIds", equipmentIds);

            var results = await _dBProcedureRepository.GetDrainFillReport(parameters);

            return results;
        }

        private async Task<List<FGasReportResultModel>> GetFGasReportView(FGasReportsRequest request)
        {
            DynamicParameters parameters = new DynamicParameters();

            var customerIds = string.Empty;
            var buildingIds = string.Empty;
            var equipmentIds = string.Empty;

            if (request.CustomerIds != null && request.CustomerIds.Any())
            {
                customerIds = JsonConvert.SerializeObject(request.CustomerIds);
            }

            if (request.BuildingIds != null && request.BuildingIds.Any())
            {
                buildingIds = JsonConvert.SerializeObject(request.BuildingIds);
            }

            if (request.EquipmentIds != null && request.EquipmentIds.Any())
            {
                equipmentIds = JsonConvert.SerializeObject(request.EquipmentIds);
            }

            parameters.Add("@customerIds", customerIds);
            parameters.Add("@buildingIds", buildingIds);
            parameters.Add("@equipmentIds", equipmentIds);

            var results = await _dBProcedureRepository.GetFGasReportModel(parameters);

            var groupedResults = (request.CustomerIds != null && request.CustomerIds.Any())
                  ? results.GroupBy(x => (dynamic)new { x.Customer_Id, x.CustomerName })
                  : results.GroupBy(x => (dynamic)new { x.Building_Id, x.BuildingFullAddress });


            List<FGasReportResultModel> fGasReportResults = new List<FGasReportResultModel>();
            if (results != null && results.Count() > 0 && groupedResults != null && groupedResults.Count() > 0)
            {
                foreach (var grouping in groupedResults)
                {
                    var firstRecord = grouping.ToList().FirstOrDefault();
                    FGasReportResultModel fGasReport = new FGasReportResultModel();
                    if (request.CustomerIds != null && request.CustomerIds.Any())
                    {
                        fGasReport.Customer_Id = grouping.Key.Customer_Id;
                        fGasReport.Customer_Name = grouping.Key.CustomerName;
                        fGasReport.ContactName = string.Join(" ", new List<string>() { firstRecord.ContactFirstName, firstRecord.ContactLastName }.Where(x => !string.IsNullOrEmpty(x)).ToList());
                    }
                    else
                    {
                        fGasReport.Building_Id = grouping.Key.Building_Id;
                        fGasReport.BuildingFullAddress = grouping.Key.BuildingFullAddress;
                        if (firstRecord != null)
                        {
                            fGasReport.Customer_Name = firstRecord.BuildingMainCustomerName;
                            fGasReport.Customer_Id = firstRecord.BuildingMainCustomerId ?? 0;
                            fGasReport.ContactName = string.Join(" ", new List<string>() { firstRecord.BuildingMainContactFirstName, firstRecord.BuildingMainContactLastName }.Where(x => !string.IsNullOrEmpty(x)).ToList());
                        }
                    }
                    fGasReport.Results = new List<FGasReportModel>();
                    foreach (var item in grouping)
                    {
                        fGasReport.Results.Add(item);
                    }

                    fGasReportResults.Add(fGasReport);
                }
            }

            if (request.ShowDataForEmptyEquipment == true)
            {
                if (request.CustomerIds != null && request.CustomerIds.Any())
                {
                    int[] customerIdsWithData = fGasReportResults.Select(x => x.Customer_Id).ToArray();

                    List<Customer> customers = (List<Customer>)await _customersRepository.GetMultiple(x => request.CustomerIds.Contains(x.Id)); // Get all customers from request
                    foreach (var customer in customers)
                    {
                        if (!customerIdsWithData.Contains(customer.Id)) // Check if the customer have data
                        {
                            Contact contact = await _contactRepository.GetSingle(x => x.Customer_Id == customer.Id && x.IsMain == true);
                            FGasReportResultModel fGasReport = new FGasReportResultModel();
                            fGasReport.Customer_Id = customer.Id;
                            fGasReport.Customer_Name = customer.Name;
                            fGasReport.ContactName = contact != null ? string.Join(" ", new List<string>() { contact.FirstName, contact.LastName }.Where(x => !string.IsNullOrEmpty(x)).ToList()) : null;
                            fGasReport.Results = new List<FGasReportModel>();
                            fGasReportResults.Add(fGasReport);
                        }
                    }
                }
            }

            return fGasReportResults;
        }

        private async Task<string> GenerateReportExcel(IEnumerable<DrainFillReportsResult> records)
        {
            string reportName = "Rapport_DrainFill_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string filePath = tempDir + reportName;//
            FileInfo file = new FileInfo(filePath);

            var lang = _authServices.GetSystemLang();


            var translations = await _translationRepository.GetAll();

            var commonSetting = await _commonSettingRepository.GetSingle(x => x.Id > 0);
            var reportLogoUrl = string.Empty;
            if (commonSetting != null && !string.IsNullOrEmpty(commonSetting.Report_Logo))
            {
                reportLogoUrl = commonSetting.Report_Logo;
            }

            using (ExcelPackage package = new ExcelPackage(file))
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");
                int row = 0;

                if (!string.IsNullOrEmpty(reportLogoUrl))
                {
                    var imagePath = await CommonHelper.SaveImageFromUrl(reportLogoUrl, _authServices.GetDomain());
                    if (System.IO.File.Exists(imagePath))
                    {
                        var fileInfo = new FileInfo(imagePath);
                        Image img = Image.FromFile(imagePath);

                        decimal height = 100;
                        decimal width = (img.Width / img.Height) * height;
                        ExcelPicture pic = worksheet.Drawings.AddPicture("img", fileInfo);

                        pic.AdjustPositionAndSize();
                        pic.SetPosition(1, 1);
                        pic.SetSize((int)width, (int)height);
                        row = 5;
                    }
                }

                row++;
                var columnIndex = 0;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.drainfill.drainProduct", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;
               
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.checklist.drainedVolume", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                
                columnIndex = columnIndex + 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.drainfill.fillProduct", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                
                columnIndex = columnIndex + 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.checklist.refilledVolume", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                
                columnIndex = columnIndex + 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.drainfill.drainFillType", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex = columnIndex + 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.circleno", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex = columnIndex + 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.customer", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex = columnIndex + 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.equipment", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex = columnIndex + 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.date", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                
                columnIndex = columnIndex + 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.timer.user", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                var reuseDrainFillType = TranslationHelper.GetTextByTranslationKey("message.checklist.reuse", lang, translations);
                var retuenDrainFillType = TranslationHelper.GetTextByTranslationKey("message.checklist.return", lang, translations);

                foreach (var item in records)
                {
                    row++;
                    columnIndex = 0;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.DrainProduct_Name;

                    columnIndex = columnIndex + 1;
                    {
                        var value = Math.Round(item.DrainQty, 2, MidpointRounding.AwayFromZero);
                        if (value != 0)
                        {
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = value;
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                        }
                    }

                    columnIndex = columnIndex + 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.FillProduct_Name;

                    columnIndex = columnIndex + 1;
                    {
                        var value = Math.Round(item.FillQty, 2, MidpointRounding.AwayFromZero);
                        if (value != 0)
                        {
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = value;
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                        }
                    }

                    columnIndex = columnIndex + 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.DrainFillType == 1 ? reuseDrainFillType : item.DrainFillType == 2 ? retuenDrainFillType : string.Empty;

                    columnIndex = columnIndex + 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.CircleNo;

                    columnIndex = columnIndex + 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Equipment_CustomerName;

                    columnIndex = columnIndex + 1;
                    var equipmentInfoProps = new List<string>() { item.Equipment_Serial_Number, item.Equipment_Machine }.Where(x => !string.IsNullOrEmpty(x)).ToList();
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = string.Join(" - ", equipmentInfoProps);

                    columnIndex = columnIndex + 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = Convert.ToDateTime(item.DateOn).ToString("dd.MM.yyyy");
                    
                    columnIndex = columnIndex + 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.UserName;

                }

                row++;
                var sumCell = worksheet.Cells[$"A{row}:G{row}"];
                Color colFromHexForSum = ColorTranslator.FromHtml("#ffbac0");//#40e0d0
                sumCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                sumCell.Style.Fill.BackgroundColor.SetColor(colFromHexForSum);
                sumCell.Style.Font.Bold = true;

                worksheet.Cells[$"B{row}"].Value = records.Sum(x => x.DrainQty);
                worksheet.Cells[$"B{row}"].Style.Numberformat.Format = "# ###.00";

                worksheet.Cells[$"D{row}"].Value = records.Sum(x => x.FillQty);
                worksheet.Cells[$"D{row}"].Style.Numberformat.Format = "# ###.00";

                for (int i = 1; i <= columnIndex + 1; i++)
                {
                    worksheet.Column(i).AutoFit();
                }


                package.Save();
            }
            return filePath;
        }

        private async Task<string> GenerateFGasReportExcel(IEnumerable<FGasReportResultModel> records)
        {
            string reportName = "Rapport_Customer_Equipment" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string filePath = tempDir + reportName;//
            FileInfo file = new FileInfo(filePath);

            var lang = _authServices.GetSystemLang();


            var translations = await _translationRepository.GetAll();

            var commonSetting = await _commonSettingRepository.GetSingle(x => x.Id > 0);
            var reportLogoUrl = string.Empty;
            if (commonSetting != null && !string.IsNullOrEmpty(commonSetting.Report_Logo))
            {
                reportLogoUrl = commonSetting.Report_Logo;
            }

            using (ExcelPackage package = new ExcelPackage(file))
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");
                int row = 0;

                if (!string.IsNullOrEmpty(reportLogoUrl))
                {
                    var imagePath = await CommonHelper.SaveImageFromUrl(reportLogoUrl, _authServices.GetDomain());
                    if (System.IO.File.Exists(imagePath))
                    {
                        var fileInfo = new FileInfo(imagePath);
                        Image img = Image.FromFile(imagePath);

                        decimal height = 100;
                        decimal width = (img.Width / img.Height) * height;
                        ExcelPicture pic = worksheet.Drawings.AddPicture("img", fileInfo);

                        pic.AdjustPositionAndSize();
                        pic.SetPosition(1, 1);
                        pic.SetSize((int)width, (int)height);
                        row = 5;
                    }
                }
                foreach (var record in records)
                {
                    var columnIndex = 0;
                    row++;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.fgas.reportHeader", lang, translations);
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    row++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.fgas.anlegg", lang, translations);
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    row++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.fgas.anlegg", lang, translations);
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex = columnIndex + 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = record.Customer_Name;
                    row++;

                    columnIndex = 0;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.fgas.oppstillingssted", lang, translations);
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    row++;

                    columnIndex = 0;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.fgas.adresse", lang, translations);
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex = columnIndex + 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = (record?.Results != null && record.Results.Any()) ? record.Results[0].CustomerFullAddress ?? "" : "";
                    row++;

                    columnIndex = 0;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.fgas.anleggsoversikt", lang, translations);
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    row++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.fgas.anleggsnummer", lang, translations);
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex = columnIndex + 1;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.fgas.funksjon", lang, translations);
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                    columnIndex = columnIndex + 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.fgas.kuldemedium", lang, translations);
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                    columnIndex = columnIndex + 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.fgas.mengdekg", lang, translations);
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                    columnIndex = columnIndex + 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "GWP";
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                    columnIndex = columnIndex + 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.fgas.tCO2eq", lang, translations);
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                    columnIndex = columnIndex + 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.fgas.lds", lang, translations);
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                    columnIndex = columnIndex + 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.fgas.hls", lang, translations);
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    foreach (var item in record.Results)
                    {
                        row++;
                        columnIndex = 0;
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Equipment_Serial_Number;

                        //columnIndex = columnIndex + 1;
                        //{
                        //    var value = Math.Round(item.DrainQty, 2, MidpointRounding.AwayFromZero);
                        //    if (value != 0)
                        //    {
                        //        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = value;
                        //        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                        //    }
                        //}

                        columnIndex = columnIndex + 1;
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Equipment_Machine;

                        columnIndex = columnIndex + 1;
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Refrigerant_Name;

                        columnIndex = columnIndex + 1;
                        {
                            var refrigerantVolume = item.Refrigerant_Volume ?? 0.0m; // Use a default value of 0.0m if item.CO2 is null
                            var value = Math.Round(refrigerantVolume, 2, MidpointRounding.AwayFromZero);
                            if (value != 0)
                            {
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = value;
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                            }
                        }
                            columnIndex = columnIndex + 1;
                            {
                                var gwp = item.GWP ?? 0.0m; // Use a default value of 0.0m if item.CO2 is null
                                var value = Math.Round(gwp, 2, MidpointRounding.AwayFromZero);
                                if (value != 0)
                                {
                                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = value;
                                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                }
                            }
                            columnIndex = columnIndex + 1;
                            {
                                var co2Value = item.CO2 ?? 0.0m; // Use a default value of 0.0m if item.CO2 is null
                                var value = Math.Round(co2Value, 2, MidpointRounding.AwayFromZero);
                                if (value != 0)
                                {
                                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = value;
                                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                }
                            }
                            columnIndex = columnIndex + 1;
                            {
                                var lds = item.LDS ?? 0.0m; // Use a default value of 0.0m if item.CO2 is null
                                var value = Math.Round(lds, 2, MidpointRounding.AwayFromZero);
                                if (value != 0)
                                {
                                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = value;
                                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                }
                            }
                            columnIndex = columnIndex + 1;
                            {
                                var hls = item.HLS ?? 0.0m; // Use a default value of 0.0m if item.CO2 is null
                                var value = Math.Round(hls, 2, MidpointRounding.AwayFromZero);
                                if (value != 0)
                                {
                                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = value;
                                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                }
                            }

                        }
                        row++;
                        for (int i = 1; i <= columnIndex + 1; i++)
                        {
                            worksheet.Column(i).AutoFit();
                        }
                    }
                package.Save();
            }
            return filePath;
        }


    }
}