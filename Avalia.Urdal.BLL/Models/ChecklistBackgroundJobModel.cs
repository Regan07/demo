using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.Extensions;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Avalia.Urdal.BLL.Models
{
    public class ChecklistBackgroundJobModel
    {


    }

    public class ChecklistBackgroundJobScheduleModel
    {
        public ShareAttachment SendMail {  get; set; }
        public ToDo ToDo {  get; set; }
        public int? TaskAssignee { get; set; }
        public int? UserId { get; set; }
        public List<int> TaskAssigneeIds { get; set; }
        public List<string> Action { get; set; }
        public string ChecklistId { get; set; }
        public string FieldUniqueId { get; set; }

        //
        public string Secret { get; set; }
        public string Domain { get; set; }
    }

    public class ChecklistBackgroundJobScheduleCanelModel
    {
        public List<string> Action { get; set; }
        public string ChecklistId { get; set; }
        public string FieldUniqueId { get; set; }

        //
        public string Secret { get; set; }
        public string Domain { get; set; }
    }

}