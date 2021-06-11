using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Avalia.Urdal.API.Models
{
    public class HolidayModel
    {
        public int Id { get; set; }
        public HolidayDate date { get; set; }
        public string localName { get; set; }
        public string englishName { get; set; }
    }

    public class HolidayDate
    {
        public int day { get; set; }
        public int month { get; set; }
        public int year { get; set; }
        public int dayOfWeek { get; set; }
    }
}