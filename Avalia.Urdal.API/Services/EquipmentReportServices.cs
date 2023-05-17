using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class EquipmentReportServices : IEquipmentReportServices
    {
        private readonly IConfiguration _configuration;
        private readonly IAuthServices _authServices;
        private readonly IDBRepository<Equipment> _equipmentRepository;
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<Building> _buildingRepository;
        private readonly IDBRepository<Order> _orderRepository;
        private readonly IDBRepository<OrderEquipment> _orderEquipmentRepository;
        private readonly IDBRepository<User> _userRepository;
        private readonly IDBRepository<EquipmentPart> _equipmentPartsRepository;
        private readonly IDBRepository<EquipmentCategory> _equipmentCategoriesRepository;
        private readonly IDBRepository<EquipmentModel> _equipmentModelRepository;
        private readonly IDBRepository<EquipmentStatusList> _equipmentStatusRepository;
        private readonly IDBRepository<EquipmentType> _equipmentTypeRepository;
        private readonly IDBRepository<EquipmentFabricate> _equipmentFabricateRepository;
        private readonly IDBRepository<SystemConfiguration> _systemConfgiurationRepo;
        private readonly IDBRepository<Translation> _translationRepository;
        private readonly IDBRepository<Refrigerant> _refrigerantRepository;

        public EquipmentReportServices(
            IConfiguration configuration,
            IAuthServices authServices,
            IDBRepository<Equipment> equipmentRepository,
            IDBRepository<Customer> customerRepository,
            IDBRepository<Building> buildingRepository,
            IDBRepository<Order> orderRepository,
            IDBRepository<OrderEquipment> orderEquipmentRepository,
            IDBRepository<User> userRepository,
            IDBRepository<EquipmentPart> equipmentPartsRepository,
            IDBRepository<Refrigerant> refrigerantRepository,
            IDBRepository<EquipmentCategory> equipmentCategoriesRepository,
            IDBRepository<EquipmentModel> equipmentModelRepository,
            IDBRepository<EquipmentStatusList> equipmentStatusRepository,
            IDBRepository<EquipmentType> equipmentTypeRepository,
            IDBRepository<EquipmentFabricate> equipmentFabricateRepository,
            IDBRepository<SystemConfiguration> systemConfgiurationRepo,
            IDBRepository<Translation> translationRepository)
        {
            _authServices = authServices;
            _configuration = configuration;
            _equipmentRepository = equipmentRepository;
            _customerRepository = customerRepository;
            _buildingRepository = buildingRepository;
            _orderRepository = orderRepository;
            _orderEquipmentRepository = orderEquipmentRepository;
            _userRepository = userRepository;
            _equipmentPartsRepository = equipmentPartsRepository;
            _equipmentCategoriesRepository = equipmentCategoriesRepository;
            _equipmentModelRepository = equipmentModelRepository;
            _equipmentStatusRepository = equipmentStatusRepository;
            _equipmentTypeRepository = equipmentTypeRepository;
            _equipmentFabricateRepository = equipmentFabricateRepository;
            _systemConfgiurationRepo = systemConfgiurationRepo;
            _translationRepository = translationRepository;
            _refrigerantRepository = refrigerantRepository;
        }

        public async Task<List<EquipmentOverAllReportResult>> GetEquipmentOverAllReports(EquipmentOverAllReportFilter filter)
        {
            List<EquipmentOverAllReportResult> equipmentOverAllReportResults = new List<EquipmentOverAllReportResult>();
            var allEquipments = await _equipmentRepository.GetAll();
            var allOrders = await _orderRepository.GetAll();
            var allBuildings = await _buildingRepository.GetAll();
            var allCustomers = await _customerRepository.GetAll();
            var allOrderEquipments = await _orderEquipmentRepository.GetAll();
            var allUsers = await _userRepository.GetAll();
            if (filter != null)
            {
                if (filter.Customer_Id != 0)
                {
                    allOrders = allOrders.Where(x => x.CustomerId == filter.Customer_Id).ToList();
                    allEquipments = allEquipments.Where(x => x.Customer_Id != null && x.Customer_Id == filter.Customer_Id).ToList();
                }

                if (filter.Building_Id != 0)
                {
                    allEquipments = allEquipments.Where(x => x.Building_Id != null && x.Building_Id == filter.Building_Id).ToList();
                }

                if (filter.Show_Not_Planned != null && (bool)filter.Show_Not_Planned)
                {
                    allOrders = allOrders.Where(x => x.StartDate == null).ToList();
                }
                else
                {
                    if (filter.Start != null)
                    {
                        allOrders = allOrders.Where(x => x.StartDate >= filter.Start).ToList();
                    }

                    if (filter.End != null)
                    {
                        allOrders = allOrders.Where(x => x.StartDate <= filter.End).ToList();
                    }
                }

            }

            foreach (var item in allEquipments)
            {
                EquipmentOverAllReportResult reportResult = new EquipmentOverAllReportResult();
                reportResult.Equipment = item;
                var buildingObj = allBuildings.FirstOrDefault(x => x.Id == item.Building_Id);
                if (buildingObj != null)
                {
                    reportResult.Building_Name = $"{buildingObj.Short_Name}, {buildingObj.Address}";
                }
                var customerObj = allCustomers.FirstOrDefault(x => x.Id == item.Customer_Id);
                if (customerObj != null)
                {
                    reportResult.Customer_Name = customerObj.Name;
                }
                var currentEquipmentOrderIds = allOrderEquipments.Where(x => x.Equipment_Id == item.Id).Select(x => x.Order_Id);
                var orderObjs = allOrders.Where(x => currentEquipmentOrderIds.Contains(x.Id)).OrderByDescending(x => x.StartDate);
                if (orderObjs != null && orderObjs.Count() > 0)
                {
                    var orderObj = orderObjs.FirstOrDefault();
                    reportResult.Order_Name = orderObj.Number != null ? orderObj.Number.ToString() : string.Empty;

                    reportResult.OrderId = orderObj.Id;
                    reportResult.Status = orderObj.Status ?? 0;
                    reportResult.Responsible_Id = orderObj.Responsible_Id;
                    reportResult.SharePoint_Id = orderObj.SharePoint_Id;
                    reportResult.ProjectLead_Id = orderObj.ProjectLead_Id;
                    reportResult.Participant = orderObj.Participant;

                    reportResult.Last_Service_Date = orderObj.StartDate;

                    string technicians = string.Empty;
                    if (orderObj.Responsible_Id != null)
                    {
                        var responsibleObj = allUsers.FirstOrDefault(x => x.Id == orderObj.Responsible_Id);
                        if (responsibleObj != null)
                        {
                            if (!string.IsNullOrEmpty(responsibleObj.Initial))
                            {
                                technicians = responsibleObj.Initial;
                            }
                            else
                            {
                                technicians = CommonHelper.GetInitialFromName(responsibleObj.Name);
                            }
                        }
                    }

                    if (!string.IsNullOrEmpty(orderObj.Participant))
                    {
                        string initial = string.Empty;
                        var participants = JsonConvert.DeserializeObject<List<int>>(orderObj.Participant);
                        if (participants != null && participants.Count > 0)
                        {
                            var participantObj = allUsers.FirstOrDefault(x => x.Id == participants[0]);
                            if (participantObj != null)
                            {
                                if (!string.IsNullOrEmpty(participantObj.Initial))
                                {
                                    initial = participantObj.Initial;
                                }
                                else
                                {
                                    initial = CommonHelper.GetInitialFromName(participantObj.Name);
                                }

                                if (!string.IsNullOrEmpty(technicians))
                                {
                                    technicians = technicians + " " + initial;
                                }
                                else
                                {
                                    technicians = initial;
                                }
                            }
                        }
                    }
                    reportResult.Technicians = technicians;

                    equipmentOverAllReportResults.Add(reportResult);
                }

            }
            return equipmentOverAllReportResults;
        }

        public async Task<string> GenerateEquipmentWithBarcodeExcel(MultipleIntIds ids)
        {
            var allEquipments = await _equipmentRepository.GetAll();
            if (ids != null && ids.ids != null && ids.ids.Count > 0)
            {
                allEquipments = allEquipments.Where(x => ids.ids.Contains(x.Id));
            }

            var allModels = await _equipmentModelRepository.GetAll();
            var allFabricates = await _equipmentFabricateRepository.GetAll();
            return await Task.Run(() =>
            {
                var domain = _authServices.GetDomain();
                string tempDir = CommonHelper.GetTempFolderPath();
                string filePath = tempDir + "Equipments_Barcode_Report" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
                FileInfo file = new FileInfo(filePath);
                using (ExcelPackage package = new ExcelPackage(file))
                {
                    // add a new worksheet to the empty workbook
                    ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");

                    int row = 0;

                    //Headers
                    row++;
                    worksheet.Cells[$"A{row}"].Value = "Anleggsnr";
                    worksheet.Cells[$"A{row}"].Style.Font.Bold = true;

                    worksheet.Cells[$"B{row}"].Value = "Strekkode";
                    worksheet.Cells[$"B{row}"].Style.Font.Bold = true;

                    worksheet.Cells[$"C{row}"].Value = "Navn";
                    worksheet.Cells[$"C{row}"].Style.Font.Bold = true;

                    worksheet.Cells[$"D{row}"].Value = "Fabrikat";
                    worksheet.Cells[$"D{row}"].Style.Font.Bold = true;

                    worksheet.Cells[$"E{row}"].Value = "Modell";
                    worksheet.Cells[$"E{row}"].Style.Font.Bold = true;

                    worksheet.Cells[$"F{row}"].Value = "Url";
                    worksheet.Cells[$"F{row}"].Style.Font.Bold = true;

                    foreach (var item in allEquipments)
                    {

                        row++;
                        worksheet.Cells[$"A{row}"].Value = item.Number;
                        worksheet.Cells[$"A{row}"].AutoFitColumns();

                        worksheet.Cells[$"B{row}"].Value = item.Barcode;
                        worksheet.Cells[$"B{row}"].AutoFitColumns();

                        worksheet.Cells[$"C{row}"].Value = item.Machine;
                        worksheet.Cells[$"C{row}"].AutoFitColumns();

                        if (item.Fabricate_Id != null && item.Fabricate_Id > 0)
                        {
                            worksheet.Cells[$"D{row}"].Value = allFabricates.FirstOrDefault(x => x.Id == item.Fabricate_Id)?.Name;
                            worksheet.Cells[$"D{row}"].AutoFitColumns();
                        }

                        if (item.Model_Id != null && item.Model_Id > 0)
                        {
                            worksheet.Cells[$"E{row}"].Value = allModels.FirstOrDefault(x => x.Id == item.Model_Id)?.Name;
                            worksheet.Cells[$"E{row}"].AutoFitColumns();
                        }

                        worksheet.Cells[$"F{row}"].Value = $"{_configuration["PwaUrl"]}{domain}/equipment/{item.Barcode}";
                        worksheet.Cells[$"F{row}"].AutoFitColumns();

                    }

                    for (int i = 1; i < 6; i++)
                    {
                        worksheet.Column(i).AutoFit();
                    }
                    package.Save(); //Save the workbook.
                }
                return filePath;
            }
            );
        }

        public async Task<string> GenerateOverallReportExcel(List<EquipmentOverAllReportResult> records)
        {
            return await Task.Run(() =>
            {
                string tempDir = CommonHelper.GetTempFolderPath();
                string filePath = tempDir + "Rapport_Anleggsoversikt_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
                FileInfo file = new FileInfo(filePath);
                using (ExcelPackage package = new ExcelPackage(file))
                {
                    // add a new worksheet to the empty workbook
                    ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");

                    int row = 0;

                    //Headers
                    row++;
                    worksheet.Cells[$"A{row}"].Value = "Anleggsnr";
                    worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"B{row}"].Value = "Serienummer";
                    worksheet.Cells[$"B{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"C{row}"].Value = "Strekkode";
                    worksheet.Cells[$"C{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"D{row}"].Value = "Utstyrsmaskin";
                    worksheet.Cells[$"D{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"E{row}"].Value = "Kundenavn";
                    worksheet.Cells[$"E{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"F{row}"].Value = "Bygning";
                    worksheet.Cells[$"F{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"G{row}"].Value = "Ordre Nr.";
                    worksheet.Cells[$"G{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"H{row}"].Value = "Siste servicedato";
                    worksheet.Cells[$"H{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"I{row}"].Value = "Teknikere";
                    worksheet.Cells[$"I{row}"].Style.Font.Bold = true;

                    foreach (var item in records)
                    {

                        row++;
                        worksheet.Cells[$"A{row}"].Value = item.Equipment.Number;
                        worksheet.Cells[$"A{row}"].AutoFitColumns();
                        worksheet.Cells[$"B{row}"].Value = item.Equipment.Serial_Number;
                        worksheet.Cells[$"B{row}"].AutoFitColumns();
                        worksheet.Cells[$"C{row}"].Value = item.Equipment.Barcode;
                        worksheet.Cells[$"C{row}"].AutoFitColumns();

                        worksheet.Cells[$"D{row}"].Value = item.Equipment.Machine;
                        worksheet.Cells[$"D{row}"].AutoFitColumns();
                        //Date
                        worksheet.Cells[$"E{row}"].Value = item.Customer_Name;
                        worksheet.Cells[$"E{row}"].AutoFitColumns();
                        //Amount 
                        worksheet.Cells[$"F{row}"].Value = item.Building_Name;
                        worksheet.Cells[$"F{row}"].AutoFitColumns();
                        //Faktura 
                        worksheet.Cells[$"G{row}"].Value = item.Order_Name;
                        worksheet.Cells[$"G{row}"].AutoFitColumns();
                        //Break
                        worksheet.Cells[$"H{row}"].Value = item.Last_Service_Date != null ? item.Last_Service_Date.Value.ToString("dd.MM.yyyy") : string.Empty;
                        worksheet.Cells[$"H{row}"].AutoFitColumns();

                        worksheet.Cells[$"I{row}"].Value = item.Technicians;
                        worksheet.Cells[$"I{row}"].AutoFitColumns();
                    }
                    package.Save(); //Save the workbook.
                }
                return filePath;
            }
            );
        }

        public async Task<List<EquipmentSerialReportResult>> GetSerialNumberReportData(EquipmentSerialReportFilter filter)
        {
            List<EquipmentSerialReportResult> results = new List<EquipmentSerialReportResult>();
            var equipments = await _equipmentRepository.GetAll();
            var allEquipmentParts = await _equipmentPartsRepository.GetAll();
            var allCustomers = await _customerRepository.GetAll();
            var allFabricates = await _equipmentFabricateRepository.GetAll();

            if (filter != null)
            {
                if (filter.Fabricates != null && filter.Fabricates.Count > 0)
                {
                    equipments = equipments.Where(x => x.Fabricate_Id != null && filter.Fabricates.Contains(x.Fabricate_Id ?? 0)).ToList();
                }

                if (filter.Start != null)
                {
                    equipments = equipments.Where(x => x.Install_Date != null && x.Install_Date.Value.Date >= filter.Start.Value.Date).ToList();
                }

                if (filter.End != null)
                {
                    equipments = equipments.Where(x => x.Install_Date != null && x.Install_Date.Value.Date <= filter.End.Value.Date).ToList();
                }

                if (!string.IsNullOrEmpty(filter.Model))
                {
                    allEquipmentParts = allEquipmentParts.Where(x => x.Model != null && x.Model == filter.Model).ToList();
                }

                if (!string.IsNullOrEmpty(filter.Type))
                {
                    allEquipmentParts = allEquipmentParts.Where(x => x.Model != null && x.Type == filter.Type).ToList();
                }
            }
            foreach (var equipment in equipments)
            {
                var equipmentParts = allEquipmentParts.Where(x => x.EquipmentId == equipment.Id);
                if (equipmentParts != null && equipmentParts.Count() > 0)
                {
                    foreach (var item in equipmentParts)
                    {
                        EquipmentSerialReportResult equipmentSerialReportResult = new EquipmentSerialReportResult();
                        equipmentSerialReportResult.Type = item.Type;
                        equipmentSerialReportResult.Model = item.Model;
                        equipmentSerialReportResult.Description = item.Description;
                        equipmentSerialReportResult.SerialNumber = item.SerialNumber;
                        equipmentSerialReportResult.Year = item.Year;
                        equipmentSerialReportResult.Number = equipment.Number;
                        equipmentSerialReportResult.Machine = equipment.Machine;

                        var customerObj = allCustomers.FirstOrDefault(x => x.Id == equipment.Customer_Id);
                        if (customerObj != null)
                        {
                            equipmentSerialReportResult.CustomerName = customerObj.Name;
                        }

                        var fabricateObj = allFabricates.FirstOrDefault(x => x.Id == equipment.Fabricate_Id);
                        if (fabricateObj != null)
                        {
                            equipmentSerialReportResult.FabricateName = fabricateObj.Name;
                        }

                        equipmentSerialReportResult.Install_Date = equipment.Install_Date;
                        results.Add(equipmentSerialReportResult);
                    }
                }
            }
            return results;
        }


        public async Task<List<EquipmentStatusReportResult>> GetStatusReport(EquipmentStatusReportFilter filter)
        {
            List<EquipmentStatusReportResult> results = new List<EquipmentStatusReportResult>();
            var orderEquipments = await _orderEquipmentRepository.GetMultiple(x => x.Order_Id == filter.OrderId);
            if (orderEquipments != null && orderEquipments.Count() > 0)
            {
                var orderEquipmentIds = orderEquipments.Select(x => x.Equipment_Id).ToList();
                var equipments = await _equipmentRepository.GetMultiple(x => orderEquipmentIds.Contains(x.Id));

                if (equipments != null && equipments.Count() > 0)
                {
                    var allFabricates = await _equipmentFabricateRepository.GetAll();
                    var allModels = await _equipmentModelRepository.GetAll();
                    var allCategories = await _equipmentCategoriesRepository.GetAll();
                    var allTypes = await _equipmentTypeRepository.GetAll();
                    var allStatus = await _equipmentStatusRepository.GetAll();

                    foreach (var orderEquipment in orderEquipments)
                    {
                        var equipmentObj = equipments.FirstOrDefault(x => x.Id == orderEquipment.Equipment_Id);
                        if (equipmentObj != null)
                        {
                            var obj = new EquipmentStatusReportResult();
                            obj.Id = equipmentObj.Id;
                            obj.SerialNumber = equipmentObj.Serial_Number;
                            obj.Year = equipmentObj.Year;
                            obj.StatusId = orderEquipment.StatusId;
                            if (obj.StatusId != null && obj.StatusId > 0)
                            {
                                obj.StatusName = allStatus.FirstOrDefault(x => x.Id == obj.StatusId)?.Name;
                            }
                            obj.FabricateId = equipmentObj.Fabricate_Id;
                            if (obj.FabricateId != null && obj.FabricateId > 0)
                            {
                                obj.FabricateName = allFabricates.FirstOrDefault(x => x.Id == obj.FabricateId)?.Name;
                            }
                            obj.CategoryId = equipmentObj.CategoryId;
                            if (obj.CategoryId != null && obj.CategoryId > 0)
                            {
                                obj.CategoryName = allCategories.FirstOrDefault(x => x.Id == obj.CategoryId)?.Name;
                            }
                            obj.ModelId = equipmentObj.Model_Id;
                            if (obj.ModelId != null && obj.ModelId > 0)
                            {
                                obj.ModelName = allModels.FirstOrDefault(x => x.Id == obj.ModelId)?.Name;
                            }
                            obj.TypeId = equipmentObj.Type_Id;
                            if (obj.TypeId != null && obj.TypeId > 0)
                            {
                                obj.TypeName = allTypes.FirstOrDefault(x => x.Id == obj.TypeId)?.Name;
                            }
                            obj.Location = equipmentObj.Location;

                            results.Add(obj);
                        }
                    }
                }

            }

            return results;
        }

        public async Task<string> CreateSerialNumberReport(EquipmentSerialReportFilter filter)
        {
            var records = await GetSerialNumberReportData(filter);
            return await Task.Run(() =>

            {
                string tempDir = CommonHelper.GetTempFolderPath();
                string filePath = tempDir + "Rapport_Anlegg_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
                FileInfo file = new FileInfo(filePath);
                using (ExcelPackage package = new ExcelPackage(file))
                {
                    // add a new worksheet to the empty workbook
                    ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");

                    int row = 0;

                    //Headers
                    row++;
                    worksheet.Cells[$"A{row}"].Value = "Type";
                    worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"B{row}"].Value = "Modell";
                    worksheet.Cells[$"B{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"C{row}"].Value = "Modell Detalj";
                    worksheet.Cells[$"C{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"D{row}"].Value = "Serienummer";
                    worksheet.Cells[$"D{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"E{row}"].Value = " År";
                    worksheet.Cells[$"E{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"F{row}"].Value = "Anleggsnr";
                    worksheet.Cells[$"F{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"G{row}"].Value = "Anleggsnavn";
                    worksheet.Cells[$"G{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"H{row}"].Value = "Kunde";
                    worksheet.Cells[$"H{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"I{row}"].Value = "Produsent";
                    worksheet.Cells[$"I{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"J{row}"].Value = "Installert";
                    worksheet.Cells[$"J{row}"].Style.Font.Bold = true;

                    foreach (var item in records)
                    {
                        row++;
                        worksheet.Cells[$"A{row}"].Value = item.Type;
                        worksheet.Cells[$"B{row}"].Value = item.Model;
                        worksheet.Cells[$"C{row}"].Value = item.Description;
                        worksheet.Cells[$"D{row}"].Value = item.SerialNumber;
                        worksheet.Cells[$"E{row}"].Value = item.Year;
                        worksheet.Cells[$"F{row}"].Value = item.Number;
                        worksheet.Cells[$"G{row}"].Value = item.Machine;

                        if (item.CustomerName != null)
                        {
                            worksheet.Cells[$"H{row}"].Value = item.CustomerName;
                        }

                        if (item.FabricateName != null)
                        {
                            worksheet.Cells[$"I{row}"].Value = item.FabricateName;
                        }

                        if (item.Install_Date != null)
                        {
                            worksheet.Cells[$"J{row}"].Value = item.Install_Date.Value.ToString("dd.MM.yyyy");
                        }
                    }

                    package.Save(); //Save the workbook.
                }
                return filePath;
            }
            );
        }

        public async Task<string> CreateStatusExcelReport(EquipmentStatusReportFilter filter)
        {
            var records = await GetStatusReport(filter);
            return await Task.Run(() =>

            {
                string tempDir = CommonHelper.GetTempFolderPath();
                string filePath = tempDir + "Rapport_Anlegg_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
                FileInfo file = new FileInfo(filePath);
                using (ExcelPackage package = new ExcelPackage(file))
                {
                    // add a new worksheet to the empty workbook
                    ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");

                    int row = 0;

                    //Headers
                    row++;
                    worksheet.Cells[$"A{row}"].Value = "Status";
                    worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"B{row}"].Value = "Serienummer";
                    worksheet.Cells[$"B{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"C{row}"].Value = " År";
                    worksheet.Cells[$"C{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"D{row}"].Value = "Fabrikat";
                    worksheet.Cells[$"D{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"E{row}"].Value = "Type";
                    worksheet.Cells[$"E{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"F{row}"].Value = "Category";
                    worksheet.Cells[$"F{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"G{row}"].Value = "Modell";
                    worksheet.Cells[$"G{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"H{row}"].Value = "Lokajon";
                    worksheet.Cells[$"H{row}"].Style.Font.Bold = true;

                    foreach (var item in records)
                    {
                        row++;
                        worksheet.Cells[$"A{row}"].Value = item.StatusName;
                        worksheet.Cells[$"B{row}"].Value = item.SerialNumber;
                        worksheet.Cells[$"C{row}"].Value = item.Year;
                        worksheet.Cells[$"D{row}"].Value = item.FabricateName;
                        worksheet.Cells[$"E{row}"].Value = item.TypeName;
                        worksheet.Cells[$"F{row}"].Value = item.CategoryName;
                        worksheet.Cells[$"G{row}"].Value = item.ModelName;
                        worksheet.Cells[$"H{row}"].Value = item.Location;
                    }

                    for (int i = 1; i <= 8; i++)
                    {
                        worksheet.Column(i).Width = 20;
                    }

                    package.Save(); //Save the workbook.
                }
                return filePath;
            }
            );
        }

        public async Task ImportEquipments(string filePath)
        {
            var systemConfig = await _systemConfgiurationRepo.GetSingle(x => x.Id != 0);
            bool equipmenntAsMachine = systemConfig != null && systemConfig.Equipment_As_Machine == true ? true : false;
            var equipments = await ExtractDataFromXlsx(filePath, equipmenntAsMachine);
            await importEquipments(equipments, equipmenntAsMachine);
        }
        private async Task<List<Equipment>> ExtractDataFromXlsx(string filePath, bool equipmenntAsMachine)
        {

            List<Equipment> models = new List<Equipment>();
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                var workSheet = package.Workbook.Worksheets[0];
                var cells = workSheet.Cells;
                bool read = true;
                int row = 1;//start from the 2nd row

                var allCustomers = await _customerRepository.GetAll();
                var allEquipments = await _equipmentRepository.GetAll();
                var allEquipmentTypes = await _equipmentTypeRepository.GetAll();
                var allEquipmentFabricates = await _equipmentFabricateRepository.GetAll();
                var allEquipmentModels = await _equipmentModelRepository.GetAll();
                var allRefrigerants = await _refrigerantRepository.GetAll();
                var allEquipmentCategories = await _equipmentCategoriesRepository.GetAll();

                while (read)
                {
                    row++;
                    var columnIndex = 0;
                    Equipment model = new Equipment();
                    {
                        // Id
                        var value = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        int parsedValue = 0;
                        if (int.TryParse(value, out parsedValue))
                        {
                            model.Id = parsedValue;
                        }
                        columnIndex++;
                    }
                    {
                        // Name
                        var customerName = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        if (!string.IsNullOrEmpty(customerName))
                        {
                            var customerObj = allCustomers.FirstOrDefault(x => x.Name.ToLower() == customerName.ToLower());
                            if (customerObj != null)
                            {
                                model.Customer_Id = customerObj.Id;
                            }
                        }
                        columnIndex++;
                    }
                    {
                        // Number
                        model.Number = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        columnIndex++;
                    }
                    {
                        // Machine
                        model.Machine = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        columnIndex++;
                    }
                    {
                        // Type
                        var typeName = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        if (!string.IsNullOrEmpty(typeName))
                        {
                            var typeObj = allEquipmentTypes.FirstOrDefault(x => x.Name.ToLower() == typeName.ToLower());
                            if (typeObj != null)
                            {
                                model.Type_Id = typeObj.Id;
                            }
                        }
                        columnIndex++;
                    }
                    {
                        // Fabricate_Id
                        var fabricateName = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        if (!string.IsNullOrEmpty(fabricateName))
                        {
                            var fabricateObj = allEquipmentFabricates.FirstOrDefault(x => x.Name.ToLower() == fabricateName.ToLower());
                            if (fabricateObj != null)
                            {
                                model.Fabricate_Id = fabricateObj.Id;
                            }
                        }
                        columnIndex++;
                    }
                    {
                        // Model_Id
                        var modelName = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        if (!string.IsNullOrEmpty(modelName))
                        {
                            var modelObj = allEquipmentModels.FirstOrDefault(x => x.Name.ToLower() == modelName.ToLower());
                            if (modelObj != null)
                            {
                                model.Model_Id = modelObj.Id;
                            }
                        }
                        columnIndex++;
                    }
                    {
                        // Serial_Number
                        model.Serial_Number = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        columnIndex++;
                    }
                    {
                        // Barcode
                        model.Barcode = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        columnIndex++;
                    }
                    {
                        // ServiceInterval
                        var value = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        int parsedValue = 0;
                        if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out parsedValue))
                        {
                        }
                        model.ServiceInterval = parsedValue;
                        columnIndex++;
                    }
                    {
                        // IsActive
                        var value = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        bool parsedValue = false;
                        int parsedIntValue = 0;
                        if (bool.TryParse(value, out parsedValue))
                        {
                            model.IsActive = parsedValue;
                        }
                        else if (int.TryParse(value, out parsedIntValue))
                        {
                            model.IsActive = parsedIntValue == 1;
                        }
                        columnIndex++;
                    }
                    {
                        // AvailableForRental
                        var value = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        bool parsedValue = false;
                        int parsedIntValue = 0;
                        if (bool.TryParse(value, out parsedValue))
                        {
                            model.AvailableForRental = parsedValue;
                        }
                        else if (int.TryParse(value, out parsedIntValue))
                        {
                            model.AvailableForRental = parsedIntValue == 1;
                        }
                        columnIndex++;
                    }
                    {
                        // Info
                        model.Info = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        columnIndex++;
                    }
                    {
                        // Comment
                        model.Comment = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        columnIndex++;
                    }
                    {
                        // FollowUp
                        var value = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value;
                        if (value != null)
                        {
                            if (value.GetType() == typeof(DateTime))
                            {
                                model.FollowUp = (DateTime)value;
                            }
                            else
                            {
                                string strVal = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                                if (!string.IsNullOrEmpty(strVal))
                                {
                                    var priceValidFrom = DateTime.ParseExact(strVal, "dd.MM.yyyy", CultureInfo.InvariantCulture);
                                    model.FollowUp = priceValidFrom;
                                }
                            }
                        }
                        columnIndex++;
                    }

                    if (equipmenntAsMachine)
                    {
                        {
                            // Pnr
                            var value = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                            int parsedValue = 0;
                            if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out parsedValue))
                            {
                            }
                            model.Pnr = parsedValue;
                            columnIndex++;
                        }
                        {
                            // Category_Id
                            var categoryName = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                            if (!string.IsNullOrEmpty(categoryName))
                            {
                                var categoryObj = allEquipmentCategories.FirstOrDefault(x => x.Name.ToLower() == categoryName.ToLower());
                                if (categoryObj != null)
                                {
                                    model.CategoryId = categoryObj.Id;
                                }
                            }
                            columnIndex++;
                        }
                        {
                            // Model_Details
                            model.Model_Details = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                            columnIndex++;
                        }
                        {
                            // Location
                            model.Location = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                            columnIndex++;
                        }
                        {
                            // HourMeter
                            var value = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                            decimal parsedValue = 0;
                            if (decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out parsedValue))
                            {
                            }
                            model.HourMeter = parsedValue;
                            columnIndex++;
                        }
                        {
                            // ServiceInterval
                            var value = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                            int parsedValue = 0;
                            if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out parsedValue))
                            {
                            }
                            model.Year = parsedValue;
                            columnIndex++;
                        }
                        {
                            // Swl
                            model.Swl = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                            columnIndex++;
                        }
                        {
                            // DeactivateNotification
                            var value = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                            bool parsedValue = false;
                            int parsedIntValue = 0;
                            if (bool.TryParse(value, out parsedValue))
                            {
                                model.DeactivateNotification = parsedValue;
                            }
                            else if (int.TryParse(value, out parsedIntValue))
                            {
                                model.DeactivateNotification = parsedIntValue == 1;
                            }
                            columnIndex++;
                        }

                    } else
                    {
                        {
                            // Refrigerant_Id
                            var refrigerantName = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                            if (!string.IsNullOrEmpty(refrigerantName))
                            {
                                var refrigerantObj = allRefrigerants.FirstOrDefault(x => x.Name.ToLower() == refrigerantName.ToLower());
                                if (refrigerantObj != null)
                                {
                                    model.Refrigerant_Id = refrigerantObj.Id;
                                }
                            }
                            columnIndex++;
                        }
                        {
                            // Refrigerant_Volume
                            var value = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                            decimal parsedValue = 0;
                            if (decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out parsedValue))
                            {
                            }
                            model.Refrigerant_Volume = parsedValue;
                            columnIndex++;
                        }
                        {
                            // Cooling_Performance
                            model.Cooling_Performance = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                            columnIndex++;
                        }
                        {
                            // Heat_Performance
                            model.Heat_Performance = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                            columnIndex++;
                        }
                        {
                            // Warrenty_Due
                            var value = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value;
                            if (value != null)
                            {
                                if (value.GetType() == typeof(DateTime))
                                {
                                    model.Warrenty_Due = (DateTime)value;
                                }
                                else
                                {
                                    string strVal = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                                    if (!string.IsNullOrEmpty(strVal))
                                    {
                                        var priceValidFrom = DateTime.ParseExact(strVal, "dd.MM.yyyy", CultureInfo.InvariantCulture);
                                        model.Warrenty_Due = priceValidFrom;
                                    }
                                }
                            }
                            columnIndex++;
                        }
                        {
                            // Install_Date
                            var value = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value;
                            if (value != null)
                            {
                                if (value.GetType() == typeof(DateTime))
                                {
                                    model.Install_Date = (DateTime)value;
                                }
                                else
                                {
                                    string strVal = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                                    if (!string.IsNullOrEmpty(strVal))
                                    {
                                        var priceValidFrom = DateTime.ParseExact(strVal, "dd.MM.yyyy", CultureInfo.InvariantCulture);
                                        model.Install_Date = priceValidFrom;
                                    }
                                }
                            }
                            columnIndex++;
                        }
                        {
                            // LeakInterval
                            var value = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                            int parsedValue = 0;
                            if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out parsedValue))
                            {
                            }
                            model.LeakInterval = parsedValue;
                            columnIndex++;
                        }
                        {
                            // Unit_Placement
                            model.Unit_Placement = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                            columnIndex++;
                        }
                        {
                            // IsServiceAgreement
                            var value = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                            bool parsedValue = false;
                            int parsedIntValue = 0;
                            if (bool.TryParse(value, out parsedValue))
                            {
                                model.IsServiceAgreement = parsedValue;
                            }
                            else if (int.TryParse(value, out parsedIntValue))
                            {
                                model.IsServiceAgreement = parsedIntValue == 1;
                            }
                            columnIndex++;
                        }
                    }

                    if (string.IsNullOrEmpty(model.Number) && string.IsNullOrEmpty(model.Machine) && string.IsNullOrEmpty(model.Serial_Number))
                    {
                        read = false;
                    } else
                    {
                        models.Add(model);
                    }

                }
            }
            return models;
        }

        private async Task importEquipments(List<Equipment> equipments, bool equipmenntAsMachine)
        {
            var existingObjs = await _equipmentRepository.GetAll();
            foreach (var item in equipments)
            {
                var existingObj = existingObjs.FirstOrDefault(x => x.Id == item.Id);
                if (existingObj == null) existingObj = new Equipment();

                existingObj.Customer_Id = item.Customer_Id;
                existingObj.Number = item.Number;
                existingObj.Machine = item.Machine;
                existingObj.Type_Id = item.Type_Id;
                existingObj.Fabricate_Id = item.Fabricate_Id;
                existingObj.Model_Id = item.Model_Id;
                existingObj.Serial_Number = item.Serial_Number;
                existingObj.Barcode = item.Barcode;
                existingObj.ServiceInterval = item.ServiceInterval;
                existingObj.IsActive = item.IsActive;
                existingObj.AvailableForRental = item.AvailableForRental;
                existingObj.Info = item.Info;
                existingObj.Comment = item.Comment;
                existingObj.FollowUp = item.FollowUp;
                if (equipmenntAsMachine)
                {
                    existingObj.Pnr = item.Pnr;
                    existingObj.CategoryId = item.CategoryId;
                    existingObj.Model_Details = item.Model_Details;
                    existingObj.Location = item.Location;
                    existingObj.HourMeter = item.HourMeter;
                    existingObj.Year = item.Year;
                    existingObj.Swl = item.Swl;
                    existingObj.DeactivateNotification = item.DeactivateNotification;
                } else
                {
                    existingObj.Refrigerant_Id = item.Refrigerant_Id;
                    existingObj.Refrigerant_Volume = item.Refrigerant_Volume;
                    existingObj.Cooling_Performance = item.Cooling_Performance;
                    existingObj.Heat_Performance = item.Heat_Performance;
                    existingObj.Warrenty_Due = item.Warrenty_Due;
                    existingObj.Install_Date = item.Install_Date;
                    existingObj.LeakInterval = item.LeakInterval;
                    existingObj.Unit_Placement = item.Unit_Placement;
                    existingObj.IsServiceAgreement = item.IsServiceAgreement;

                }


                if (existingObj.Id == 0)
                {
                    existingObj.IsActive = true;
                    existingObj = await _equipmentRepository.Add(existingObj);
                }
                else
                {
                    existingObj = await _equipmentRepository.Update(existingObj);
                }
            }
        }
        
        public async Task<string> ExportEquipmentsAsExcel(IEnumerable<EquipmentPaginationModel> list, string lang)
        {
            var systemConfig = await _systemConfgiurationRepo.GetSingle(x => x.Id != 0);
            bool equipmenntAsMachine = systemConfig != null && systemConfig.Equipment_As_Machine == true ? true : false;
            var translations = await _translationRepository.GetAll();
            var equipmentIds = list.Select(x => x.Id).ToList();
            var equipments = await _equipmentRepository.GetMultiple(x => equipmentIds.Contains(x.Id));

            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + $"Equipments_Export_{DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss")}.xlsx";
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");
                int row = 1;
                int columnIndex = 0;
                //headers
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Id";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = getTranslationWordUsingKey("message.customer.customer", lang, translations); // customer_id
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                //columnIndex++;
                //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = getTranslationWordUsingKey("message.facilities.address", lang, translations); // building_id
                //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                // columnIndex++;
                // worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = getTranslationWordUsingKey("message.equipment.checklist", lang, translations); // checklist_id
                // worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = getTranslationWordUsingKey("message.equipment.number", lang, translations); // number
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = getTranslationWordUsingKey("message.equipment.machine", lang, translations); // machine
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = getTranslationWordUsingKey("message.settings.equipmentType", lang, translations); // type_id
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = getTranslationWordUsingKey("message.equipment.producer", lang, translations); // fabricate_id
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = getTranslationWordUsingKey("message.products.model", lang, translations); // model_id
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = getTranslationWordUsingKey("message.equipment.serialNumber", lang, translations); // serial_number
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = getTranslationWordUsingKey("message.equipment.barcode", lang, translations); // barcode
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = getTranslationWordUsingKey("message.equipment.serviceInterval", lang, translations); // serviceinterval
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                // columnIndex++;
                // worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = getTranslationWordUsingKey("message.equipment.nextInspecition", lang, translations); // next_visit
                // worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                // columnIndex++;
                // worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = getTranslationWordUsingKey("message.equipment.lastInspected", lang, translations); // last_visit
                // worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = getTranslationWordUsingKey("message.common.isActive", lang, translations); // isactive
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = getTranslationWordUsingKey("message.equipment.availableForRental", lang, translations); // availableforrental
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = getTranslationWordUsingKey("message.equipment.equipmentInfo", lang, translations); // info
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = getTranslationWordUsingKey("message.common.comments", lang, translations); // comment
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = getTranslationWordUsingKey("message.equipment.followUp", lang, translations); // followup
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                if (equipmenntAsMachine)
                {
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = getTranslationWordUsingKey("message.equipment.pnr", lang, translations); // pnr
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = getTranslationWordUsingKey("message.equipment.equipmentCategory", lang, translations); // categoryid
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = getTranslationWordUsingKey("message.equipment.modelDetail", lang, translations); // model_details
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = getTranslationWordUsingKey("message.equipment.location", lang, translations); // location
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = getTranslationWordUsingKey("message.equipment.hourmeter", lang, translations); // hourmeter
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = getTranslationWordUsingKey("message.common.year", lang, translations); // year
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = getTranslationWordUsingKey("message.equipment.swl", lang, translations); // swl
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    // columnIndex++;
                    // worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = getTranslationWordUsingKey("message.common.responsible", lang, translations); // responsible_id
                    // worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = getTranslationWordUsingKey("message.equipment.deactivateNotification", lang, translations); // deactivatenotification
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                }
                else
                {
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = getTranslationWordUsingKey("message.settings.refrigerant", lang, translations); // refrigerant_id
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = getTranslationWordUsingKey("message.equipment.refrigerantVolume", lang, translations); // refrigerant_volume
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = getTranslationWordUsingKey("message.equipment.refrigerantPerformance", lang, translations); // cooling_performance
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = getTranslationWordUsingKey("message.equipment.heatPerfromance", lang, translations); // heat_performance
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                    // worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = getTranslationWordUsingKey("message.equipment.GWP", lang, translations); // gwp
                    // worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    // columnIndex++;
                    // worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = getTranslationWordUsingKey("message.equipment.CO2", lang, translations); // co2
                    // worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    // columnIndex++;
                    // worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = getTranslationWordUsingKey("message.equipment.leakCheck", lang, translations); // leak_check
                    // worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    // columnIndex++;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = getTranslationWordUsingKey("message.equipment.warrantyUntil", lang, translations); // warrenty_due
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = getTranslationWordUsingKey("message.equipment.installed", lang, translations); // install_date
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = getTranslationWordUsingKey("message.equipment.leakInterval", lang, translations); // leakinterval
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = getTranslationWordUsingKey("message.equipment.placement", lang, translations); // unit_placement
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = getTranslationWordUsingKey("message.equipment.serviceAgreement", lang, translations); // isserviceagreement
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                }

                // loop the equipments
                foreach (var item in list)
                {
                    var equipmentObj = equipments.FirstOrDefault(x => x.Id == item.Id);
                    if (equipmentObj != null)
                    {
                        row++;
                        columnIndex = 0;
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Id;
                        columnIndex++;
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Customer_Name ?? String.Empty;
                        //columnIndex++;
                        //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Building_Id;
                        // columnIndex++;
                        // worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.checklist_id;
                        columnIndex++;
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Number ?? String.Empty;
                        columnIndex++;
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Machine ?? String.Empty;
                        columnIndex++;
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Type_Name ?? String.Empty;
                        columnIndex++;
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Fabricate_Name ?? String.Empty;
                        columnIndex++;
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Model_Name ?? String.Empty;
                        columnIndex++;
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Serial_Number ?? String.Empty;
                        columnIndex++;
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Barcode ?? String.Empty;
                        columnIndex++;
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.ServiceInterval ?? 0;
                        //columnIndex++;
                        //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Next_Visit != null ? item.Next_Visit.Value.ToString("dd.MM.yyyy") : String.Empty;
                        //columnIndex++;
                        //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Last_Visit != null ? item.Last_Visit.Value.ToString("dd.MM.yyyy") : String.Empty;
                        columnIndex++;
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.IsActive ?? false;
                        columnIndex++;
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.AvailableForRental;
                        columnIndex++;
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Info ?? String.Empty;
                        columnIndex++;
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Comment ?? String.Empty;
                        columnIndex++;
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.FollowUp != null ? item.FollowUp.Value.ToString("dd.MM.yyyy") : String.Empty;
                        if (equipmenntAsMachine)
                        {
                            columnIndex++;
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Pnr;
                            columnIndex++;
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Category_Name ?? String.Empty;
                            columnIndex++;
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Model_Details ?? String.Empty;
                            columnIndex++;
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Location ?? String.Empty;
                            columnIndex++;
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.HourMeter;
                            columnIndex++;
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Year;
                            columnIndex++;
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Swl ?? String.Empty;
                            //columnIndex++;
                            //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Responsible_Id;
                            columnIndex++;
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.DeactivateNotification ?? false;
                        } else
                        {
                            columnIndex++;
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Refrigerant_Name ?? String.Empty;
                            columnIndex++;
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Refrigerant_Volume;
                            columnIndex++;
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Cooling_Performance ?? String.Empty;
                            columnIndex++;
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Heat_Performance ?? String.Empty;
                            // columnIndex++;
                            // worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.GWP;
                            // columnIndex++;
                            // worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.CO2;
                            // columnIndex++;
                            // worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Leak_Check;
                            columnIndex++;
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Warrenty_Due != null ? equipmentObj.Warrenty_Due.Value.ToString("dd.MM.yyyy") : String.Empty;
                            columnIndex++;
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Install_Date != null ? equipmentObj.Install_Date.Value.ToString("dd.MM.yyyy") : String.Empty;
                            columnIndex++;
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.LeakInterval;
                            columnIndex++;
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Unit_Placement ?? String.Empty;
                            columnIndex++;
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.IsServiceAgreement ?? false;
                        }
                    }

                }

                for (int i = 1; i <= columnIndex + 1; i++)
                {
                    worksheet.Column(i).AutoFit();
                }

                package.Save();
            }

            return filePath;
        }

        private string getTranslationWordUsingKey(string translationKey, string lang, IEnumerable<Translation> translations)
        {
            string result = string.Empty;
            if (!string.IsNullOrEmpty(translationKey))
            {
                string[] keyValues = translationKey.Split('.');
                var sectionKey = keyValues[1];
                var key = keyValues[2];

                var translationObj = translations.FirstOrDefault(x => x.SectionKey == sectionKey && x.Key == key);
                if (translationObj != null)
                {
                    switch (lang)
                    {
                        case "en":
                            result = translationObj.En_Value;
                            break;
                        case "no":
                            result = translationObj.No_Value;
                            break;
                        case "po":
                            result = translationObj.Po_Value;
                            break;
                        case "sw":
                            result = translationObj.Sw_Value;
                            break;
                    }
                }
            }


           

            return result;

        }
    }
}
