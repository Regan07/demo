using Avalia.Urdal.Extensions;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Models
{
    public class CommonSettingForInvoiceRendering
    {
        public virtual int Id { get; set; }
        public virtual int? Lock_Month_On { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? Mininum_Hours { get; set; }
        public virtual string OrganizationNumber { get; set; }
        public virtual string PartyIdentification { get; set; }
        public virtual string PartyName { get; set; }
        public virtual string StreetName { get; set; }
        public virtual string CityName { get; set; }
        public virtual string CountryIdentificationCode { get; set; }
        public virtual string PostalZone { get; set; }
        public virtual string ContactName { get; set; }
        public virtual string ContactTelephone { get; set; }
        public virtual string ContactEmail { get; set; }
        public virtual string Company_Information { get; set; }
        public virtual string Post_Address { get; set; }
        public virtual string VAT { get; set; }
        public virtual string Standard_Invoice_Text { get; set; }
        public virtual string Report_Logo { get; set; }
        public virtual string WebSite_Url { get; set; }
        public virtual string Company_Day_Start_Time { get; set; }
        public virtual string Company_Day_End_Time { get; set; }
        public virtual bool? HasProjectModule { get; set; }
        public virtual string Admin_Message { get; set; }
        public virtual bool? Show_Admin_Message { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? Default_Break_Hour { get; set; }
        public virtual string CaseBusiness { get; set; }
        public virtual string CaseBusinessDepartment { get; set; }
        public virtual string CertificationBody { get; set; }
        public virtual string OrganizationNumberPostFix { get; set; }
        public virtual string CertificateCategory { get; set; }
        public virtual string CertificateNumber { get; set; }
        public virtual string Responsible { get; set; }
        public virtual string Admin_Message_For_Deviation { get; set; }
        public virtual string Standard_Invoice_Text_English { get; set; }
        public virtual string MachineChecklistFooter_InspectorSignature { get; set; }
        public virtual string MachineChecklistFooter_ResponsibleSignature { get; set; }
        public virtual string MachineChecklistFooter_CustomerSignature { get; set; }
        public virtual string MachineChecklistFooter_Description { get; set; }
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? Mininum_Hours_To_Break { get; set; }
        public virtual bool? AutoStartChecklist_WhenInspectionOpen { get; set; }
    }
}
