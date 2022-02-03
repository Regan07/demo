using System.Collections.Generic;


namespace Avalia.Urdal.DTO.UserAccess
{
    public class UserAccessList     {
        public int ID { get; set; }
        public int WebPageId { get; set; }
        public int RoleId { get; set; }
        public string Name_EN { get; set; }
        public string Name_NO { get; set; }
        public int? Order_No { get; set; }
        public bool CanAccessPage { get; set; }
        public int Parent_Id { get; set; }
        public string Privilege { get; set; }
        public bool Is_Setting_Page { get; set; }
        public bool HasChildPages { get; set; }
        public List<UserAccessList> ChildPages { get; set; }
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
        public string Name { get; set; }
        public string Path { get; set; }
        public string ModuleId { get; set; }
        public string Icon { get; set; }
    }
}
