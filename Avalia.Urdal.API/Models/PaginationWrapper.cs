using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Models
{
    public class PaginationWrapper
    {
        public class PaginationResponse<T>
        {
            public List<T> items { get; set; }
            public int total { get; set; }
        }

        public class PaginationRequest
        {
            public bool descending { get; set; }
            public int page { get; set; }
            public int rowsPerPage { get; set; }
            public string sortBy { get; set; }
            public string search { get; set; }
        }

        public class BuildingPaginationRequest : PaginationRequest 
        {
            public DateTime? From_Date { get; set; }
            public DateTime? To_Date { get; set; }
            public int? ZipFrom { get; set; }
            public int? ZipTo { get; set; }
        }

        public class OrderPaginationRequest : PaginationRequest
        {
            public int CustomerId { get; set; }
            public List<int> ResponsibleId { get; set; }
            public int ProjectLeadId { get; set; }
            public int TypeId { get; set; }
            public List<int> Status { get; set; }
            public int? ZipFrom { get; set; }
            public int? ZipTo { get; set; }
            public DateTime? DateFrom { get; set; }
            public DateTime? DateTo { get; set; }
        }

        public class ProductPaginationRequest : PaginationRequest
        {
            public int TypeId { get; set; }
            public int GroupId { get; set; }
            public int SupplierId { get; set; }
        }

        public class EquipmentPaginationRequest : PaginationRequest
        {
            public int? Customer_Id { get; set; }
            public int? Order_Id { get; set; }
            public DateTime? From_Date { get; set; }
            public DateTime? To_Date { get; set; }
            public int? Building_Id { get; set; }
            public bool? ServiceAgreement { get; set; }
            public int? PlannedFilter { get; set; }//1-unplanned, 2-planned in 3 months
            public int? ZipFrom { get; set; }
            public int? ZipTo { get; set; }
            public DateTime? Followup_From { get; set; }
            public DateTime? Followup_To { get; set; }
        }
        public class ToDoPaginationRequest : PaginationRequest
        {
         
        }
        public class OfferPaginationRequest : PaginationRequest
        {
            public int CustomerId { get; set; }
            public List<int> Status { get; set; }
        }

    }
}
