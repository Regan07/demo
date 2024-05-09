using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DAL.ViewModels
{
    public class UserViewModel
    {
    }

    public class ActiveUserModel : User
    {
        public bool CanDoOutlookSync { get; set; }
    }
}
