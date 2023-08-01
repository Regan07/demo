using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO.Projections
{
    public class DTO_ProductSupplierSimplifiedModel : DTO_IdEntity
    {
        public virtual int? ProductId { get; set; }
        public virtual string ArticleNumber { get; set; }
        public virtual int SupplierId { get; set; }
        public virtual bool IsMain { get; set; }
    }
}
