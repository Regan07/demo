using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Models
{
    public class VismaSignWrapper
    {
        
    }

    public class VismaSignCreatedBy
    {
        public string person { get; set; }
    }

    public class VismaSignFile
    {
        public string uuid { get; set; }
        public string filename { get; set; }
        public string order { get; set; }
    }

    public class VismaSignInvitation
    {
        public string uuid { get; set; }
        public string status { get; set; }
        public string email { get; set; }
        public object sms { get; set; }
        public string name { get; set; }
        public object signer_name { get; set; }
        public bool send_invitation_email { get; set; }
        public bool send_invitation_sms { get; set; }
        public bool send_custom_sms { get; set; }
        public string signature_type { get; set; }
        public bool sign_as_organization { get; set; }
        public string passphrase { get; set; }
    }

    public class VismaSignDocumentGetModel
    {
        public string uuid { get; set; }
        public object category_uuid { get; set; }
        public string name { get; set; }
        public string status { get; set; }
        public string created_on { get; set; }
        public string invitations_valid_until { get; set; }
        public List<VismaSignFile> files { get; set; }
        public List<VismaSignInvitation> invitations { get; set; }
        public VismaSignCreatedBy created_by { get; set; }
        public bool is_owner { get; set; }
    }

}
