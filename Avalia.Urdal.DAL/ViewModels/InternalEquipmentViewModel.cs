using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DAL.ViewModels
{
    public class InternalEquipmentViewModel : InternalEquipmentPaginationModel
    {
        public int InternalEquipmentChecklistCount { get; set; }
        public int InternalEquipmentHistoryId { get; set; }
        public DateTime? CheckedOutAt { get; set; }
        public int CheckedOutBy { get; set; }
        public int CheckedInBy { get; set; }
        public DateTime? CheckedInAt { get; set; }
    }
}
