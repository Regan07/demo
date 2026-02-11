using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Avalia.Urdal.Extensions;
using Avalia.Urdal.DTO.Projections;

namespace Avalia.Urdal.BLL.Models
{
    public class EquipmentViewModel : Equipment
    {
        public string Model_Name { get; set; }
        public string Fabricate_Name { get; set; }
    }

    public class CreateOrderModel : Order
    {
        public List<int> EquipmentIds { get; set; }
    }

    public class CreateOrderFromEquipmentsModel
    {
        public List<int> EquipmentIds { get; set; }
        public bool? IncludeProducts { get; set; }
        public int? OrderTypeId { get; set; }
        public int? WorkTypeId { get; set; }
        public bool? CreateInspection { get; set; }
        public bool? CreateOneOrderPerCustomer { get; set; }
        public DateTime? OrderStartDate { get; set; }

        // inspection
        public int? ControlTypeId { get; set; }
        public int? ResponsibleId { get; set; }
        public int? InspectionBy { get; set; }
        public int? OrderId { get; set; }
        public DateTime? InspectionDate { get; set; }
        public string Description { get; set; }
        public bool? SetOrderDateFromInspectionDue { get; set; }
        public bool? SetInspectionDateFromInspectionDue { get; set; }
    }

    public class EquipmentInspectionDetailPaginationViewModel
    {
        public int? InspectionTypeId { get; set; }
        public string InspectionTypeName { get; set; }
        public string Status { get; set; }
        public DateTime? CalculatedLastVisitDate { get; set; }
        public DateTime? CalculatedNextVisitDate { get; set; }
    }

    public class EquipmentSearchByBarCodeModel
    {
        public string Term { get; set; }
    }

    public class EquipmentDashbaordFilterModel
    {
        public List<int> OrderTypeIdsForOrderPricesChart { get; set; }
    }

    public class EquipmentDashbaordOrderPrices
    {
        public decimal Total_Cost { get; set; }
        public decimal Total_Ex_Vat { get; set; }
        public decimal Total_Incl_Vat { get; set; }
    }

    // First, create a validation result class to track issues
    public class ImportValidationResult
    {
        public List<ImportValidationError> Errors { get; set; } = new List<ImportValidationError>();
        public List<EquipmentWithRefrigerentDetail> ValidRows { get; set; } = new List<EquipmentWithRefrigerentDetail>();
    }

    public class ImportValidationError
    {
        public int RowNumber { get; set; }
        public string ColumnName { get; set; }
        public string ErrorMessage { get; set; }
        public string CellValue { get; set; }
    }

    public class EquipmentWithRefrigerentDetail : Equipment
    {
        public virtual int EquipmentId { get; set; }
        public virtual int CircleNo { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? LDS { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? HLS { get; set; }

        public Dictionary<string, string> DetailVales { get; set; }
        public Dictionary<string, EquipmentInspectionDetail> InspectionTypes { get; set; }
    }

    public class ParentEquipment
    {
        public virtual int Id { get; set; }
        public virtual string Number { get; set; }
        public virtual string Machine { get; set; }
        public virtual string Serial_Number { get; set; }
        //
        public string Model_Name { get; set; }
        public string Fabricate_Name { get; set; }
        public string CustomerName { get; set; }
    }
    public class EquipmentViewWithBuilding : Equipment
    {
        public ParentEquipment ParentEquipment { get; set; }
        public Building Building { get; set; }
        public User UpdatedByUser { get; set; }
        public bool IsDailyChecklistCreated { get; set; }
        public bool UserCanCreateInspection { get; set; }
        public int? CurrentUserDailyChecklistId { get; set; }
        public int? CurrentUserDailyChecklistStatus { get; set; }
        public string Model_Name { get; set; }
        public string Fabricate_Name { get; set; }
        public string CustomerEmail { get; set; }
        public string CustomerName { get; set; }
        //
        public IEnumerable<EquipmentInspectionDetailViewModel> InspectionDetails { get; set; }
        public int DefaultControlTypeId { get; set; }
        public int[] ServiceContractId { get; set; }
    }

    public class EquipmentSosTrackingResponse : DTO_EquipmentSosTrackingSimplifiedModel
    {
        public List<EquipmentSosTrackingOrderViewModel> Orders { get; set; }
        public string Customer_Name { get; set; }
        public virtual string Customer_Phone { get; set; }
        public virtual string Customer_Phone_Dialcode { get; set; }
    }

    public class EquipmentSosTrackingOrderViewModel : DTO_OrderSimplifiedModelForSosResponse
    {
        public virtual string Status_Color { get; set; }
        public virtual string Status_Name { get; set; }
    }
    public class EquipmentSosTriggeredModel
    {
        public string Sos_Data { get; set; }
    }



    public class EquipmentViewForRental
    {
        public virtual int Id { get; set; }
        public virtual int? Fabricate_Id { get; set; }
        public virtual string Number { get; set; }
        public virtual int? Model_Id { get; set; }
        public virtual string Serial_Number { get; set; }
        public virtual string Machine { get; set; }
        public virtual int? Pnr { get; set; }
        public virtual string Location { get; set; }
        public string Title { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal ProductSalePrice { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal ProductSalePrice_Month { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal ProductInsuranceRate { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal PriceInclInsuranceAndVat { get; set; }
        public string Fabricate_Name { get; set; }
        public string Model_Name { get; set; }
    }


    public class EquipmentProductWithInsurance : EquipmentProduct
    {
        public int? InsuranceProduct_Id { get; set; }
        public virtual string InsuranceProduct_CostType { get; set; }
        public virtual decimal? InsuranceProduct_Value { get; set; }
    }

    public class OrderRentalEquipmentProductWithInsurance : OrderRentalEquipmentProduct
    {
        public int? InsuranceProduct_Id { get; set; }
        public virtual string InsuranceProduct_CostType { get; set; }
        public virtual decimal? InsuranceProduct_Value { get; set; }
    }

    public class EquipmentViewWithChecklists
    {
        public EquipmentPaginationModel Equipment { get; set; }
        public List<EquipmentChecklistViewModel> Checklists { get; set; }
    }

    public class EquipmentCustomerSendSmsModel : SmsSendModel
    {
        public List<int> ids { get; set; }
        public string Body { get; set; }
        public List<string> Phone_Numbers { get; set; }
        public int? SmsTemplateId { get; set; }
    }

    public class EquipmentDetailSelectOption
    {
        public string value { get; set; }
        public string label { get; set; }
    }

    public class EquipmentDetailForCreateInspection
    {
        public int Id { get; set; }
        public string Number { get; set; }
        public string Serial_Number { get; set; }
        public string Machine { get; set; }
        public int? Checklist_Id { get; set; }
        public bool ChecklistIdExists { get; set; }
        public bool ControlTypeExists { get; set; }
    }

    public class ModuleHaveBookingRequest
    {
        public int EquipmentId { get; set; }
        public int CustomerId { get; set; }
        public int? FacilityId { get; set; }
        public string ZipCode { get; set; }
    }

    public class EquipmentRequestModel : Equipment
    {
        public int[] ServiceContractId { get; set; }

        public DigiQuipAssetWithAssetType DigiQuipAsset { get; set; }
    }
}
