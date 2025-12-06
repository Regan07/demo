using Avalia.Urdal.DAL.Models;

namespace Avalia.Urdal.BLL.Models
{
    public class ReginnManufacturer_Response
    {
        public string Session_Id { get; set; }
        public DateTime Session_Expires_Ts { get; set; }
        public ReginnManufacturer_Result Result { get; set; }
    }

    public class ReginnManufacturer_Result
    {
        public string Result_State { get; set; }
        public string Result_Timer { get; set; }
        public int Result_Total { get; set; }
        public ReginnManufacturer_Result_Data Result_Data { get; set; }
    }

    public class ReginnManufacturer_Result_Data
    {
        public string Manufacturers_Results_Total { get; set; }
        public List<ReginnManufacturer_Manufacturer_Result> Manufacturers_Results { get; set; }
    }

    public class ReginnManufacturer_Manufacturer_Result
    {
        public int Manufacturer_Id { get; set; }
        public string Manufacturer_Name { get; set; }
        public string Manufacturer_Name_Simplified { get; set; }
        public string Manufacturer_Address { get; set; }
        public string Manufacturer_Country { get; set; }
        public string Manufacturer_Phone { get; set; }
        public string Manufacturer_Email { get; set; }
        public string Manufacturer_Homepage { get; set; }
    }

    public class ReginnManufacturer_List_Data
    {
        public string manufacturerName { get; set; }
    }

    public class ReginnManufacturer_Get_Data
    {
        public int manufacturerId { get; set; }
    }
}
