using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO.Projections
{
    public class DTO_UserSimplifiedModel : DTO_IdEntity
    {
        public string Name { get; set; }
        public string Initial { get; set; }
    }

    public class DTO_UserSimplifiedModelWithOnlyHrResponsible : DTO_IdEntity
    {
        public string HR_ResponsibleIds { get; set; }
    }

    public class DTO_UserSimplifiedModelWithUserName : DTO_UserSimplifiedModel
    {
        public string UserName { get; set; }
    }

    public class UserSimplifiedModelWithUserNameAndEmail : DTO_UserSimplifiedModelWithUserName
    {
        public string Email { get; set; }
    }

    public class DTO_UserSimplifiedModelWithColor : DTO_UserSimplifiedModel
    {
        public virtual string Color { get; set; }
    }

    public class DTO_UserSimplifiedModelWithCostPerHour : DTO_UserSimplifiedModel
    {
        public virtual decimal? Cost_Per_Hour { get; set; }
    }
}
