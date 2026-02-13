using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;


namespace Avalia.Urdal.BLL.Models
{
    public class UserAccessList
    {
        public int ID { get; set; }
        public int WebPageId { get; set; }
        public int RoleId { get; set; }
        public string Name { get; set; }
        public string Name_EN { get; set; }
        public string Name_NO { get; set; }
        public string Name_PO { get; set; }
        public string Name_SW { get; set; }
        public int? Order_No { get; set; }
        public bool CanAccessPage { get; set; }
        public int Parent_Id { get; set; }
        public string Privilege { get; set; }
        public bool Is_Setting_Page { get; set; }
        public bool Is_Mobile_Page { get; set; }
        public bool HasChildPages { get; set; }
        public string icon { get; set; }
        public List<UserAccessList> ChildPages { get; set; }
    }
    public class UserAccessResponse
    {
        public List<UserAccessList> main_menus { get; set; }
        public List<UserAccessList> settings_menus { get; set; }
        public List<UserAccessList> mobile_web_app_menus { get; set; }
    }
    public class UserAccessViewModel
    {
        public int Id { get; set; }
        public int WebPageId { get; set; }
        public bool CanAccessPage { get; set; }
        public string Privilege { get; set; }
    }
    public class UserAccessRequest
    {
        public List<UserAccessViewModel> userAccess { get; set; }
        public int role_Id { get; set; }
    }
    public class UserMenus
    {
        public int Id { get; set; }
        public string title { get; set; }
        public string to { get; set; }
        public string ModuleId { get; set; }
        public string icon { get; set; }
        public int Parent_Id { get; set; }
        public bool isSettings { get; set; }
        public bool Is_Mobile_Page { get; set; }
        public int WebPageId { get; set; }
        public bool hasChildren { get; set; }
        public int Order_No { get; set; }
        public bool IsEnabled { get; set; }
        public int Type { get; set; }
        public string TranslationKey { get; set; }
        public string En_Name { get; set; }
        public string No_Name { get; set; }
        public string Po_Name { get; set; }
        public string Sw_Name { get; set; }
        public List<UserMenus> ChildPages { get; set; }
    }
    public class UserMenusResponse
    {
        public List<UserMenus> main_menus { get; set; }
        public List<UserMenus> settings_menus { get; set; }
        public List<UserMenus> mobile_web_app_menus { get; set; }
        public IEnumerable<Module> custom_tiles { get; set; }
        public IEnumerable<Wiki> Wikis { get; set; }
    }
    public class UserMobileAppMenusResponse
    {
        public List<UserMenus> mobile_web_app_menus { get; set; }
        public List<UserMenus> main_menus { get; set; }
    }
}
