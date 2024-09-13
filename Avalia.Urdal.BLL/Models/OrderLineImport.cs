using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Models
{
    public class OrderLineImport
    {
    }

    public class ImportLineStatusModel
    {
        public bool IsSuccess { get; set; }
        public List<ImportLinesException> Exceptions { get; set; }
        public string GlobalException { get; set; }
    }

    public class ImportLinesModel
    {
        public List<OrderProduct> Products { get; set; }
        public List<ImportLinesException> Exceptions { get; set; }
    }

    public class ImportOfferLinesModel
    {
        public List<OfferProduct> Products { get; set; }
        public List<ImportLinesException> Exceptions { get; set; }
    }

    public class ImportLinesException
    {
        public int LineNo { get; set; }
        public string ProductNumber { get; set; }
        public string Description { get; set; }
        public string Exception { get; set; }
    }
}
