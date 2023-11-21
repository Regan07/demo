using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO.Projections
{
    public class DTO_ExpertiseSimplifiedModelWithCertNumber : DTO_IdEntity
    {
        public int UserId { get; set; }
        public string CertificateNumber { get; set; }
    }
}
