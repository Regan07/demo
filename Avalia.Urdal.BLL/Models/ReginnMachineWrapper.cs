using Avalia.Urdal.DAL.Models;

namespace Avalia.Urdal.BLL.Models
{
    public class ReginnMachine_Response
    {
        public string Session_Id { get; set; }
        public DateTime Session_Expires_Ts { get; set; }
        public ReginnMachine_Result Result { get; set; }
    }

    public class ReginnMachine_Result
    {
        public string Result_State { get; set; }
        public string Result_Timer { get; set; }
        public int Result_Total { get; set; }
        public ReginnMachine_Result_Data Result_Data { get; set; }
    }

    public class ReginnMachine_Result_Data
    {
        public string Result_Data_Source_Total { get; set; }
        public string Machine_Results_Total { get; set; }
        public List<ReginnMachine_Machine_Result> Machine_Results { get; set; }
    }

    public class ReginnMachine_Machine_Result
    {
        public int Machine_Id { get; set; }
        public string Machine_Sr_Registration_Tag { get; set; }
        public List<ReginnMachine_Sr_Registration_Tag_History> Machine_Sr_Registration_Tag_History { get; set; }
        public string Machine_Serial_Number { get; set; }
        public string Machine_Vin_Number { get; set; }
        public string Machine_Internal_Number { get; set; }
        public int Machine_Category_Group_Type_Id { get; set; }
        public string Machine_Category_Group_Type_Name { get; set; }
        public int Machine_Category_Group_Id { get; set; }
        public string Machine_Category_Group_Name { get; set; }
        public int Machine_Category_Id { get; set; }
        public string Machine_Category_Name { get; set; }
        public int Machine_Manufacturer_Id { get; set; }
        public string Machine_Manufacturer_Name { get; set; }
        public int Machine_Model_Id { get; set; }
        public string Machine_Model_Name { get; set; }
        public string Machine_Certified_Class { get; set; }
        public string Machine_Manufactory_Year { get; set; }
        public string Machine_Motor_Serial_Number { get; set; }
        public int Machine_Hour_Counter { get; set; }
        public string Machine_Hour_Counter_Date { get; set; }
        public int Machine_Odometer_Counter { get; set; }
        public string Machine_Odometer_Counter_Date { get; set; }
        public string Machine_Emission_Classification { get; set; }
        public string Machine_Emission_Energy_Carrier { get; set; }
        public string Machine_Ce_Document_Present { get; set; }
        public ReginnMachine_Ownership Machine_Ownership_Legalowner { get; set; }
        public Dictionary<string, ReginnMachine_Ownership> Machine_Ownership_Rentalship { get; set; }
        public ReginnMachine_Ownership Machine_Ownership_Enduser { get; set; }
        public ReginnMachine_Inspection_Data Machine_Inspection_Data { get; set; }
    }

    public class ReginnMachine_Sr_Registration_Tag_History
    {
        public string Sr_Regtag_Identifier { get; set; }
        public string Sr_Regtag_Installation_Date { get; set; }
        public string Sr_Regtag_Replacement_Date { get; set; }
    }

    public class ReginnMachine_Ownership
    {
        public int? Id { get; set; }
        public string Name { get; set; }
        public string Vat_Id { get; set; }
    }

    public class ReginnMachine_Inspection_Data
    {
        public int Last_Finalized_Id { get; set; }
        public string Last_Finalized_Resulting_Status { get; set; }
        public string Last_Finalized_Next_Inspection_Date { get; set; }
    }

    // CREATE
    public class ReginnMachineCreate_MachineData
    {
        public string srRegistrationTag { get; set; }
        public string serialNumber { get; set; }
        public string vinNumber { get; set; }
        public string internalNumber { get; set; }
        public ReginnMachineCreate_ManufactoryData manufactoryData { get; set; }
        public string resellerOrgNr { get; set; }
        public string engineSerialNumber { get; set; }
        public string emissionStage { get; set; }
        public int hourCounter { get; set; }
        public string hourCounterDate { get; set; }
        public string svvRegistrationTag { get; set; }
        public string condemnedDate { get; set; }
        public string exportedDate { get; set; }
        public string commentaryNote { get; set; }
    }

    // UPDATE
    public class ReginnMachineUpdate_MachineData
    {
        public int machineId { get; set; }
        public string srRegistrationTag { get; set; }
        public string serialNumber { get; set; }
        public ReginnMachineCreate_MachineData machineData { get; set; }
    }

    public class ReginnMachineCreate_ManufactoryData
    {
        public string year { get; set; }
        public string full_date { get; set; }
        public ReginnMachineCreate_ModelData model_data { get; set; }
    }

    public class ReginnMachineCreate_ModelData
    {
        public int id { get; set; }
    }

    public class ReginnMachine_Get_Data
    {
        public int? machineId { get; set; }
        public string srRegistrationTag { get; set; }
        public string serialNumber { get; set; }
    }
}
