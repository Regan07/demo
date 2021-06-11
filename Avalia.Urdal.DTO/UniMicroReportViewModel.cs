using System;
using System.Collections.Generic;
using System.Text;

namespace Avalia.Urdal.DTO
{
    public class UniMicroReportViewModel
    {
        public int Id { get; set; }
        public DateTime From_Date { get; set; }
        public DateTime Till_Date { get; set; }
        public DateTime Updated_On { get; set; }
        public int Updated_By { get; set; }
        public string Created_By_Name { get; set; }
        public int? Status { get; set; }
        public DateTime? Sent_On { get; set; }
    }
}
