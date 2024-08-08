using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Models
{
    public class CommonSettingDataForInvoiceDetails
    {
        public virtual string Financial_Payment_Identifier { get; set; }
        public virtual string Financial_Payment_Identifier_International { get; set; }
        public virtual string Financial_Institution_Branch { get; set; }
        public virtual string Swift { get; set; }
    }
}
