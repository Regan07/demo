using Avalia.Urdal.DAL.Models;

namespace Avalia.Urdal.DAL.ViewModels
{
    public class ToDoPaginationModel : ToDo
    {
        public string AssignedToName { get; set; }
        public string OrderNumber { get; set; }
        public string OrderName { get; set; }
        public int OrderId { get; set; }
        public string TaskStatus { get; set; }
        public string CustomerName { get; set; }
        public string EquipmentName { get; set; }
        public string InternalEquipmentName { get; set; }
        public string TypeName { get; set; }
        public int? Total { get; set; }
        public string HSECircleName { get; set; }
        public string HSEWheelName { get; set; }
    }
}
