using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitoolService.Lib.Model
{
    public static class Constants
    {
        public const int PO_ENV_DEMO = 1;
        public const int PO_ENV_TEST = 2;
        public const int PO_ENV_PRODUCTION = 3;

        public const string TRIPLETEX = "tripletex";
        public const string POWEROFFICE = "poweroffice";
        public const string CORDEL = "cordel";

        public const string DEFAULT_PHONE_DIAL_CODE = "+47";

        //order overview entry type
        public const int ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT = 1;
        public const int ORDER_OVERVIEW_ENTRY_TYPE_HOUR = 2;
        public const int ORDER_OVERVIEW_ENTRY_TYPE_INVOICE = 3;
        public const int ORDER_OVERVIEW_ENTRY_TYPE_DRAINFILL = 4;
        public const int ORDER_OVERVIEW_ENTRY_TYPE_DEVIATON = 5;
        public const int ORDER_OVERVIEW_ENTRY_TYPE_ADDITIONAL_TAX = 6;

        //Customer paymentmethod
        public const int CUSTOMER_PAYMENT_METHOD_EMAIL = 1;
        public const int CUSTOMER_PAYMENT_METHOD_EHF = 2;

        public const int CUSTOMER_TYPE_PRIVATE = 1;
        public const int CUSTOMER_TYPE_BUSINESS = 2;


        // customer order status
        public const int CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED = 1;
        public const int CUSTOMER_ORDER_STATUS_ON_GOING = 2;
        public const int CUSTOMER_ORDER_STATUS_COMPLETED = 3;
        public const int CUSTOMER_ORDER_STATUS_CONTROLLED = 4;
        public const int CUSTOMER_ORDER_STATUS_INVOICED = 5;
        public const int CUSTOMER_ORDER_STATUS_ON_SERVICE = 6;
        public const int CUSTOMER_ORDER_STATUS_PAUSED = 7;

        public static int TRIPLETEX_ORGANIZATIOLEVEL_OF_INVOICE_APPROVED = 5;

        // background jobs
        public const string BG_JOB_STATUS_NEW = "new";
        public const string BG_JOB_STATUS_INPROGRESS = "inprogress";
        public const string BG_JOB_STATUS_COMPLETED = "completed";
        public const string BG_JOB_STATUS_PARTIALLY_COMPLETED = "partially_completed";
        public const string BG_JOB_STATUS_FAILED = "failed";

        public const string BG_JOB_ACTION_BULK_DOC_META_UPDATE = "bulk_doc_meta_update";
        public const string BG_JOB_ACTION_BULK_DOC_HEADER_FOOTER_UPDATE = "bulk_doc_header_footer_update";
        public const string BG_JOB_ACTION_EXPENSE_REPORT_SHARE = "expense_report_share";
        public const string BG_JOB_ACTION_SYNC_SHAREPOINT_FOLDER_DOCS = "sync_sharepoint_folder_docs";

        //Order equipment rental invoice period
        public const string ORDER_RENTAL_PERIOD_1_LAST = "1_last";
        public const string ORDER_RENTAL_PERIOD_16_15 = "16_15";
        public const string ORDER_RENTAL_PERIOD_MON_LAST_SUN = "mon_last_sun";
        public const string ORDER_RENTAL_PERIOD_AT_THE_END = "at_the_end";

        public const string RENTAL_PRICE_PERIOD_DAY = "day";
        public const string RENTAL_PRICE_PERIOD_WEEK = "week";
        public const string RENTAL_PRICE_PERIOD_MONTH = "month";

        public const string INVOICE_STATUS_DRAFT = "draft";
        public const string INVOICE_STATUS_COMPLETED = "completed";

        public const int INVOICE_COMPLETION_TYPE_DRAFT = 1;
        public const int INVOICE_COMPLETION_TYPE_SAVE_AND_DOWNLOAD = 2;
        public const int INVOICE_COMPLETION_TYPE_SAVE_AND_EHF = 3;
        public const int INVOICE_COMPLETION_TYPE_SAVE_AND_SEND = 4;
        public const int INVOICE_COMPLETION_TYPE_REMINDER_SENT = 5;
        public const int INVOICE_COMPLETION_TYPE_SAVE_AND_EXPORT_TO_VISMA = 6;

        // sms settings
        public const string SMS_SETTING_NOTIFY_ON_HOUR = "hour";
        public const string SMS_SETTING_NOTIFY_ON_TIME = "time";
        public const string SMS_SETTING_NOTIFY_BY_SMS = "sms";
        public const string SMS_SETTING_NOTIFY_BY_EMAIL = "email";
        public const string SMS_SETTING_NOTIFY_BY_SMS_AND_EMAIL = "sms_and_email";

        // Appointment constants
        public const string APPOINTMENT_REMINDER = "calendar_appointment_reminder";
        public const string APPOINTMENT_REMINDER_ONEHOUR = "one_hour";
        public const string APPOINTMENT_REMINDER_THIRTYMINS = "thirty_mins";
        public const string APPOINTMENT_NOTIFY_IN_MAIL = "by_email";
        public const string APPOINTMENT_NOTIFY_IN_SMS = "by_sms";

        // Default mail content
        public const string STANDARD_FOOTER = "standard_footer";

        public const string PRODUCT_PRICE_IMPORT_BY_MASS_ADJUSTMENT = "by_mass_adjust";
        public const string PRODUCT_PRICE_IMPORT_BY_IMPORT = "by_import";
        public const string PRODUCT_PRICE_IMPORT_BY_DIRECT_UPDATE = "by_direct_update";


        public const string AUTO_IMPORT_FOR_PO_SUPPLIERINVOICE_ENABLED = "auto_import_for_po_supplierinvoice_enabled";
    }
}
