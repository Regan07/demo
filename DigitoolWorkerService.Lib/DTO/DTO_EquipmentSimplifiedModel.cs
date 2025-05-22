using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitoolService.Lib.DTO
{
    public class DTO_EquipmentSimplifiedModel : DTO_Identity
    {
        public virtual string Number { get; set; }
    }

    public class DTO_EquipmentSimplifiedModelWithFabricateAndModelAndPnr : DTO_EquipmentSimplifiedModel
    {
        public virtual int? Fabricate_Id { get; set; }
        public virtual int? Model_Id { get; set; }
        public virtual int? Pnr { get; set; }
    }

    public class DTO_EquipmentSimplifiedModelWithServiceInterval : DTO_EquipmentSimplifiedModel
    {
        public virtual int? ServiceInterval { get; set; }
        public virtual DateTime? LastService { get; set; }
    }

}
