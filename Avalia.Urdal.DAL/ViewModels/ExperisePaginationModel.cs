using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using System.Collections.Generic;

namespace Avalia.Urdal.DAL.ViewModels
{
    public class ExpertisePaginationModel : Expertise
    {
        public string User_Name { get; set; }
        public string Type_Name { get; set; }
        public string Subtype_Name { get; set; }
        public int? Total { get; set; }
        public string Progress_Name { get; set; }
    }
    public class PagianteUserExpertiseResult
    {
        public int ExpertiseId { get; set; }
        public int UserId { get; set; }
        public string ExpertiseStatus { get; set; }
        public bool HasExpertise { get; set; }
    }

    public class ExpertiseMatrixViewResponse
    {
        public IEnumerable<DTO_UserSimplifiedModelWithUserName> Users { get; set; }
        public IEnumerable<ExpertiseType> ExpertiseTypes { get; set; }
        public Dictionary<string, UserExpertise> UsersExpertiseReport { get; set; }
    }
    public class UserExpertise
    {
        public bool HasExpertise { get; set; }
        public string ExpertiseStatus { get; set; } // green or red
    }
}
