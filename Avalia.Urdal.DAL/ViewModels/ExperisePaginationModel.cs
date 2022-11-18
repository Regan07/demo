using Avalia.Urdal.DAL.Models;
using System;

namespace Avalia.Urdal.DAL.ViewModels
{
    public class ExpertisePaginationModel : Expertise
    {
        public string User_Name { get; set; }
        public string Type_Name { get; set; }
        public int? Total { get; set; }
    }
}
