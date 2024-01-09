using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;

namespace Avalia.Urdal.BLL.Models
{
    public class MsgFileInfo
    {
        public string Subject { get; set; }
        public string SenderEmail { get; set; }
        public string SenderName { get; set; }
        public string Body { get; set; }
        public DateTime? SentOn { get; set; }
        public DateTime? ReceivedOn { get; set; }
        public List<string> To { get; set; }
        public List<string> Cc { get; set; }
        public List<string> Bcc { get; set; }
        public List<string> Attachments { get; set; }
    }

    public class MsgFileAttachments 
    {
        public string FileName { get; set; }
    }
}
