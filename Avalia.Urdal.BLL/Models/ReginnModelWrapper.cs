using Avalia.Urdal.DAL.Models;

namespace Avalia.Urdal.BLL.Models
{
    public class ReginnModel_Response
    {
        public string Session_Id { get; set; }
        public DateTime Session_Expires_Ts { get; set; }
        public ReginnModel_Result Result { get; set; }
    }

    public class ReginnModel_Result
    {
        public string Result_State { get; set; }
        public string Result_Timer { get; set; }
        public int Result_Total { get; set; }
        public ReginnModel_Result_Data Result_Data { get; set; }
    }

    public class ReginnModel_Result_Data
    {
        public string Model_Results_Total { get; set; }
        public List<ReginnModel_Model_Result> Model_Results { get; set; }
    }

    public class ReginnModel_Model_Result
    {
        public int Model_Id { get; set; }
        public string Model_Name { get; set; }
        public string Model_Name_Simplified { get; set; }
        public int Manufacturer_Id { get; set; }
        public string Manufacturer_Name { get; set; }
        public string Manufacturer_Name_Simplified { get; set; }
        public int Category_Id { get; set; }
        public string Category_Name { get; set; }
    }

    public class ReginnModel_List_Data
    {
        public List<int> categoryIds { get; set; }
        public List<int> manufacturerIds { get; set; }
        public string modelName { get; set; }
    }

    public class ReginnModel_Get_Data
    {
        public int modelId { get; set; }
    }

    public class ReginnModel_Find_Data
    {
        public int modelName { get; set; }
    }

    public class ReginnModelCreate_Data
    {
        public string modelName { get; set; }
        public int manufacturerId { get; set; }
        public int categoryId { get; set; }
    }
}
