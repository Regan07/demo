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
   
        public string Privilege { get; set; }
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
  }
