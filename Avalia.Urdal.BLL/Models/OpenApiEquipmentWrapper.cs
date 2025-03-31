using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using System;
using System.Collections.Generic;

namespace Avalia.Urdal.BLL.Models
{
    public class OpenApiEquipmentWrapper
    {
    }

    public class OpenApiInvoiceResponseModel
    {
        public Invoice Invoice { get; set; }
        public IEnumerable<InvoiceItem> InvoiceItems { get; set; }
    }

    public class OpenApiAuthorizationModel
    {
        public string Secret { get; set; }
        public string Domain { get; set; }
    }

    public class SharePointParentIdsWithOpenApiAuthorizationModel : OpenApiAuthorizationModel
    {
        public List<string> ParentIds { get; set; }
    }

    public class OpenApiEquipmentRequestModel : OpenApiAuthorizationModel
    {
        public string Barcode { get; set; }
    }

    public class OpenApiEquipmentResponseModel : EquipmentDetailViewModel
    {
        public string Domain_Logo { get; set; }
        public DateTime? Next_Visit { get; set; }
        public DateTime? Last_Visit { get; set; }
        public bool? Equipment_As_Machine { get; set; }
        public int? Last_Visit_By { get; set; }
        public string Last_Visit_By_Name { get; set; }
        public bool? NotUsingSharePoint { get; set; }
        public bool HasDocuments { get; set; }
        public IEnumerable<EquipmentDetail> Details { get; set; }
        public IEnumerable<EquipmentDetailType> DetailTypes { get; set; }

        public IEnumerable<RelatedEquipmentType> RelatedTypes { get; set; }
        public IEnumerable<RelatedEquipmentParts> RelatedParts { get; set; }//
        public IEnumerable<EquipmentInspectionDetailViewModelWithLastReportLink> InspectionDetails { get; set; }
        public string InspectionCompanyName { get; set; }
        public string InspectionCompanyLogo { get; set; }
        public string CommonSetting_CertificationBody { get; set; }
    }

    public class RentalEquipmentModelView : OpenApiEquipmentRequestModel
    {
        public List<RentalEquipmentAndProducts> RentalAndProducts { get; set; }
    }

    public class EquipmentInspectionDetailViewModelWithLastReportLink : EquipmentInspectionDetailViewModel
    {
        public string AzurePath { get; set; }
        public string SharePointId { get; set; }
    }
}
