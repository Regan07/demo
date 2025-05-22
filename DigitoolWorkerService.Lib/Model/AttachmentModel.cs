using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitoolService.Lib.Model
{
    public class AttachmentModel
    {
        //public string GuidName { get; set; }
        public string OriginalFileName { get; set; }
        // public string Extension { get; set; }
        public string PhysicalPath { get; set; }
    }

    public class SendMail
    {
        public string To { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public List<string> Cc { get; set; }
    }
}
