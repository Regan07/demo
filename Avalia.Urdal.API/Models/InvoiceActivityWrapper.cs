using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Models
{
    public class InvoiceActivityWrapper
    {
    }

    public class InvoiceActivityReportResult : InvoiceActivity
    {
        public string UserInitial { get; set; }
        public int? InvoiceNumber { get; set; }
        public int InvoiceType { get; set; }
        public int OrderId { get; set; }
        public string OrderSharePointId { get; set; }
        public int? OrderResponsibleId { get; set; }
        public string OrderParticipant { get; set; }
    }

    public class InvoiceActivityReportFilter
    {
        public string Search { get; set; }
        public int Type { get; set; }
        public DateTime? Start { get; set; }
        public DateTime? End { get; set; }
    }
    public class KidNumberStringObject
    {
        public string KidNumber { get; set; }
    }
}
