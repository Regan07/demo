using System;
using System.Collections.Generic;
using System.Text;

namespace Avalia.Urdal.DTO
{
    public class CustomerRelateBuildingModel
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }

        public string Short_Name { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string Zip { get; set; }
        public bool IsAlreadyRelated { get; set; }

    }
}
