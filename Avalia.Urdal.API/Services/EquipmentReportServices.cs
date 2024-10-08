using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.IdentityModel.Tokens;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Text;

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
        private readonly IDBRepository<EquipmentOwnStatusList> _equipmentOwnStatusRepository;
        private readonly IDBRepository<EquipmentStatusList> _equipmentStatusRepository;
        private readonly IDBRepository<EquipmentType> _equipmentTypeRepository;
        private readonly IDBRepository<EquipmentFabricate> _equipmentFabricateRepository;
        private readonly IDBRepository<EquipmentRefrigerantDetail> _equipmentRefrigerentDetailRepository;
        private readonly IDBRepository<Refrigerant> _equipmentRefrigerentRepository;
        private readonly IDBRepository<EquipmentDetail> _equipmentDetailRepository;
        private readonly IDBRepository<EquipmentDetailType> _equipmentDetailTypeRepository;
        private readonly IDBRepository<SystemConfiguration> _systemConfgiurationRepo;
        private readonly IDBRepository<Translation> _translationRepository;
        private readonly IDBRepository<Refrigerant> _refrigerantRepository;
        private readonly IDBRepository<EquipmentProduct> _equipmentProductsRepository;
        private readonly IDBRepository<EquipmentInspectionDetail> _equipmentInspectionTypesRepository;
        private readonly IDBRepository<InspectionControlType> _inspectionTypesRepository;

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
            IDBRepository<EquipmentOwnStatusList> equipmentOwnStatusRepository,
            IDBRepository<EquipmentStatusList> equipmentStatusRepository,
            IDBRepository<EquipmentType> equipmentTypeRepository,
            IDBRepository<EquipmentFabricate> equipmentFabricateRepository,
            IDBRepository<EquipmentDetailType> equipmentDetailTypeRepository,
            IDBRepository<EquipmentRefrigerantDetail> equipmentRefrigerentDetailRepository,
            IDBRepository<Refrigerant> equipmentRefrigerentRepository,
            IDBRepository<SystemConfiguration> systemConfgiurationRepo,
            IDBRepository<EquipmentDetail> equipmentDetailRepository,
            IDBRepository<Translation> translationRepository,
            IDBRepository<EquipmentProduct> equipmentProductsRepository,
            IDBRepository<EquipmentInspectionDetail> equipmentInspectionTypesRepository,
            IDBRepository<InspectionControlType> inspectionTypesRepository)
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
            _equipmentOwnStatusRepository = equipmentOwnStatusRepository;
            _equipmentStatusRepository = equipmentStatusRepository;
            _equipmentTypeRepository = equipmentTypeRepository;
            _equipmentFabricateRepository = equipmentFabricateRepository;
            _systemConfgiurationRepo = systemConfgiurationRepo;
            _equipmentRefrigerentDetailRepository = equipmentRefrigerentDetailRepository;
            _equipmentRefrigerentRepository = equipmentRefrigerentRepository;
            _equipmentDetailTypeRepository = equipmentDetailTypeRepository;
            _equipmentDetailRepository = equipmentDetailRepository;
            _translationRepository = translationRepository;
            _refrigerantRepository = refrigerantRepository;
            _equipmentProductsRepository = equipmentProductsRepository;
            _equipmentInspectionTypesRepository = equipmentInspectionTypesRepository;
            _inspectionTypesRepository = inspectionTypesRepository;
        }

        public async Task RemoveRentalOrNormalProductsWhenFlagChanges(Equipment oldObj, Equipment newObj)
        {
            //if the equipment was flagged as Rental EQ earlier, but is been removed now, then set all its products as not rental products
            if (oldObj.AvailableForRental && !newObj.AvailableForRental)
            {
                var allEquipmentProducts = await _equipmentProductsRepository.DeleteMultiple(x => x.Equipment_Id == newObj.Id && x.IsRentalProduct);
            }

            //if the equipment was a normal, but is now flagged as Rental, then delete all normal
            if (!oldObj.AvailableForRental && newObj.AvailableForRental)
            {
                var allEquipmentProducts = await _equipmentProductsRepository.DeleteMultiple(x => x.Equipment_Id == newObj.Id && !x.IsRentalProduct);
            }
        }

        public async Task<List<EquipmentOverAllReportResult>> GetEquipmentOverAllReports(EquipmentOverAllReportFilter filter)
        {
            List<EquipmentOverAllReportResult> equipmentOverAllReportResults = new List<EquipmentOverAllReportResult>();
            var allEquipments = await _equipmentRepository.GetAllWithProjection<DTO_EquipmentSimplifiedModelForOverAllReport>();
            var allOrders = await _orderRepository.GetAllWithProjection<DTO_OrderSimplifiedModelWithParticipantsAndSharePointIdAndTypeIdAndStartDate>();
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

                if (filter.Show_Not_Planned == true)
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

            var allOrderIds = allOrders.Select(x => x.Id).ToList();
            var allOrderEquipments = await _orderEquipmentRepository.GetMultiple(x => allOrderIds.Contains(x.Order_Id));

            var allEquipmentIds = allOrderEquipments.Where(x => allOrderIds.Contains(x.Order_Id)).Select(x => x.Equipment_Id).Distinct();
            allEquipments = allEquipments.Where(x => allEquipmentIds.Contains(x.Id));

            var customerIds = allEquipments.Select(x => x.Customer_Id).ToList();
            var allCustomers = await _customerRepository.GetMultipleWithProjection<DTO_CustomerSimplifiedModel>(x => customerIds.Contains(x.Id));
            
            var buildingIds = allEquipments.Select(x => x.Building_Id).ToList();
            var allBuildings = await _buildingRepository.GetMultipleWithProjection<DTO_BuildingSimplifiedModel>(x => buildingIds.Contains(x.Id));

            var allUsers = await _userRepository.GetAllWithProjection<DTO_UserSimplifiedModel>();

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
                var orderObj = allOrders.Where(x => currentEquipmentOrderIds.Contains(x.Id)).OrderByDescending(x => x.StartDate).FirstOrDefault();
                if (orderObj != null)
                {
                    reportResult.Order_Name = orderObj.Number != null ? orderObj.Number.ToString() : string.Empty;

                    reportResult.OrderId = orderObj.Id;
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
                        worksheet.Cells[$"G{row}"].Value = item.Order_Number;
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
            var allCustomers = await _customerRepository.GetAllWithProjection<DTO_CustomerSimplifiedModel>();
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
            if (orderEquipments != null && orderEquipments.Any())
            {
                var orderEquipmentIds = orderEquipments.Select(x => x.Equipment_Id).ToList();
                var equipments = await _equipmentRepository.GetMultiple(x => orderEquipmentIds.Contains(x.Id));

                if (equipments != null && equipments.Any())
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
            bool equipmenntAsMachine = systemConfig != null && systemConfig.Equipment_As_Machine == true;
            bool hasFacilityAddress = systemConfig != null && systemConfig.ShowFaciltiesAddress == true;
            bool isDefaultInspection = systemConfig != null && systemConfig.InspectionBy == Constants.EQUIPMENT_DEFAULT_INSPECTION;

            var allEquipmentDetails = await _equipmentDetailRepository.GetAll();
            var allEquipmentDetailTypes = await _equipmentDetailTypeRepository.GetAll();

            var allEquipmentInspectionTypes = await _equipmentInspectionTypesRepository.GetAll();
            var allInspectionTypes = await _inspectionTypesRepository.GetAll();

            var equipments = await ExtractDataFromXlsx(filePath, allEquipmentDetails, allEquipmentDetailTypes, allEquipmentInspectionTypes, allInspectionTypes, equipmenntAsMachine, hasFacilityAddress, isDefaultInspection);
            await importEquipments(equipments, allEquipmentDetails, allEquipmentDetailTypes, allEquipmentInspectionTypes, allInspectionTypes, equipmenntAsMachine, hasFacilityAddress);
        }
        private async Task<List<EquipmentWithRefrigerentDetail>> ExtractDataFromXlsx(string filePath,
            IEnumerable<EquipmentDetail> allEquipmentDetails,
            IEnumerable<EquipmentDetailType> allEquipmentDetailTypes,
            IEnumerable<EquipmentInspectionDetail> allEquipmentInspectionTypes,
            IEnumerable<InspectionControlType> allInspectionTypes,
            bool equipmenntAsMachine, 
            bool hasFacilityAddress,
            bool isDefaultInspection)
        {

            List<EquipmentWithRefrigerentDetail> models = new List<EquipmentWithRefrigerentDetail>();
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                var workSheet = package.Workbook.Worksheets[0];
                var cells = workSheet.Cells;
                bool read = true;
                int row = 2;//start from the 2nd row. first row inspection type header, equipment headers

                var allCustomers = await _customerRepository.GetAllWithProjection<DTO_CustomerSimplifiedModelWithNameAndCustomNumber>();
                // var allEquipments = await _equipmentRepository.GetAll();
                var allEquipmentTypes = await _equipmentTypeRepository.GetAll();

                var allEquipmentFabricates = await _equipmentFabricateRepository.GetAll();
                var allEquipmentFabricatesList = allEquipmentFabricates.ToList();

                var allEquipmentModels = await _equipmentModelRepository.GetAll();
                var allEquipmentModelsList = allEquipmentModels.ToList();

                var allRefrigerants = await _refrigerantRepository.GetAll();
                var allEquipmentCategories = await _equipmentCategoriesRepository.GetAll();

                var allStatus = await _equipmentOwnStatusRepository.GetAll();
               

                while (read)
                {
                    row++;
                    var columnIndex = 0;
                    EquipmentWithRefrigerentDetail model = new EquipmentWithRefrigerentDetail();

                    // A
                    // Id
                    model.Id = CommonHelper.ParseStringToInt(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text); ;
                    columnIndex++;

                    // B
                    {
                        // Name
                        var customerNumber = CommonHelper.ParseStringToInt(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        if (customerNumber > 0)
                        {
                            var customerObj = allCustomers.FirstOrDefault(x => x.Custom_Number == customerNumber);
                            model.Customer_Id = customerObj?.Id;
                        }
                        columnIndex++;
                    }

                    // C
                    {
                        // Name
                        if ((model.Customer_Id == null || model.Customer_Id == 0))
                        {
                            var customerName = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                            if (!string.IsNullOrEmpty(customerName))
                            {
                                var customerObj = allCustomers.FirstOrDefault(x => !string.IsNullOrEmpty(x.Name) && x.Name.ToLower() == customerName.ToLower());
                                model.Customer_Id = customerObj?.Id;
                            }
                        }
                        columnIndex++;
                    }

                    // D
                    var customerPhone = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                    columnIndex++;

                    // E
                    var customerEmail = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                    columnIndex++;

                    if (hasFacilityAddress)
                    {
                        // F
                        var buildingId = CommonHelper.ParseStringToInt(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        if (buildingId > 0)
                        {
                            model.Building_Id = buildingId;
                        }
                        columnIndex++;

                        // G
                        var builidingName = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        columnIndex++;
                    }

                    // F
                    // Number
                    model.Number = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                    columnIndex++;

                    // G
                    // Machine
                    model.Machine = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                    columnIndex++;

                    // H
                    {
                        // Type
                        var typeName = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        if (!string.IsNullOrEmpty(typeName))
                        {
                            var typeObj = allEquipmentTypes.FirstOrDefault(x => !string.IsNullOrEmpty(x.Name) && x.Name.ToLower() == typeName.ToLower());
                            model.Type_Id = typeObj?.Id;
                        }
                        columnIndex++;
                    }

                    // I
                    {
                        // Fabricate_Id
                        var fabricateName = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        if (!string.IsNullOrEmpty(fabricateName))
                        {
                            var fabricateObj = allEquipmentFabricatesList.FirstOrDefault(x => !string.IsNullOrEmpty(x.Name) && x.Name.ToLower().Trim() == fabricateName.ToLower().Trim());
                            if (fabricateObj == null)
                            {
                                fabricateObj = new EquipmentFabricate()
                                {
                                    Name = fabricateName,
                                    IsActive = true
                                };

                                fabricateObj = await _equipmentFabricateRepository.Add(fabricateObj);

                                allEquipmentFabricatesList.Add(fabricateObj);
                            }
                            model.Fabricate_Id = fabricateObj.Id;
                        }

                        columnIndex++;
                    }

                    // J
                    {
                        // Model_Id
                        var modelName = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        if (!string.IsNullOrEmpty(modelName))
                        {
                            var modelObj = allEquipmentModelsList.FirstOrDefault(x => !string.IsNullOrEmpty(x.Name) && x.Name.ToLower().Trim() == modelName.ToLower().Trim());
                            if (modelObj == null)
                            {
                                modelObj = new EquipmentModel()
                                {
                                    Name = modelName,
                                    IsActive = true
                                };

                                if (model.Fabricate_Id != null && model.Fabricate_Id > 0)
                                {
                                    modelObj.FabricateId = model.Fabricate_Id;
                                }

                                modelObj = await _equipmentModelRepository.Add(modelObj);

                                allEquipmentModelsList.Add(modelObj);
                            }

                            model.Model_Id = modelObj?.Id;
                        }
                        columnIndex++;
                    }

                    // K
                    // Serial_Number
                    model.Serial_Number = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                    columnIndex++;

                    // L
                    // Barcode
                    model.Barcode = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                    columnIndex++;

                    // M
                    // ServiceInterval
                    model.ServiceInterval = CommonHelper.ParseStringToInt(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                    columnIndex++;

                    // N
                    {
                        // Status
                        var statusName = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        if (!string.IsNullOrEmpty(statusName))
                        {
                            var statusObj = allStatus.FirstOrDefault(x => !string.IsNullOrEmpty(x.Name) && x.Name.ToLower() == statusName.ToLower());
                            model.Status_Id = statusObj?.Id;
                        }
                        columnIndex++;
                    }

                    // O
                    model.IsActive = CommonHelper.ParseStringToBoolean(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                    columnIndex++;

                    // P
                    model.AvailableForRental = CommonHelper.ParseStringToBoolean(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                    columnIndex++;

                    // Q
                    model.Info = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                    columnIndex++;

                    // R
                    model.Comment = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                    columnIndex++;

                    // S
                    model.FollowUp = CommonHelper.ParseStringToDate(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                    columnIndex++;

                    //// T
                    //model.CalculatedLastVisitDate = CommonHelper.ParseStringToDate(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                    //columnIndex++;

                    //// U
                    //model.CalculatedNextVisitDate = CommonHelper.ParseStringToDate(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                    //columnIndex++;

                    if (equipmenntAsMachine)
                    {
                        // V
                        model.Pnr = CommonHelper.ParseStringToInt(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;

                        // W
                        {
                            // Category_Id
                            var categoryName = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                            if (!string.IsNullOrEmpty(categoryName))
                            {
                                var categoryObj = allEquipmentCategories.FirstOrDefault(x => !string.IsNullOrEmpty(x.Name) && x.Name.ToLower() == categoryName.ToLower());
                                model.CategoryId = categoryObj?.Id;
                            }
                            columnIndex++;
                        }

                        // X
                        model.Model_Details = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        columnIndex++;

                        // Y
                        model.Location = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        columnIndex++;

                        // Z
                        model.HourMeter = CommonHelper.ParseStringToDecimal(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;

                        // AA
                        model.Year = CommonHelper.ParseStringToInt(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;

                        // AB
                        model.Swl = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        columnIndex++;

                        // AC
                        model.DeactivateNotification = CommonHelper.ParseStringToBoolean(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;

                    }
                    else
                    {
                        // V
                        {
                            // Refrigerant_Id
                            var refrigerantName = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                            if (!string.IsNullOrEmpty(refrigerantName))
                            {
                                var refrigerantObj = allRefrigerants.FirstOrDefault(x => !string.IsNullOrEmpty(x.Name) && x.Name.ToLower() == refrigerantName.ToLower());
                                model.Refrigerant_Id = refrigerantObj?.Id;
                            }
                            columnIndex++;
                        }

                        // W
                        model.Refrigerant_Volume = CommonHelper.ParseStringToDecimal(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;

                        // X
                        model.Cooling_Performance = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        columnIndex++;

                        // Y
                        model.Heat_Performance = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        columnIndex++;

                        // Z
                        model.GWP = CommonHelper.ParseStringToDecimal(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;

                        // AA
                        model.CO2 = CommonHelper.ParseStringToDecimal(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;

                        // AB
                        model.LDS = CommonHelper.ParseStringToDecimal(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;

                        // AC
                        model.HLS = CommonHelper.ParseStringToDecimal(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;

                        // AD
                        model.Warrenty_Due = CommonHelper.ParseStringToDate(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;

                        // AE
                        model.Install_Date = CommonHelper.ParseStringToDate(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;

                        // AF
                        model.LeakInterval = CommonHelper.ParseStringToInt(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;

                        // AG
                        model.Unit_Placement = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        columnIndex++;

                        // AH
                        model.IsServiceAgreement = CommonHelper.ParseStringToBoolean(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;

                        // AH
                        model.AirVolume_Supply = CommonHelper.ParseStringToLong(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;

                        // AI
                        model.AirVolume_Deduction = CommonHelper.ParseStringToLong(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;
                    }

                    model.DetailVales = new Dictionary<string, string>();
                    if (allEquipmentDetails != null && allEquipmentDetails.Any())
                    {
                        foreach (var equipmentDetail in allEquipmentDetails)
                        {
                            var strValue = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                            if (!model.DetailVales.ContainsKey(equipmentDetail.Name))
                            {
                                model.DetailVales.Add(equipmentDetail.Name, strValue);
                            }
                            columnIndex++;
                        }
                    }

                    model.InspectionTypes = new Dictionary<string, EquipmentInspectionDetail>();
                    if (allInspectionTypes != null && allInspectionTypes.Any())
                    {
                        foreach (var inspectionType in allInspectionTypes)
                        {
                            var lastVisit = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                            columnIndex++;
                            var nextVisit = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                            columnIndex++;

                            if (isDefaultInspection)
                            {
                                var status = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                                columnIndex++;
                            }
                            
                            if (!model.DetailVales.ContainsKey(inspectionType.Name))
                            {
                                model.InspectionTypes.Add(inspectionType.Name, new EquipmentInspectionDetail()
                                {
                                    CalculatedLastVisitDate = CommonHelper.ParseStringToDate(lastVisit),
                                    CalculatedNextVisitDate = CommonHelper.ParseStringToDate(nextVisit)
                                });
                            }
                        }
                    }


                    if (string.IsNullOrEmpty(model.Number) && string.IsNullOrEmpty(model.Machine) && string.IsNullOrEmpty(model.Serial_Number))
                    {
                        read = false;
                    }
                    else
                    {
                        models.Add(model);
                    }

                }
            }
            return models;
        }

        private async Task importEquipments(List<EquipmentWithRefrigerentDetail> equipments,
            IEnumerable<EquipmentDetail> allEquipmentDetails,
            IEnumerable<EquipmentDetailType> allEquipmentDetailTypes,
            IEnumerable<EquipmentInspectionDetail> allEquipmentInspectionTypes,
            IEnumerable<InspectionControlType> allInspectionTypes,
            bool equipmenntAsMachine, bool hasFacilityAddress)
        {
            var existingObjs = await _equipmentRepository.GetAll();

            var equipmentsWithIds = equipments.Where(x => x.Id > 0);
            var equipmentsWithNoIds = equipments.Where(x => x.Id == 0);

            if (equipmentsWithIds != null && equipmentsWithIds.Any())
            {
                var equipmentsGroupById = equipments.GroupBy(x => x.Id);

                foreach (var equipmentGroupById in equipmentsGroupById)
                {
                    var items = equipmentGroupById.ToList();

                    var item = items.FirstOrDefault();

                    await constructEquipmentList(existingObjs, item, items, equipmenntAsMachine, allEquipmentDetails, allEquipmentDetailTypes, allEquipmentInspectionTypes, allInspectionTypes);
                }
            }

            if (equipmentsWithNoIds != null && equipmentsWithNoIds.Any())
            {
                foreach (var item in equipmentsWithNoIds)
                {
                    var items = new List<EquipmentWithRefrigerentDetail>() { item };
                    await constructEquipmentList(existingObjs, item, items, equipmenntAsMachine, allEquipmentDetails, allEquipmentDetailTypes, allEquipmentInspectionTypes, allInspectionTypes);
                }
            }
        }

        private async Task constructEquipmentList(
            IEnumerable<Equipment> existingObjs, 
            EquipmentWithRefrigerentDetail item, 
            List<EquipmentWithRefrigerentDetail> items, 
            bool equipmenntAsMachine,
            IEnumerable<EquipmentDetail> allEquipmentDetails,
            IEnumerable<EquipmentDetailType> allEquipmentDetailTypes,
            IEnumerable<EquipmentInspectionDetail> allEquipmentInspectionTypes,
            IEnumerable<InspectionControlType> allInspectionTypes)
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
            existingObj.Status_Id = item.Status_Id;
            existingObj.IsActive = item.IsActive;
            existingObj.AvailableForRental = item.AvailableForRental;
            existingObj.Info = item.Info;
            existingObj.Comment = item.Comment;
            existingObj.FollowUp = item.FollowUp;
            existingObj.CalculatedNextVisitDate = item.CalculatedNextVisitDate;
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
            }
            else
            {
                existingObj.Warrenty_Due = item.Warrenty_Due;
                existingObj.Install_Date = item.Install_Date;
                existingObj.LeakInterval = item.LeakInterval;
                existingObj.Unit_Placement = item.Unit_Placement;
                existingObj.IsServiceAgreement = item.IsServiceAgreement;
                existingObj.AirVolume_Supply = item.AirVolume_Supply;
                existingObj.AirVolume_Deduction = item.AirVolume_Deduction;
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

            if(item.DetailVales != null && item.DetailVales.Any())
            {
                var exisitngEquipmentDetailTypes = allEquipmentDetailTypes.Where(x => x.EquipmentId == existingObj.Id);
                foreach (var equipmentDetail in allEquipmentDetails)
                {
                    if(item.DetailVales.ContainsKey(equipmentDetail.Name) && !string.IsNullOrEmpty(item.DetailVales[equipmentDetail.Name]))
                    {
                        var equipmentDetailTypeValue = item.DetailVales[equipmentDetail.Name];

                        var exisitngEquipmentDetailType = exisitngEquipmentDetailTypes.FirstOrDefault(x => x.EquipmentDetailId == equipmentDetail.Id);
                        bool valueExists = false;
                        if (exisitngEquipmentDetailType == null)
                        {
                            exisitngEquipmentDetailType = new EquipmentDetailType()
                            {
                                EquipmentDetailId = equipmentDetail.Id,
                                EquipmentId = existingObj.Id,
                            };
                        }

                        if (equipmentDetail.InputType == "text")
                        {
                            exisitngEquipmentDetailType.Text = equipmentDetailTypeValue;
                            if (!string.IsNullOrEmpty(exisitngEquipmentDetailType.Text))
                            {
                                valueExists = true;
                            }
                        } 
                        else if (equipmentDetail.InputType == "number")
                        {
                            exisitngEquipmentDetailType.NumericValue = CommonHelper.ParseStringToDecimal(equipmentDetailTypeValue);
                            if (exisitngEquipmentDetailType.NumericValue != null)
                            {
                                valueExists = true;
                            }
                        } 
                        else if (equipmentDetail.InputType == "select")
                        {
                            //exisitngEquipmentDetailType.OptionValue = equipmentDetailTypeValue;
                            var selectedOptionText = equipmentDetailTypeValue;
                            if (!string.IsNullOrEmpty(selectedOptionText))
                            {
                                var options = new List<EquipmentDetailSelectOption>();
                                try
                                {
                                    options = JsonConvert.DeserializeObject<List<EquipmentDetailSelectOption>>(equipmentDetail.Options);
                                    if (options != null && options.Any())
                                    {
                                        var selectedOption = options.FirstOrDefault(x => x.label == selectedOptionText);
                                        if (selectedOption != null)
                                        {
                                            exisitngEquipmentDetailType.OptionValue = selectedOption.value;
                                            valueExists = true;
                                        }
                                    }
                                }
                                catch
                                {

                                }
                            }
                        }

                        if (exisitngEquipmentDetailType.Id == 0)
                        {
                            if (valueExists) 
                            {
                                exisitngEquipmentDetailType = await _equipmentDetailTypeRepository.Add(exisitngEquipmentDetailType);
                            }
                        } 
                        else
                        {
                            exisitngEquipmentDetailType = await _equipmentDetailTypeRepository.Update(exisitngEquipmentDetailType);
                        }
                    }
                }
            }

            if (item.InspectionTypes != null && item.InspectionTypes.Any())
            {
                var exisitngEquipmentInspectionTypes = allEquipmentInspectionTypes.Where(x => x.EquipmentId == existingObj.Id);
                foreach (var inspectionType in allInspectionTypes)
                {
                    if (item.InspectionTypes.ContainsKey(inspectionType.Name) && !string.IsNullOrEmpty(item.DetailVales[inspectionType.Name]))
                    {
                        var exisitngEquipmentInspectionType = exisitngEquipmentInspectionTypes.FirstOrDefault(x => x.ControlTypeId == inspectionType.Id);
                        
                        var equipmentInspectionValue = item.InspectionTypes[inspectionType.Name];
                        bool valueExists = true;

                        if (exisitngEquipmentInspectionType == null)
                        {
                            exisitngEquipmentInspectionType = new EquipmentInspectionDetail()
                            {
                                ControlTypeId = inspectionType.Id,
                                EquipmentId = existingObj.Id,
                                ServiceInterval = inspectionType.Interval
                            };
                        }

                        if (equipmentInspectionValue != null)
                        {
                            if (equipmentInspectionValue.CalculatedLastVisitDate != null || equipmentInspectionValue.CalculatedNextVisitDate != null)
                            {
                                exisitngEquipmentInspectionType.CalculatedLastVisitDate = equipmentInspectionValue.CalculatedNextVisitDate;
                                exisitngEquipmentInspectionType.CalculatedNextVisitDate = equipmentInspectionValue.CalculatedNextVisitDate;

                                valueExists = true;
                            }
                        }

                        if (exisitngEquipmentInspectionType.Id == 0)
                        {
                            if (valueExists)
                            {
                                exisitngEquipmentInspectionType = await _equipmentInspectionTypesRepository.Add(exisitngEquipmentInspectionType);
                            }
                        }
                        else
                        {
                            exisitngEquipmentInspectionType = await _equipmentInspectionTypesRepository.Update(exisitngEquipmentInspectionType);
                        }
                    }
                }
            }

            if (items.Any(x => x.Refrigerant_Id != null && x.Refrigerant_Id > 0))
            {
                var newRefrigerentDetails = new List<EquipmentRefrigerantDetail>();
                int circleNo = 0;
                foreach (var equipmentRow in items)
                {
                    if (item.Refrigerant_Id != null && item.Refrigerant_Id > 0)
                    {
                        circleNo++;

                        var newRefrigerentDetail = new EquipmentRefrigerantDetail()
                        {
                            EquipmentId = existingObj.Id,
                            Refrigerant_Id = equipmentRow.Refrigerant_Id,
                            Refrigerant_Volume = equipmentRow.Refrigerant_Volume,
                            Cooling_Performance = equipmentRow.Cooling_Performance,
                            Heat_Performance = equipmentRow.Heat_Performance,
                            CO2 = equipmentRow.CO2,
                            GWP = equipmentRow.GWP,
                            LDS = equipmentRow.LDS,
                            HLS = equipmentRow.HLS,
                            CircleNo = circleNo
                        };

                        newRefrigerentDetails.Add(newRefrigerentDetail);
                    }
                }

                await _equipmentRefrigerentDetailRepository.DeleteMultiple(x => x.EquipmentId == existingObj.Id);
                await _equipmentRefrigerentDetailRepository.AddMultiple(newRefrigerentDetails);

            }
        }

        public async Task<string> ExportEquipmentsAsExcel(IEnumerable<EquipmentPaginationModel> list, string lang)
        {
            var systemConfig = await _systemConfgiurationRepo.GetSingle(x => x.Id != 0);
            bool equipmenntAsMachine = systemConfig != null && systemConfig.Equipment_As_Machine == true;
            bool hasFacilityAddress = systemConfig != null && systemConfig.ShowFaciltiesAddress == true;

            bool isDefaultInspection = systemConfig != null && systemConfig.InspectionBy == Constants.EQUIPMENT_DEFAULT_INSPECTION;

            var translations = await _translationRepository.GetAll();
            var equipmentIds = list.Select(x => x.Id).ToList();
            var equipments = await _equipmentRepository.GetMultiple(x => equipmentIds.Contains(x.Id));
            var allEquipmentRefrigerentDetails = await _equipmentRefrigerentDetailRepository.GetMultiple(x => equipmentIds.Contains(x.EquipmentId));
            var allRefrigerents = await _equipmentRefrigerentRepository.GetAll();

            var equipmentDetails = await _equipmentDetailRepository.GetAll();
            var equipmentDetailTypes = await _equipmentDetailTypeRepository.GetAll();

            var equipmentInspectionTypes = await _equipmentInspectionTypesRepository.GetAll();
            var inspectionTypes = await _inspectionTypesRepository.GetAll();

            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + $"Equipments_Export_{DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss")}.xlsx";
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");
                int row = 2;
                int columnIndex = 0;

                //headers
                // A
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Id";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // B
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.offerReport.customerNumber", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // C
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.customerName", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                // D
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.customerPhone", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                // E
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.customerEmail", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                if (hasFacilityAddress)
                {
                    // F
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.facilities.address", lang, translations) + " Id"; // building_id
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;

                    // G
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.facilities.address", lang, translations); // building_id
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                }

                // worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.checklist", lang, translations); // checklist_id
                // worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                //columnIndex++;

                // F
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.number", lang, translations); // number
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // G
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.machine", lang, translations); // machine
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // H
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.settings.equipmentType", lang, translations); // type_id
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // I
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.producer", lang, translations); // fabricate_id
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // J
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.products.model", lang, translations); // model_id
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // K
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.serialNumber", lang, translations); // serial_number
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // L
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.barcode", lang, translations); // barcode
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // M
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.serviceInterval", lang, translations); // serviceinterval
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                // worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.lastInspected", lang, translations); // last_visit
                // worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                // columnIndex++;

                // N
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.settings.equipmentStatus", lang, translations); // equipment status
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // O
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.isActive", lang, translations); // isactive
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // P
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.availableForRental", lang, translations); // availableforrental
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // Q
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.equipmentInfo", lang, translations); // info
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // R
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.comments", lang, translations); // comment
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // S
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.followUp", lang, translations); // followup
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                //// T
                //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.lastVisit", lang, translations); // next_visit
                //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                //columnIndex++;
                //// U
                //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.nextInspecition", lang, translations); // next_visit
                //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                //columnIndex++;

                if (equipmenntAsMachine)
                {
                    // V
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.pnr", lang, translations); // pnr
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                    // W
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.equipmentCategory", lang, translations); // categoryid
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                    // X
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.modelDetail", lang, translations); // model_details
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                    // Y
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.location", lang, translations); // location
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                    // Z
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.hourmeter", lang, translations); // hourmeter
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                    // AA
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.year", lang, translations); // year
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                    // AB
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.swl", lang, translations); // swl
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                    // AC
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.deactivateNotification", lang, translations); // deactivatenotification
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                }
                else
                {
                    // V
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.settings.refrigerant", lang, translations); // refrigerant_id
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                    // W
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.refrigerantVolume", lang, translations); // refrigerant_volume
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                    // X
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.refrigerantPerformance", lang, translations); // cooling_performance
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                    // Y
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.heatPerfromance", lang, translations); // heat_performance
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                    // Z
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.GWP", lang, translations); // gwp
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                    // AA
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.CO2", lang, translations); // co2
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                    // AB
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.refrigerant.LDS", lang, translations); // co2
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                    // AC
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.refrigerant.HLS", lang, translations); // co2
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                    // AD
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.warrantyUntil", lang, translations); // warrenty_due
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                    // AE
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.installed", lang, translations); // install_date
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                    // AF
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.leakInterval", lang, translations); // leakinterval
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                    // AG
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.placement", lang, translations); // unit_placement
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                    // AH
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.serviceAgreement", lang, translations); // isserviceagreement
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                    // AH
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.airVolumeSupply", lang, translations); // isserviceagreement
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                    // AI
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.airVolumeDeduction", lang, translations); // isserviceagreement
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                }

                if (equipmentDetails != null && equipmentDetails.Any())
                {
                    foreach (var equipmentDetail in equipmentDetails) 
                    {
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentDetail.Name;
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                        columnIndex++;
                    }
                }

                if (inspectionTypes != null && inspectionTypes.Any())
                {

                    foreach (var inspectionType in inspectionTypes)
                    {
                        // add the inspection type at previous row
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row-1}"].Value = inspectionType.Name;
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row-1}"].Style.Font.Bold = true;
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row - 1}:{Constants.EXCEL_COLUMNS[columnIndex + 2]}{row - 1}"].Merge = true;

                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.lastVisit", lang, translations);
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                        columnIndex++;

                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.nextInspecition", lang, translations);
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                        columnIndex++;

                        if (isDefaultInspection)
                        {
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.settings.equipmentStatus", lang, translations);
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                            columnIndex++;
                        }

                    }
                }

                var totalColumncount = columnIndex;

                // loop the equipments
                foreach (var item in list)
                {
                    var equipmentObj = equipments.FirstOrDefault(x => x.Id == item.Id);

                    if (equipmentObj != null)
                    {
                        var equipmentRefrigerentDetails = allEquipmentRefrigerentDetails.Where(x => x.EquipmentId == equipmentObj.Id).ToList();

                        var circleCount = equipmentRefrigerentDetails.Count;

                        var equipmentRowsCount = circleCount > 1 ? circleCount : 1;

                        for (int i = 0; i < equipmentRowsCount; i++)
                        {
                            row++;
                            columnIndex = 0;
                            // A
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Id;
                            columnIndex++;
                            // B
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Customer_Custom_Number != null && item.Customer_Custom_Number > 0 ? item.Customer_Custom_Number.ToString() : String.Empty;
                            columnIndex++;
                            // C
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Customer_Name ?? String.Empty;
                            columnIndex++;
                            // D
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Customer_Phone ?? String.Empty;
                            columnIndex++;
                            // E
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Customer_Email ?? String.Empty;
                            columnIndex++;

                            if (hasFacilityAddress)
                            {
                                // F
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Building_Id;
                                columnIndex++;

                                // G
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Building_Name;
                                columnIndex++;
                            }

                            //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Building_Id;
                            // columnIndex++;
                            // worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.checklist_id;
                            //columnIndex++;

                            // F
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Number ?? String.Empty;
                            columnIndex++;
                            // G
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Machine ?? String.Empty;
                            columnIndex++;
                            // H
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Type_Name ?? String.Empty;
                            columnIndex++;
                            // I
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Fabricate_Name ?? String.Empty;
                            columnIndex++;
                            // J
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Model_Name ?? String.Empty;
                            columnIndex++;
                            // K
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Serial_Number ?? String.Empty;
                            columnIndex++;
                            // L
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Barcode ?? String.Empty;
                            columnIndex++;
                            // M
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.ServiceInterval ?? 0;
                            columnIndex++;
                            //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Last_Visit != null ? item.Last_Visit.Value.ToString("dd.MM.yyyy") : String.Empty;
                            //columnIndex++;
                            // N
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Status_Name ?? string.Empty;
                            columnIndex++;
                            // O
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.IsActive ?? false;
                            columnIndex++;
                            // P
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.AvailableForRental;
                            columnIndex++;
                            // Q
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Info ?? String.Empty;
                            columnIndex++;
                            // R
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Comment ?? String.Empty;
                            columnIndex++;
                            // S
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.FollowUp != null ? item.FollowUp.Value.ToString("dd.MM.yyyy") : String.Empty;
                            columnIndex++;
                            //
                            //item.CalculatedNextVisitDate = item.Next_Visit;
                            //item.CalculatedLastVisitDate = item.Last_Visit;

                            //item.CalculatedLastVisitDate = item.CalculatedLastVisitDate == null ? item.LastService : item.CalculatedLastVisitDate;
                            //if (item.CalculatedNextVisitDate == null && item.CalculatedLastVisitDate != null)
                            //{
                            //    item.CalculatedNextVisitDate = item.CalculatedLastVisitDate.Value.AddMonths(item.ServiceInterval ?? 0);
                            //}

                            //// T
                            //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.CalculatedLastVisitDate != null ? item.CalculatedLastVisitDate.Value.ToString("dd.MM.yyyy") : String.Empty;
                            //columnIndex++;
                            //// U
                            //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.CalculatedNextVisitDate != null ? item.CalculatedNextVisitDate.Value.ToString("dd.MM.yyyy") : String.Empty;
                            //columnIndex++;

                            if (equipmenntAsMachine)
                            {
                                // V
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Pnr;
                                columnIndex++;
                                // W
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Category_Name ?? String.Empty;
                                columnIndex++;
                                // X
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Model_Details ?? String.Empty;
                                columnIndex++;
                                // Y
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Location ?? String.Empty;
                                columnIndex++;
                                // Z
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.HourMeter;
                                columnIndex++;
                                // AA
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Year;
                                columnIndex++;
                                // AB
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Swl ?? String.Empty;
                                columnIndex++;

                                //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Responsible_Id;
                                //columnIndex++;
                                // AC
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.DeactivateNotification ?? false;
                                columnIndex++;

                            }
                            else
                            {
                                EquipmentRefrigerantDetail equipmentRefrigerentDetailRow = null;

                                string refrigenrentName = string.Empty;

                                if (equipmentRefrigerentDetails.Any())
                                {
                                    equipmentRefrigerentDetailRow = equipmentRefrigerentDetails[i];
                                    if (equipmentRefrigerentDetailRow != null)
                                    {
                                        var refrigerentObj = allRefrigerents.FirstOrDefault(x => x.Id == equipmentRefrigerentDetailRow.Refrigerant_Id);
                                        if (refrigerentObj != null)
                                        {
                                            refrigenrentName = refrigerentObj.Name;
                                        }
                                    }
                                }

                                // V
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = refrigenrentName;
                                columnIndex++;
                                // W
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = (equipmentRefrigerentDetailRow?.Refrigerant_Volume ?? 0);
                                columnIndex++;
                                // X
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentRefrigerentDetailRow?.Cooling_Performance ?? String.Empty;
                                columnIndex++;
                                // Y
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentRefrigerentDetailRow?.Heat_Performance ?? String.Empty;
                                columnIndex++;
                                // Z
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentRefrigerentDetailRow?.GWP;
                                columnIndex++;
                                // AA
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentRefrigerentDetailRow?.CO2;
                                columnIndex++;
                                // AB
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentRefrigerentDetailRow?.LDS;
                                columnIndex++;
                                // AC
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentRefrigerentDetailRow?.HLS;
                                columnIndex++;
                                // AD
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Warrenty_Due != null ? equipmentObj.Warrenty_Due.Value.ToString("dd.MM.yyyy") : String.Empty;
                                columnIndex++;
                                // AE
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Install_Date != null ? equipmentObj.Install_Date.Value.ToString("dd.MM.yyyy") : String.Empty;
                                columnIndex++;
                                // AF
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.LeakInterval;
                                columnIndex++;
                                // AG
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Unit_Placement ?? String.Empty;
                                columnIndex++;
                                // AH
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.IsServiceAgreement ?? false;
                                columnIndex++;
                                // AH
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.AirVolume_Supply;
                                columnIndex++;
                                // AI
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.AirVolume_Deduction;
                                columnIndex++;
                            }

                            if (equipmentDetails != null && equipmentDetails.Any())
                            {
                                var currentEquipmentDetailTypes = equipmentDetailTypes.Where(x => x.EquipmentId == equipmentObj.Id);
                                if (currentEquipmentDetailTypes != null && currentEquipmentDetailTypes.Any())
                                {
                                    foreach (var equipmentDetail in equipmentDetails)
                                    {
                                        var currentEquipmentDetailType = currentEquipmentDetailTypes.FirstOrDefault(x => x.EquipmentDetailId == equipmentDetail.Id);
                                        if (currentEquipmentDetailType != null)
                                        {
                                            var currentEquipmentDetailTypeValue = getEquipmentDetailValue(equipmentDetail, currentEquipmentDetailType);
                                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = currentEquipmentDetailTypeValue;
                                        }
                                        columnIndex++;
                                    }
                                }
                            }

                            if (inspectionTypes != null && inspectionTypes.Any())
                            {
                                var inspectionDetailsFromPagintion = new List<EquipmentInspectionDetailPaginationViewModel>();
                                try
                                {
                                    inspectionDetailsFromPagintion = JsonConvert.DeserializeObject<List<EquipmentInspectionDetailPaginationViewModel>>(item.InspectionTypes);
                                } catch
                                {
                                    inspectionDetailsFromPagintion = new List<EquipmentInspectionDetailPaginationViewModel>();
                                }

                                if (inspectionDetailsFromPagintion != null && inspectionDetailsFromPagintion.Any())
                                {
                                    foreach (var inspectionType in inspectionTypes)
                                    {
                                        var currentEquipmentInspectionType = inspectionDetailsFromPagintion.FirstOrDefault(x => x.InspectionTypeId == inspectionType.Id);
                                        if (currentEquipmentInspectionType != null)
                                        {
                                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = currentEquipmentInspectionType.CalculatedLastVisitDate != null ? currentEquipmentInspectionType.CalculatedLastVisitDate.Value.ToString("dd.MM.yyyy") : String.Empty;
                                            columnIndex++;

                                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = currentEquipmentInspectionType.CalculatedNextVisitDate != null ? currentEquipmentInspectionType.CalculatedNextVisitDate.Value.ToString("dd.MM.yyyy") : String.Empty;
                                            columnIndex++;

                                            if (isDefaultInspection)
                                            {
                                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = currentEquipmentInspectionType.Status;
                                                columnIndex++;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }

                }

                for (int i = 1; i <= totalColumncount + 1; i++)
                {
                    worksheet.Column(i).AutoFit();
                }

                package.Save();
            }

            return filePath;
        }

        private string getEquipmentDetailValue(EquipmentDetail equipmentDetail, EquipmentDetailType equipmentDetailType)
        {
            var value = string.Empty;

            if (equipmentDetail != null && equipmentDetailType != null)
            {
                if (equipmentDetail.InputType == "text")
                {
                    value = equipmentDetailType.Text ?? string.Empty;
                } 
                else if (equipmentDetail.InputType == "number")
                {
                    if (equipmentDetailType.NumericValue != null)
                    {
                        value = equipmentDetailType.NumericValue.ToString();
                    }
                } else if (equipmentDetail.InputType == "select")
                {
                    value = equipmentDetailType.OptionValue ?? string.Empty;
                    if (!string.IsNullOrEmpty(value))
                    {
                        var options = new List<EquipmentDetailSelectOption>();
                        try
                        {
                            options = JsonConvert.DeserializeObject<List<EquipmentDetailSelectOption>>(equipmentDetail.Options);
                            if (options != null && options.Any())
                            {
                                var selectedOption = options.FirstOrDefault(x => x.value == value);
                                if (selectedOption != null)
                                {
                                    value = selectedOption.label;
                                }
                            }
                        }
                        catch
                        {

                        }
                    }
                }
            }

            return value;
        }
    }
}
