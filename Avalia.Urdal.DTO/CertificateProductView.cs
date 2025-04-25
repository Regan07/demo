using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO
{
    public class CertificateProductView
    {
        public virtual int Id { get; set; }

        public virtual string Number { get; set; }

        public virtual string Name { get; set; }

        public virtual string ShortName { get; set; }

        public virtual string Type { get; set; }

        public virtual int? ProductGroupId { get; set; }

        public virtual int? UnitId { get; set; }

        public virtual bool? IsActive { get; set; }

        public virtual bool? StockItem { get; set; }

        public virtual bool? InventoryItem { get; set; }

        public virtual bool? CertificateRequired { get; set; }

        public virtual string HS { get; set; }

        public virtual string COO { get; set; }
        public virtual float? CostPrice { get; set; }
        public virtual float? GrosMargin { get; set; }
        public virtual float? SalesPrice { get; set; }

        public virtual DateTime? PriceValidFrom { get; set; }

        public virtual int? VATId { get; set; }

        public virtual int? SalesAccountId { get; set; }

        public virtual float? Available { get; set; }

        public virtual float? MinStock { get; set; }

        public virtual float? OrderQty { get; set; }

        public virtual float? Length { get; set; }

        public virtual float? Width { get; set; }
        public virtual float? Thickness { get; set; }
        public virtual float? Weight { get; set; }
        public virtual float? Radius { get; set; }
        public virtual float? Area { get; set; }
        public virtual float? MinLength { get; set; }
        public virtual float? MinWidth { get; set; }
        public virtual float? MinThickness { get; set; }
        public virtual float? MaxLength { get; set; }
        public virtual float? MaxWidth { get; set; }
        public virtual float? MaxThickness { get; set; }

        public virtual bool IsPackage { get; set; }

        public virtual string Image { get; set; }

        public virtual string SharePoint_Link { get; set; }

        public virtual string SharePoint_Id { get; set; }

        public virtual bool BatchRequired { get; set; }

        public virtual string Barcode { get; set; }
        public int Product_Id { get; set; }
        public string BatchNumber { get; set; }
        public int RecordId { get; set; }
    }
}
