using System;
using System.Collections.Generic;
using System.Text;

namespace Avalia.Urdal.DTO.ToDo
{
    public class ToDoResult: TotalPages
    {
        public IEnumerable<ToDoModel> result { get; set; }
    }
    public class ToDoModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string AssignedToName { get; set; }
        public string OrderNumber { get; set; }
        public string OrderName { get; set; }
        public int OrderId { get; set; }
        public string TaskStatus { get; set; }
        public bool IsNotificationSent { get; set; }
        public DateTime? DueDate { get; set; }
        public int? CustomerId { get; set; }
        public int? EquipmentId { get; set; }
        public string CustomerName { get; set; }
        public string EquipmentName { get; set; }
    }
   
}
