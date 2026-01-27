using Avalia.Urdal.Extensions;
using Newtonsoft.Json;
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
        public string Color { get; set; }
    }

    public class DTO_UserSimplifiedModelWithDepartment : DTO_UserSimplifiedModel
    {
        public int? Employee_DepartmentId { get; set; }
    }


    public class DTO_UserSimplifiedModelWithNumber : DTO_UserSimplifiedModel
    {
        public string Employee_Number { get; set; }
    }

    public class DTO_UserSimplifiedModelWithOnlyHrResponsible : DTO_IdEntity
    {
        public string HR_ResponsibleIds { get; set; }
    }

    public class DTO_UserSimplifiedModelWithUserName : DTO_UserSimplifiedModel
    {
        public string UserName { get; set; }
    }

    public class DTO_UserSimpliedModelWithUserNameAndOutlookEmail : DTO_UserSimplifiedModelWithUserName
    { 
        public string OutlookEmailAddress { get; set; }
    }

    public class DTO_UserSimplifiedModelWithUserNameAndEmail : DTO_UserSimplifiedModelWithUserName
    {
        public string Email { get; set; }
    }

    public class DTO_UserSimplefiedModelWithColor : DTO_UserSimplifiedModel
    {
        public string Color { get; set; }
    }

    public class DTO_UserSimplefiedModelWithHideFromResourcePlanner : DTO_UserSimplifiedModel
    {
        public virtual bool? HideFromResourcePlanner { get; set; }
    }

    public class DTO_UserSimplefiedModelWithCostPerHour : DTO_UserSimplifiedModel
    {

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? Cost_Per_Hour { get; set; }
    }
    public class DTO_UserSimplefiedModelWithCordelId : DTO_UserSimplifiedModel
    {
        public virtual int? Cordel_Id { get; set; }
    }
    public class DTO_UserSimplefiedModelWithTripletexId : DTO_UserSimplifiedModel
    {
        public virtual string Tripletex_Id { get; set; }
    }
    public class DTO_UserSimplefiedModelWithExtEmpNumber : DTO_UserSimplifiedModel
    {
        public virtual string Ext_Employee_Number { get; set; }
    }

    public class DTO_UserimplifiedModelWithVismaBusniess : DTO_UserSimplifiedModel
    {
        public virtual string VismaBusiness_Id { get; set; }
    }

    public class DTO_UserSimplifiedModelWithPowerOfficeDepartment: DTO_UserSimplifiedModelWithNumber
    {
        public virtual int? PowerOfficeDepartmentCodeId { get; set; }
    }
}
