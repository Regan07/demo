using Avalia.Urdal.DAL.Models;

namespace Avalia.Urdal.BLL.Models
{
    public class ReginnCategoryGroup_Response
    {
        public string Session_Id { get; set; }
        public DateTime Session_Expires_Ts { get; set; }
        public ReginnCategoryGroup_Result Result { get; set; }
    }

    public class ReginnCategoryGroup_Result
    {
        public string Result_State { get; set; }
        public string Result_Timer { get; set; }
        public int Result_Total { get; set; }
        public ReginnCategoryGroup_Result_Data Result_Data { get; set; }
    }

    public class ReginnCategoryGroup_Result_Data
    {
        public string Category_Group_Results_Total { get; set; }
        public List<ReginnCategoryGroup_Category_Group_Result> Category_Group_Results { get; set; }
    }

    public class ReginnCategoryGroup_Category_Group_Result
    {
        public int Category_Group_Id { get; set; }
        public string Category_Group_Entity_Type_Label { get; set; }
        public int Category_Group_Type { get; set; }
        public string Category_Group_Description { get; set; }
    }

    public class ReginnCategoryGroup_Get_Data
    {
        public int categoryGroupId { get; set; }
    }
}
