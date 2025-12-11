using Avalia.Urdal.Extensions;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO.Projections
{
    public class DTO_OrderSimplifiedModel : DTO_IdEntity
    {
        public virtual int CustomerId { get; set; }
        public virtual int? Number { get; set; }
    }

    public class DTO_OrderSimplifiedModelWithPowerOfficeId : DTO_OrderSimplifiedModel
    {
        public virtual string PowerOfficeId { get; set; }
    }

    public class DTO_OrderSimplifiedModelWithStoreSales : DTO_IdEntity
    {
        public virtual bool? StoreSales { get; set; }
    }

    public class DTO_OrderSimplifiedModelWithCurrencyId : DTO_IdEntity
    {
        public virtual int? InvoiceCurrencyId { get; set; }
    }

    public class DTO_OrderSimplifiedModelWithName : DTO_OrderSimplifiedModel
    {
        public virtual string Name { get; set; }
        public virtual int? InvoiceCurrencyId { get; set; }
    }

    public class DTO_OrderSimplifiedModelWithProjectId : DTO_OrderSimplifiedModelWithName
    {
        public virtual int? Project_Id { get; set; }
    }

    public class DTO_OrderSimplifiedModelWithProjectIdAndStatus : DTO_OrderSimplifiedModelWithProjectId
    {
        public virtual int? Status { get; set; }
    }

    public class DTO_OrderSimplifiedModelWithNameAndResponsibleAndParticipantState : DTO_OrderSimplifiedModelWithName
    {
        public virtual string Responsible_Status { get; set; }
        public virtual string Participant_Status { get; set; }
    }

    public class DTO_OrderSimplifiedModelWithParticipantsAndSharePointId : DTO_OrderSimplifiedModelWithProjectIdAndStatus
    {
        public virtual int? ProjectLead_Id { get; set; }
        public virtual int? Responsible_Id { get; set; }
        public virtual string Participant { get; set; }
        public virtual string SharePoint_Id { get; set; }
        public virtual int? DepartmentId { get; set; }
    }

    public class DTO_OrderSimplifiedModelWithNameAndResponsible : DTO_OrderSimplifiedModelWithName
    {
    }

    public class DTO_OrderSimplifiedModelForSosResponse : DTO_OrderSimplifiedModelWithName
    {
        public virtual int? Responsible_Id { get; set; }
        public virtual DateTime? Created_On { get; set; }
        public virtual int? Status { get; set; }
    }

    public class DTO_OrderSimplifiedModelWithParticipantsAndSharePointIdAndTypeId : DTO_OrderSimplifiedModelWithParticipantsAndSharePointId
    {
        public virtual int? Type_Id { get; set; }
    }

    public class DTO_OrderSimplifiedModelWithParticipantsAndSharePointIdAndTypeIdAndYourReference : DTO_OrderSimplifiedModelWithParticipantsAndSharePointIdAndTypeId
    {
        public virtual string Your_Reference { get; set; }
    }

    public class DTO_OrderSimplifiedModelWithParticipantsAndSharePointIdAndCustomerEmailAndPaymentMethod : DTO_OrderSimplifiedModelWithParticipantsAndSharePointId
    {
        public virtual string CustomerEmail { get; set; }
        public virtual int? PaymentMethod { get; set; }
    }

    public class DTO_OrderSimplifiedModelWithParticipantsAndSharePointIdAndCustomerEmailAndPaymentMethodAndInvoiceRef : DTO_OrderSimplifiedModelWithParticipantsAndSharePointIdAndCustomerEmailAndPaymentMethod
    {
        public virtual string InvoiceReference { get; set; }
        public virtual int? Payment_Term { get; set; }
    }

    public class DTO_OrderSimplifiedModelWithParticipantsAndSharePointIdAndTypeIdAndStartDate : DTO_OrderSimplifiedModelWithParticipantsAndSharePointIdAndTypeId
    {
        public virtual DateTime? StartDate { get; set; }

        public virtual DateTime? EndDate { get; set; }
    }

    public class DTO_OrderSimplifiedModelForOrderReport : DTO_OrderSimplifiedModelWithParticipantsAndSharePointIdAndTypeIdAndStartDate
    {
        public virtual bool? IsHourlyBased { get; set; }
        public virtual string Main_Order_Id { get; set; }
        public virtual int? Standard_Id { get; set; }
        public virtual DateTime? Created_On { get; set; }
        public virtual int? Created_By { get; set; }
        public virtual int? Category_Id { get; set; }
        public virtual int? FieldOfExpertiseId { get; set; }
    }


    public class DTO_OrderSimplifiedModelWithStartAndEndDate : DTO_OrderSimplifiedModel
    {
        public virtual DateTime? StartDate { get; set; }
        public virtual DateTime? EndDate { get; set; }
    }
    public class DTO_OrderPropertiesForBudgetModel : DTO_IdEntity
    {
        public virtual int? Project_Id { get; set; }

        public virtual bool? IsHourlyBased { get; set; }
    }
    public class DTO_InvoicePropertiesForBudgetModel : DTO_IdEntity
    {
        public virtual DateTime? Invoice_Date { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? Total_Sum { get; set; }
    }

    public class DTO_OrderlinePropertiesForBudgetModel : DTO_IdEntity
    {
        public virtual int Entry_Type { get; set; }
        public virtual DateTime? Created_On { get; set; }
        public virtual int Entry_Id { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? Cost { get; set; }
    }
    public class DTO_ProjectPropertiesForBudgetModel : DTO_IdEntity
    {
        public int? ProjectLead_Id { get; set; }
        public int Number { get; set; }
        public string Name { get; set; }
    }
    public class DTO_HourPropertiesForBudgetModel : DTO_IdEntity
    {
        public virtual DateTime? Start_Date { get; set; }
        public virtual int? Order_Id { get; set; }
        public virtual int? Work_Id { get; set; }
        public virtual int? User_Id { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? To_Invoice { get; set; }
    }

    public class DTO_OrderSimplifiedModelWithCustomerAndInvoiceTo : DTO_IdEntity
    {
        public virtual int CustomerId { get; set; }
        public virtual string OrderEarningAndDiscountAndSaleTypeFrom { get; set; }
        public virtual int InvoiceTo { get; set; }
    }
}
