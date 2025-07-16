using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO
{

    public class PaginationResponse<T>
    {
        public IEnumerable<T> items { get; set; }
        public int total { get; set; }
        public bool HasNextPage { get; set; }
    }

    public class PaginationRequestForTicketWrapper
    {
        public bool descending { get; set; }
        public int page { get; set; }
        public int rowsPerPage { get; set; }
        public string sortBy { get; set; }
        public string search { get; set; }
        public int Skip { get; set; } = 0;
        public int Limit { get; set; } = 0;
        public int DashboardId { get; set; } = 0;
        public string UserId { get; set; }
        public string GroupId { get; set; }
    }
    public class TimeLinePaginationRequest : PaginationRequestForTicketWrapper
    {
        public int FilterBy { get; set; } // 0 - all, 1 - timeline, 2 - comments
        public string ModuleId { get; set; }
        public string RecordId { get; set; }
    }
    public class TicketPaginationRequest : PaginationRequestForTicketWrapper
    {
        public int? mailbox { get; set; }
        public List<int?> status { get; set; }
        public List<int?> customerids { get; set; }
        public int? assignedto { get; set; }
        public int? priority { get; set; }
        public int? category { get; set; }
        public bool? unread { get; set; }
        public int type { get; set; }//0-all, 1-ticket, 2-task
    }
    public class AppNotificationFilterModel
    {
        public int Skip { get; set; } = 0;
        public int Limit { get; set; } = 0;
    }
}
