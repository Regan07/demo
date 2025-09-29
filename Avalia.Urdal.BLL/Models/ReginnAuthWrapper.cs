using Avalia.Urdal.DAL.Models;

namespace Avalia.Urdal.BLL.Models
{
    public class ReginnAuthWrapper
    {
        
    }

    public class ReginnAuthVariableResponse
    {
        public string Session_Id { get; set; }
        public string Access_Token { get; set; }
        public List<int> Mreg { get; set; }
    }

    public class ReginnAuthRoot
    {
        public string Session_Id { get; set; }
        public DateTime Session_Expires_Ts { get; set; }
        public ReginnAuthResult Result { get; set; }
    }

    public class ReginnAuthCompanyData
    {
        public int Id { get; set; }
        public string Vat_Id { get; set; }
        public string Name { get; set; }
        public string Address_1 { get; set; }
        public string Address_2 { get; set; }
        public string Zip_Code { get; set; }
        public string Zip_Area { get; set; }
        public string Country { get; set; }
    }

    public class ReginnAuthPermissionData
    {
        public ReginnAuthSystemContexts System_Contexts { get; set; }
    }

    public class ReginnAuthResult
    {
        public string Result_State { get; set; }
        public string Result_Timer { get; set; }
        public int Result_Total { get; set; }
        public ReginnAuthResultData Result_Data { get; set; }
    }

    public class ReginnAuthResultData
    {
        public string Access_Token { get; set; }
        public ReginnAuthUserData User_Data { get; set; }
    }

    public class ReginnAuthSystemContexts
    {
        public List<int> Mreg { get; set; }
        public List<int> All { get; set; }
    }

    public class ReginnAuthUserData
    {
        public ReginnAuthCompanyData Company_Data { get; set; }
        public bool Is_Authority { get; set; }
        public bool Is_Statistical_Insight { get; set; }
        public ReginnAuthPermissionData Permission_Data { get; set; }
    }


}
