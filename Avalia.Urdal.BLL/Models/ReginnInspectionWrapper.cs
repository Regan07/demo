using Avalia.Urdal.DAL.Models;

namespace Avalia.Urdal.BLL.Models
{
    public class ReginnInspection_Response
    {
        public string session_id { get; set; }
        public DateTime session_expires_ts { get; set; }
        public ReginnInspection_Result result { get; set; }
    }

    public class ReginnInspection_Result
    {
        public string result_state { get; set; }
        public string result_timer { get; set; }
        public int result_total { get; set; }
        public ReginnInspection_Result_Data result_data { get; set; }
    }

    public class ReginnInspection_Result_Data
    {
        public string result_data_source_total { get; set; }
        public string inspection_result_total { get; set; }
        public List<ReginnInspection_Inspection_Result> inspection_list { get; set; }
    }

    public class ReginnInspection_Inspection_Result
    {
        public string inspection_uuid { get; set; }
        public string inspection_timestamp_created { get; set; }
        public string inspection_timestamp_finalized { get; set; }
        public string inspection_timestamp_next_inspection { get; set; }
        public bool inspection_status { get; set; }
        public string inspection_highest_fault { get; set; }
        public int inspection_machine_hour_counter { get; set; }
        public int inspection_machine_odometer_counter { get; set; }
        public string inspector_name { get; set; }
        public string inspector_company { get; set; }
        public string inspector_company_certification_number { get; set; }
        public string inspector_company_certification_authority { get; set; }
        public int machine_id { get; set; }
        public string machine_sr_registration_tag { get; set; }
        public string machine_internal_number { get; set; }
        public string machine_serial_number { get; set; }
        public string machine_make { get; set; }
        public string machine_model { get; set; }
        public string machine_ownership_enduser_name { get; set; }
    }

    public class ReginnInspection_Create_Data
    {
        public string highestFault { get; set; }
        public bool inspectionStatus { get; set; }
        public string inspectionStartedTimeTS { get; set; }
        public string inspectionFinalizedTimeTS { get; set; }
        public string nextInspectionTS { get; set; }
        public int machineHourCounter { get; set; }
        public string machineHourCounterTS { get; set; }
        public int odometerCounter { get; set; }
        public string odometerCounterTS { get; set; }
        public string inspectorFirstName { get; set; }
        public string inspectorLastName { get; set; }
        public string inspectionType { get; set; }
    }

    public class ReginnInspection_Update_Data
    {
        public string highestFault { get; set; }
        public bool inspectionStatus { get; set; }
        public string nextInspectionDateTS { get; set; }
        public int machineHourCounter { get; set; }
        public string machineHourCounterTS { get; set; }
        public int odometerCounter { get; set; }
        public string odometerCounterTS { get; set; }
        public string inspectorFirstName { get; set; }
        public string inspectorLastName { get; set; }
    }
}