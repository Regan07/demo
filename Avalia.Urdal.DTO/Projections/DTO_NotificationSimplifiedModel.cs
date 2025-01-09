using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO.Projections
{
    public class DTO_NotificationSimplifiedModel : DTO_IdEntity
    {
        public virtual string Title { get; set; }
        public virtual DateTime? DateAt { get; set; }
        public virtual int? ForUserId { get; set; }
        public virtual bool? IsRead { get; set; }
        public virtual int? ModuleId { get; set; }
        public virtual int? RecordId { get; set; }
        public virtual int? Status { get; set; }
    }
}
