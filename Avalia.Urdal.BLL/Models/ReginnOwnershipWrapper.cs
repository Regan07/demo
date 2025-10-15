namespace Avalia.Urdal.BLL.Models
{
    public class ReginnOwnership_Response
    {
        public string Session_Id { get; set; }
        public DateTime Session_Expires_Ts { get; set; }
        public ReginnOwnership_Result Result { get; set; }
    }

    public class ReginnOwnership_Result
    {
        public string Result_State { get; set; }
        public string Result_Timer { get; set; }
        public int Result_Total { get; set; }
        public ReginnOwnership_Result_Data Result_Data { get; set; }
    }

    public class ReginnOwnership_Result_Data
    {
        public string Machine_Ownership_Results_Total { get; set; }
        public List<ReginnOwnership_Ownership_Result> Machine_Ownership_Results { get; set; }
        public string Machine_Rentalship_Results_Total { get; set; }
        public List<ReginnOwnership_Rentalship_Result> Machine_Rentalship_Results { get; set; }
        public string Machine_Usership_Results_Total { get; set; }
        public List<ReginnOwnership_Usership_Result> Machine_Usership_Results { get; set; }
    }

    public class ReginnOwnership_Ownership_Result
    {
        public int Ownership_Id { get; set; }
        public int Ownership_Entity_Id { get; set; }
        public string Ownership_Entity_Name { get; set; }
        public int Ownership_Machine_Id { get; set; }
        public string Ownership_From_Date { get; set; }
        public string Ownership_To_Date { get; set; }
    }

    public class ReginnOwnership_Rentalship_Result
    {
        public int Rentalship_Id { get; set; }
        public int Rentalship_Entity_Id { get; set; }
        public string Rentalship_Entity_Name { get; set; }
        public int Rentalship_Machine_Id { get; set; }
        public string Rentalship_From_Date { get; set; }
        public string Rentalship_To_Date { get; set; }
        public int Rentalship_Hierarchy_Position { get; set; }
    }

    public class ReginnOwnership_Usership_Result
    {
        public int Usership_Id { get; set; }
        public int Usership_Entity_Id { get; set; }
        public string Usership_Entity_Name { get; set; }
        public int Usership_Machine_Id { get; set; }
        public string Usership_From_Date { get; set; }
        public string Usership_To_Date { get; set; }
    }

    // CREATE
    public class ReginnOwnershipUpdate_MachineData
    {
        public int machineId { get; set; }
        public string machineOwnershipVatId { get; set; }
        public string machineRentalshipVatId { get; set; }
        public string machineUsershipVatId { get; set; }
    }

    public class ReginnOwnership_Get_Data
    {
        public int? machineId { get; set; }
        public string srRegistrationTag { get; set; }
        public string serialNumber { get; set; }
    }

    public class  ReginnOwnership_Update_Data
    {
        public int? machineId { get; set; }
        public string srRegistrationTag { get; set; }
        public string serialNumber { get; set; }
    }
}