using Avalia.Urdal.DAL.Models;

namespace Avalia.Urdal.BLL.Models
{
    public class ReginnInspectionReport_Response
    {
        public string session_id { get; set; }
        public DateTime session_expires_ts { get; set; }
        public ReginnInspectionReport_Result result { get; set; }
    }

    public class ReginnInspectionReport_Result
    {
        public string result_state { get; set; }
        public string result_timer { get; set; }
        public int result_total { get; set; }
        public ReginnInspectionReport_Result_Data result_data { get; set; }
    }

    public class ReginnInspectionReport_Result_Data
    {
        public string files_list_total { get; set; }
        public List<ReginnInspectionReport_File> files_list { get; set; }
    }

    public class ReginnInspectionReport_File
    {
        public string sha1_checksum { get; set; }
        public ReginnInspectionReport_File_Data file_data { get; set; }
    }

    public class ReginnInspectionReport_File_Data
    {
        public string name { get; set; }
        public string type { get; set; }
        public long size { get; set; }
        public string base64 { get; set; }
    }

    public class ReginnInspectionReport_Update_Data
    {
        public string inspectionUuid { get; set; }
        public string Sha1Checksum { get; set; }
        public ReginnInspectionReport_File_Data fileObject { get; set; }
    }
}