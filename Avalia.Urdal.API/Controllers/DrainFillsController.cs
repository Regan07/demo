using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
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
        private readonly IDBRepository<Product> _productRepository;
        private readonly IDBRepository<DrainFillHistory> _drainFillHistoryRepository;
        private readonly IDBRepository<Translation> _translationRepository;
        private readonly IDBRepository<CommonSetting> _commonSettingRepository;
        private readonly IDBRepository<OrderChecklist> _orderChecklistRepository;
        private readonly IDBRepository<EquipmentChecklist> _equipmentChecklistRepository;
        private readonly IDBRepository<Equipment> _equipmentRepository;
        private readonly IDBRepository<Order> _orderRepository;
        public DrainFillsController(
            IDBRepository<User> userRepository,
            IDBRepository<DrainFill> dBRepository,
            IDBRepository<Product> productRepository,
            IDBRepository<DrainFillHistory> drainFillHistoryRepository,
            IDBRepository<Translation> translationRepository,
            IDBRepository<CommonSetting> commonSettingRepository,
            IDBRepository<OrderChecklist> orderChecklistRepository,
            IDBRepository<EquipmentChecklist> equipmentChecklistRepository,
            IDBRepository<Equipment> equipmentRepository,
            IDBRepository<Order> orderRepository,
            IMapper mapper,
            IAuthServices authServices,
            IConfiguration configuration)
        {
            _dBRepository = dBRepository;
            _userRepository = userRepository;
            _userRepository = userRepository;
            _productRepository = productRepository;
            _translationRepository = translationRepository;
            _commonSettingRepository = commonSettingRepository;
            _drainFillHistoryRepository = drainFillHistoryRepository;
            _orderChecklistRepository = orderChecklistRepository;
            _equipmentChecklistRepository = equipmentChecklistRepository;
            _equipmentRepository = equipmentRepository;
            _orderRepository = orderRepository;
            _mapper = mapper;
            _authServices = authServices;
            _configuration = configuration;
        }

        [HttpGet]
        [Route("get_by_checklist/{checklist_id}/{moduleId}")]
        public async Task<ActionResult<DrainFill>> GetByChecklist(int checklist_id, int moduleId)
        {
            return await _dBRepository.GetSingle(x => x.ChecklistId == checklist_id && x.ModuleId == moduleId);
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
            var users = await _userRepository.GetAllWithProjection<DTO_UserSimplifiedModel>();

            var checklists = await equipmentChecklistsRepository.GetMultiple(x => x.Equipment_Id == equipment_id);
            var checklistIds = checklists.Select(x => x.Id).ToList();
            if (checklistIds != null)
            {
                var drainFills = await _dBRepository.GetMultiple(x => checklistIds.Contains(x.ChecklistId) && x.ModuleId == (int)ModuleIdConstants.EQUIPMENT);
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

        [HttpPost("with_product_numbers")]
        public async Task<ActionResult<List<DrainFillViewModel>>> GetWithProductNumbers(
            [FromServices] IDBRepository<Product> productsRepository,
            List<int> ids)
        {
            List<DrainFillViewModel> listOfDrainFills = new List<DrainFillViewModel>();
            if (ids != null && ids.Count > 0)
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
            var existingObj = await _dBRepository.GetSingle(x => x.ChecklistId == obj.ChecklistId);
            obj.UserId = _authServices.GetUserId();
            var userObj = await _userRepository.GetById(obj.UserId);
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
            DrainFillReportsShareModel shareReportModel)
        {
            List<AttachmentModel> attachments = new List<AttachmentModel>();

            if (shareReportModel.FileSendType == 1)//pdf only
            {
                string pdfFile = GeneratePdf(shareReportModel.Content, shareReportModel.IsLandscape);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(pdfFile);
                attachment.PhysicalPath = pdfFile;
                attachments.Add(attachment);
            }
            else if (shareReportModel.FileSendType == 2)//only xlsx
            {
                var results = await FilterDrainFillsForReport(shareReportModel);
                string xlsxFile = await GenerateReportExcel(results);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(xlsxFile);
                attachment.PhysicalPath = xlsxFile;
                attachments.Add(attachment);
            }
            else if (shareReportModel.FileSendType == 3)//both
            {
                string pdfFile = GeneratePdf(shareReportModel.Content, shareReportModel.IsLandscape);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(pdfFile);
                attachment.PhysicalPath = pdfFile;
                attachments.Add(attachment);
                var results = await FilterDrainFillsForReport(shareReportModel);
                string xlsxFile = await GenerateReportExcel(results);
                AttachmentModel attachment2 = new AttachmentModel();
                attachment2.OriginalFileName = Path.GetFileName(xlsxFile);
                attachment2.PhysicalPath = xlsxFile;
                attachments.Add(attachment2);
            }
            var _smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();

            string body = string.Empty;
            string subject = $"{_configuration["SystemName"]} DrainFill rapport";
            MailSender.SendMail(_smtpConfiguration, _smtpConfiguration.From, shareReportModel.To, null, null, subject, body, attachments);
            return true;
        }

        private string GeneratePdf(string content, bool isLandscape, string fileName = null, bool canDecode = true)
        {
            isLandscape = true;
            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + "Rapport_DrainFill_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm") + ".pdf";
            if (!string.IsNullOrEmpty(fileName))
            {
                filePath = Path.Combine(tempDir, fileName);
            }
            string htmlContent = string.Empty;
            if (canDecode)
            {
                htmlContent = CommonHelper.Base64Decode(content);
            }
            else
            {
                htmlContent = content;
            }


            var settings = new PdfConversionSettings
            {
                Title = $"{_configuration["SystemName"]} Rapport",
                Content = htmlContent,
                OutputPath = filePath,
                PdfToolPath = _configuration["WkHtmlExePath"]
            };
            if (isLandscape)
            {
                settings.Orientation = PdfPageOrientation.Landscape;
            }
            PdfConvert.Convert(settings);

            return filePath;
        }

        private async Task addHistory(DrainFill obj)
        {
            DrainFillHistory drainFillHistory = _mapper.Map<DrainFillHistory>(obj);
            drainFillHistory.DrainFillId = obj.Id;
            await _drainFillHistoryRepository.Add(drainFillHistory);
        }

        private async Task<List<DrainFillReportsResult>> FilterDrainFillsForReport(DrainFillReportsRequest request)
        {
            var alldrainFills = await _dBRepository.GetMultiple(x => x.DrainProductId > 0 || x.FillProductId > 0);
            if (request.UserId != null && request.UserId > 0)
            {
                alldrainFills = alldrainFills.Where(x => x.UserId == request.UserId);
            }

            if (request.CustomerId != null)
            {
                List<DrainFill> customerDrainAndFill = new List<DrainFill>();
                var allEquipmentChecklist = await _equipmentChecklistRepository.GetAll();
                var allEquipments = await _equipmentRepository.GetAllWithProjection<DTO_EquipmentSimplifiedModelWitOnlyCustomerId>();

                var allOrdersChecklist = await _orderChecklistRepository.GetAll();
                var allOrders = await _orderRepository.GetAllWithProjection<DTO_OrderSimplifiedModel>();

                for (int i = 0; i < alldrainFills.Count(); i++)
                {
                    var drainObj = alldrainFills.ElementAt(i);
                    // if it is found on Equipment!
                    if (drainObj.ModuleId == (int)ModuleIdConstants.EQUIPMENT)
                    {
                        var checklistObj = allEquipmentChecklist.FirstOrDefault(x => x.Id == drainObj.ChecklistId);
                        if (checklistObj != null)
                        {
                            var equipmentObj = allEquipments.FirstOrDefault(x => x.Id == checklistObj.Equipment_Id);
                            if (equipmentObj != null && equipmentObj.Customer_Id == request.CustomerId)
                            {
                                customerDrainAndFill.Add(drainObj);
                            }
                        }
                    }

                    // if it is found on Order!
                    if (drainObj.ModuleId == (int)ModuleIdConstants.ORDER)
                    {
                        var checklistObj = allOrdersChecklist.FirstOrDefault(x => x.Id == drainObj.ChecklistId);
                        if (checklistObj != null)
                        {
                            var orderObj = allOrders.FirstOrDefault(x => x.Id == checklistObj.Order_Id);
                            if (orderObj != null && orderObj.CustomerId == request.CustomerId)
                            {
                                customerDrainAndFill.Add(drainObj);
                            }
                        }
                    }
                }
                alldrainFills = customerDrainAndFill;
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

            var allUsers = await _userRepository.GetAllWithProjection<DTO_UserSimplifiedModel>();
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

        private async Task<string> GenerateReportExcel(List<DrainFillReportsResult> records)
        {
            string reportName = "Rapport_DrainFill_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            string tempDir = CommonHelper.GetTempFolderPath();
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
                    var imagePath = await CommonHelper.SaveImageFromUrl(reportLogoUrl);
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


    }
}