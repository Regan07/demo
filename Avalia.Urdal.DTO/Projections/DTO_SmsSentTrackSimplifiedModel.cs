using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO.Projections
{
    public class DTO_SmsSentTrackSimplifiedModel : DTO_IdEntity
    {
        public virtual int SentBy { get; set; }
        public virtual DateTime? DateOn { get; set; }
        public virtual string To { get; set; }
        public virtual string SmsModel { get; set; }
        public virtual int? ModuleId { get; set; }
        public virtual int? RecordId { get; set; }
        public virtual string Body { get; set; }
        public virtual string Status { get; set; }
        public virtual DateTime? DateSent { get; set; }
    }
}
