using Avalia.Urdal.DAL.Models;

namespace Avalia.Urdal.BLL.Models
{
    public class ReginnCategory_Response
    {
        public string Session_Id { get; set; }
        public DateTime Session_Expires_Ts { get; set; }
        public ReginnCategory_Result Result { get; set; }
    }

    public class ReginnCategory_Result
    {
        public string Result_State { get; set; }
        public string Result_Timer { get; set; }
        public int Result_Total { get; set; }
        public ReginnCategory_Result_Data Result_Data { get; set; }
    }

    public class ReginnCategory_Result_Data
    {
        public string Categories_Results_Total { get; set; }
        public List<ReginnCategory_Categories_Result> Categories_Results { get; set; }
    }

    public class ReginnCategory_Categories_Result
    {
        public int Category_Id { get; set; }
        public string Category_Category_Name { get; set; }
        public int Category_Group { get; set; }
        public int Category_Machine_Class { get; set; }
        public int Category_Sk_Checklist { get; set; }
    }

    public class ReginnCategory_List_Data
    {
        public List<int> categoryGroupIds { get; set; }
        public List<int> manufacturerIds { get; set; }
    }

    public class ReginnCategory_Get_Data
    {
        public int categoryId { get; set; }
    }
}
