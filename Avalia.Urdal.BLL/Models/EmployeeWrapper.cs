using Avalia.Urdal.DAL.Models;
using System;

namespace Avalia.Urdal.BLL.Models
{
    public class EmployeeWrapper
    {
    }

    public class EmployeeViewFilter
    {
        public string Search { get; set; }
        public int status { get; set; }//1 - active - 2- inactive - 3 - all
        public int Period { get; set; }//1- Current, 2- All , 3- This year, 4- last year
        public DateTime? Start { get; set; }
        public DateTime? End { get; set; }

        public bool ShowOrdersCount { get; set; }
    }

    public class EmployeeViewModel : User
    {
        public string Department_Name { get; set; }
        public string Hr_Responsible_Name { get; set; }
        public string UserRole_Name { get; set; }
        public int Ongoing_Orders { get; set; }
        public int Completed_Orders { get; set; }
        public int Invoiced_Orders { get; set; }
        public int To_Be_Assigned_Orders { get; set; }
    }

    public class UserWithSignature : User
    {
        public string UserSignature { get; set; }
        public virtual bool? SendMailWithO365 { get; set; }
    }
}
