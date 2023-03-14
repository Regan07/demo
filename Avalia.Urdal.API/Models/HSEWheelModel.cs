using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
{
    public class HSEWheelModel
    {
        public HSEWheel Wheel { get; set; }
        public List<HSECircleModel> Circles { get; set; }
    }

    public class HSECircleModel : HSECircle
    {
        public string Color { get; set; }
    }
}
