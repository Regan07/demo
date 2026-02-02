using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO.Projections
{
    public class DTO_CustomerSimplifiedModel : DTO_IdEntity
    {
        public virtual string Name { get; set; }
    }

    public class DTO_CustomerSimpliedModelWithPaymentTerm : DTO_CustomerSimplifiedModel
    { 
        public virtual int? PaymentTerm { get; set; }
        public virtual string Email { get; set; }
        public virtual string Invoice_Email { get; set; }
    }
    public class DTO_CustomerSimplifiedModelWithCity : DTO_CustomerSimplifiedModel
    {
        public virtual string City { get; set; }
    }

    public class DTO_CustomerSimplifiedModelWithCurrencyId : DTO_IdEntity
    {
        public virtual int? CurrencyId { get; set; }
        public virtual string Name { get; set; }
    }

    public class DTO_CustomerSimplifiedModelWithCustomNumber : DTO_IdEntity
    {
        public virtual int? Custom_Number { get; set; }
        public virtual int? Supplier_Number { get; set; }
    }

    public class DTO_CustomerSimplifiedModelWithNameAndCustomNumber : DTO_CustomerSimplifiedModel
    {
        public virtual int? Custom_Number { get; set; }
    }

    public class DTO_CustomerSimplifiedModelWithPhone : DTO_CustomerSimplifiedModel
    {
        public virtual string Phone { get; set; }
        public virtual string Email { get; set; }
        public virtual string Phone_Dialcode { get; set; }
    }

    public class DTO_CustomerSimplifiedModelWithLanguage : DTO_CustomerSimplifiedModel
    {
        public virtual string Language { get; set; }
    }
    public class DTO_CustomerSimplifiedModelWithAndEmailAndCurrencyId : DTO_CustomerSimplifiedModelWithLanguage
    {
        public virtual string Email { get; set; }
        public virtual int? CurrencyId { get; set; }
    }

    public class DTO_CustomerSimplifiedModelWithTripletexId : DTO_CustomerSimplifiedModel
    {
        public virtual string Tripletex_Id { get; set; }
    }

    public class DTO_CustomerSimplifiedModelWithTwentyFour7Id : DTO_CustomerSimplifiedModel
    {
        public virtual long? TwentyFour7Id { get; set; }
    }

    public class DTO_CustomerSimplifiedModelWithShopboxId : DTO_CustomerSimplifiedModel
    {
        public virtual int? Shopbox_Id { get; set; }
    }
    public class DTO_CustomerSimplifiedModelWithExternalId : DTO_CustomerSimplifiedModel
    {
        public virtual string External_Id { get; set; }
    }

    public class DTO_CustomerSimplifiedModelWithPriority : DTO_IdEntity
    {
        public virtual int? Priority { get; set; }
        public virtual bool? GlobalSettingForMarginAndDiscount { get; set; }
    }

    public class DTO_CustomerSimplifiedModelWithVismaBusniess : DTO_CustomerSimplifiedModelWithPhone
    {
        public virtual string VismaBusiness_Id { get; set; }
        public virtual int? VismaBusiness_Associate_Id { get; set; }
    }
    public class DTO_CustomerSimplifiedModelWithShopifyId : DTO_CustomerSimplifiedModelWithPhone
    {
        public virtual int? Priority { get; set; }
        public virtual long? ShopifyId { get; set; }
    }
}
