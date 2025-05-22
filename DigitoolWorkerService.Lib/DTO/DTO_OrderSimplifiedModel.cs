using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitoolService.Lib.DTO
{
    public class DTO_OrderSimplifiedModel : DTO_Identity
    {
        public virtual int? Number { get; set; }
        public virtual string Name { get; set; }
        public virtual DateTime? StartDate { get; set; }
        public virtual int? Status { get; set; }
        public virtual int? Type_Id { get; set; }
    }

    public class DTO_OrderSimpliedModelWithRentalInvoicePeriod : DTO_Identity
    {
        public virtual string RentalInvoicePeriod { get; set; }
    }


    public class DTO_OrderSimplifiedModelWithCustomerInfo : DTO_OrderSimplifiedModel
    {
        public virtual string CustomerEmail { get; set; }
        public virtual string CustomerPhone { get; set; }
        public virtual string CustomerPhone_Dialcode { get; set; }
    }

    public class DTO_OrderSimplifiedModelWithProjectRef : DTO_OrderSimplifiedModel
    {
        public virtual int? Project_Id { get; set; }
        public virtual bool? IsMainOrder { get; set; }
        public virtual int? ProjectLead_Id { get; set; }
    }

    public class DTO_OrderSimplifiedModelWithEstimationProps : DTO_OrderSimplifiedModelWithProjectRef
    {
        public virtual decimal? HoursEstimation { get; set; }
        public virtual bool NotifyWhenHoursReach { get; set; }
        public virtual decimal? HoursNotifyPercentage { get; set; }
        public virtual decimal? SumEstimation { get; set; }
        public virtual decimal? SumNotifyPercentage { get; set; }
        public virtual bool NotifyWhenSumReach { get; set; }
    }

    public class DTO_OrderSimplifiedModelWithVismaSync : DTO_OrderSimplifiedModelWithCustomerInfo
    {
        public virtual string VismaBusiness_Id { get; set; }
        public virtual int? Contact_Id { get; set; }
        public virtual int CustomerId { get; set; }
        public virtual int? Responsible_Id { get; set; }
        public virtual int? ProjectLead_Id { get; set; }
        public virtual string Your_Reference { get; set; }
        public virtual int? InvoiceCurrencyId { get; set; }
        public virtual string Address { get; set; }
    }

}
