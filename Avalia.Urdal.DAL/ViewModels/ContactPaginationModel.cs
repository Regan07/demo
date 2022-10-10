using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Avalia.Urdal.DAL.ViewModels
{
    public class ContactPaginationModel : Contact
    {
        public string Customer_Name { get; set; }
        public int Total { get; set; }
    }
}
