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
    }
}
