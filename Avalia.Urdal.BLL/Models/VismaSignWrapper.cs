using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Models
{
    public class VismaSignWrapper
    {
        
    }

    public class VismaSignConfigurationViewModel
    {
        public VismaSignConfiguration Configuration { get; set; }
        public VismaSignOrganization Organization { get; set; }
    }

    public class VismaSignAccessToken
    {
        public string access_token { get; set; }
        public int expires_in { get; set; }
        public string token_type { get; set; }
        public string scope { get; set; }
    }

    public class VismaSignAuthorization
    {
        public bool authorized { get; set; }
        public string requested_on { get; set; }
        public string authorized_on { get; set; }
        public string canceled_on { get; set; }
    }

    public class VismaSignOrganizationSearchResponse
    {
        public List<VismaSignOrganization> organizations { get; set; }
    }

    public class VismaSignOrganizationRequestAccess
    {
        public string message { get; set; }
    }

    public class VismaSignOrganization
    {
        public string uuid { get; set; }
        public string business_id { get; set; }
        public string name { get; set; }
        public VismaSignAuthorization authorization { get; set; }
    }


    public class VismaSignPostModel
    {
        public VismaSignDocument Document { get; set; }
        public List<VismaSignInvite> Invites { get; set; }
        public string SharepointId { get; set; }
        public string CurrentFolderPath { get; set; }
        public string FileName { get; set; }
    }

    public class VismaSignCreatedBy
    {
        public string person { get; set; }
        public string organization { get; set; }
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

    public class VismaSignDocumentViewModel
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
        public string downloadUrl { get; set; }
        public DateTime? DocumentUpdatedOnDms { get; set; }
    }

    public class VismaSignDocument
    {
        public string name { get; set; }
        public string invitations_valid_until { get; set; }
        public VismaSignAutomaticReminders automatic_reminders { get; set; }
        //public string category_uuid { get; set; }
        //public string category { get; set; }
    }

    public class VismaSignAutomaticReminders
    {
        public string method { get; set; }
        public List<string> dates { get; set; }
    }

    public class VismaSignDocumentCreateModel
    {
        public dynamic document { get; set; }
    }

    public class VismaSignInvite
    {
        public string email { get; set; }
        public string name { get; set; }
        public string language { get; set; }
        public string sms { get; set; }
        public string signature_type { get; set; } // Optional, "strong" or "hand"
        public bool document_read { get; set; }
        public bool sign_as_organization { get; set; }
        public VismaSignInviteOrder order { get; set; }
        public VismaSignMessages messages { get; set; }
        // public bool show_identifier_in_signature { get; set; }
        // public bool attachment_read { get; set; }
        // public VismaSignInviter inviter { get; set; }
        // public string authorization_type_default { get; set; }
        // public string identifier_type { get; set; }
        // public string identifier { get; set; }
        // public string sms { get; set; }
        // public bool sign_as_inviter_organization { get; set; }
        // public List<string> remove_from { get; set; }
    }

    public class VismaSignInviteOrder
    {
        public int index { get; set; }
        public bool require_before_sending_next_invitations { get; set; }
    }

    public class VismaSignInviter
    {
        public string name { get; set; }
        public string email { get; set; }
        public string logo { get; set; }
        public string language { get; set; }
    }

    public class VismaSignMessages
    {
        public string invitation_email_message { get; set; }
        public bool attachment_allowed { get; set; } // Optional. True or false. The signed document will be sent to the signer after the signature.
        public bool send_invitation_email { get; set; }
        public bool send_invitee_all_collected_email { get; set; }
        // public bool separate_invite_parts { get; set; }
        // public bool send_invitation_sms { get; set; }
        // public string custom_sms { get; set; }
        // public bool send_inviter_one_collected_emails { get; set; }
    }

    public class VismaSignErrorResponse
    {
        public string error { get; set; }
        public string identifier { get; set; }
        public string date { get; set; }
        public List<VismaSignValidationError> validation_errors { get; set; }
    }

    public class VismaSignValidationError
    {
        public string path { get; set; }
        public string error { get; set; }
        public string name { get; set; }
        public string value { get; set; }
    }
}
