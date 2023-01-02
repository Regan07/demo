using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Avalia.Urdal.DAL.ViewModels
{
    public class CustomerPaginationModel : Customer
    {
        public string ResponsibleName { get; set; }
        public int Total { get; set; }
    }
}
