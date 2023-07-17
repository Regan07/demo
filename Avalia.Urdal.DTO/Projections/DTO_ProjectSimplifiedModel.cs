using System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO.Projections
{
    public class DTO_ProjectSimplifiedModel : DTO_IdEntity
    {
        public virtual int Number { get; set; }
    }

    public class DTO_ProjectSimplifiedModelWithName : DTO_ProjectSimplifiedModel
    {
        public virtual string Name { get; set; }
    }

    public class DTO_ProjectSimplifiedModelWithAllRequiredMinimumFields : DTO_ProjectSimplifiedModelWithName
    {
        public virtual DateTime? StartDate { get; set; }
        public virtual DateTime? EndDate { get; set; }
        public virtual int? Category_Id { get; set; }
        public virtual int? Customer_Id { get; set; }
        public virtual int? Responsible_Id { get; set; }
        public virtual int? ProjectLead_Id { get; set; }
        public virtual DateTime? Created_On { get; set; }
        public virtual int? Created_By { get; set; }
        public virtual int? Status { get; set; }
        public virtual string SharePoint_Id { get; set; }
    }
}
