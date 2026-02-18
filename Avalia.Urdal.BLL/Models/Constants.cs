using System.Collections.Generic;

namespace Avalia.Urdal.BLL.Models
{
    public static class Constants
    {
        // lang
        public const string SYSTEM_LANG_EN = "en";
        public const string SYSTEM_LANG_NO = "no";
        public const string SYSTEM_LANG_PO = "po";
        public const string SYSTEM_LANG_SW = "sw";

        // public const string HANGFIRE_API_QUEUE_NAME = "api-queue";

        // Netowrk header constants
        public const string NETWORK_HEADER_WEB_VERSION = "x-web-version";
        public const string NETWORK_HEADER_PWA_VERSION = "x-pwa-version";
        public const string NETWORK_HEADER_LANGUAGE = "system-lang";
        public const string OPEN_API_HEADER = "x-digitool-open-api";
        public const string DIGICARE_API_HEADER = "x-digitool-digicare-api";

        public const string AIRPARSER_SECRETKEY = "airparser-signature";

        //Auth elements
        public const string USERNAME = "user_username";
        public const string ID = "user_id";
        public const string TENANT_ID = "tenant_id";
        public const string PERMISSIONS = "user_permissions";
        public const string DEPARTMENT = "user_department";
        public const string IS_ADMIN = "is_admin";
        public const string USER_ROLE = "user_role";
        public const string FROM_PWA = "from_pwa";
        public const string CONNECTIONSTRING = "connection_string";
        public const string DBNAME = "dbname";
        public const string DOMAIN = "domain";
        public const string IS_SHAREPOINT_USER = "is_sharepoint_user";
        public const string IS_CUSTOMER_USER = "is_customer_user";
        // public const string AVAILABLE_TENANTS = "available_tenants";
        public const string IS_SHAREPOINT_USER_FROM_ANOTHER_DOMAIN = "is_sharepoint_user_from_another_domain";
        public const string IS_EXTERNAL_EMPLOYEE = "is_external_employee";

        // images
        public const string EQUIPMENT_LOCATION = "equipments";
        public const string OFFER_LOCATION = "offers";
        public const string ORDER_LOCATION = "projects";

        // checklist
        public const string CHECKLIST_PDF_TEMPALTE_LOCATION = "checklist_pdf_templates";

        //HOURS elements
        public const string HOUR_TYPE_WORKING = "working";
        public const string HOUR_TYPE_NON_WORKING = "non_working";

        public const string HOUR_STATE_NOT_DELIVERED = "not_delivered";
        public const string HOUR_STATE_DELIVERED = "delivered";
        public const string HOUR_STATE_NOT_APPROVED = "not_approved";
        public const string HOUR_STATE_APPROVED = "approved";

        //Offer elements
        public const int OFFER_STATE_DRAFT = 1;
        public const int OFFER_STATE_NEW = 2;
        public const int OFFER_STATE_SENT = 3;
        public const int OFFER_STATE_ACCEPTED = 4;
        public const int OFFER_STATE_DECLINED = 5;
        public const int OFFER_STATE_CONTACT_ME = 6;

        //Project Sales Volume stages
        public const string PROJECT_SALE_STAGE_BASIS = "basis";
        public const string PROJECT_SALE_STAGE_DESIGN = "design";
        public const string PROJECT_SALE_STAGE_PRODUCTION = "production";
        public const string PROJECT_SALE_STAGE_DELIVERY = "delivery";
        public const string PROJECT_SALE_STAGE_BILLING = "billing";

        //Hours Distributive by types
        public const int DISTRIBUTIVE_BY_M2 = 1;
        public const int DISTRIBUTIVE_BY_HOUR = 2;

        //Offer probabilities
        public const int PROBABILITY_0_25 = 1;
        public const int PROBABILITY_25_50 = 2;
        public const int PROBABILITY_50_75 = 3;
        public const int PROBABILITY_75_100 = 4;
        public const int PROBABILITY_ACCEPTED = 5;

        //Periods // 1- this month, 2- this quarter, 3-next quarter, 4- next 6 months, 5 - next year
        public const int PERIOD_THIS_MONTH = 1;
        public const int PERIOD_THIS_QUARTER = 2;
        public const int PERIOD_NEXT_QUARTER = 3;
        public const int PERIOD_NEXT_SIX_MONTHS = 4;
        public const int PERIOD_NEXT_YEAR = 5;

        //INVOICE ACTIONS
        public const string INVOICE_ACTION_LOCKED = "locked";
        public const string INVOICE_ACTION_UNLOCKED = "unlocked";
        public const string INVOICE_ACTION_GENERATED = "generated";
        public const string INVOICE_ACTION_DOWNLOADED = "downloaded";
        public const string INVOICE_ACTION_SHARED = "shared";

        //Dashboard view types
        public const int DASHBOARD_ORDER_VIEW_BY_DAY = 1;
        public const int DASHBOARD_ORDER_VIEW_BY_WEEK = 2;
        public const int DASHBOARD_ORDER_VIEW_BY_MONTH = 3;
        public const int DASHBOARD_ORDER_VIEW_BY_YEAR = 4;

        //User ROLE
        public const int USER_ROLE_ADMIN = 1;
        public const int USER_ROLE_OFFICE = 2;
        public const int USER_ROLE_TECHNICIAN = 3;

        //unimicro report statuses
        public const int INTEGRATION_REPORT_STATUS_PENDING = 1;
        public const int INTEGRATION_REPORT_STATUS_SENT = 2;

        //Customer paymentmethod
        public const int CUSTOMER_PAYMENT_METHOD_EMAIL = 1;
        public const int CUSTOMER_PAYMENT_METHOD_EHF = 2;

        //Invoice type
        public const int INVOICE_TYPE_INVOICE = 1;
        public const int INVOICE_TYPE_CREDITNOTE = 2;
        public static int INVOICE_TYPE_VIPPS_INVOICE = 3;
        public static int INVOICE_TYPE_VIPPS_CREDITNOTE = 4;

        public static string INVOICE_STATUS_DRAFT = "draft";
        public static string INVOICE_STATUS_COMPLETED = "completed";

        public static string SCHEDULED_NOTIFICATION_BY_SPECiFIC_TIME = "specific_time";
        public static string SCHEDULED_NOTIFICATION_BY_AFTER_HOURS = "after_hours";

        public const int INVOICE_COMPLETION_TYPE_DRAFT = 1;
        public const int INVOICE_COMPLETION_TYPE_SAVE_AND_DOWNLOAD = 2;
        public const int INVOICE_COMPLETION_TYPE_SAVE_AND_EHF = 3;
        public const int INVOICE_COMPLETION_TYPE_SAVE_AND_SEND = 4;
        public const int INVOICE_COMPLETION_TYPE_REMINDER_SENT = 5;
        public const int INVOICE_COMPLETION_TYPE_SAVE_AND_EXPORT_TO_VISMA = 6;
        public const int INVOICE_COMPLETION_TYPE_AVALIA_PRINT_SERVICE = 7;
        public const int INVOICE_COMPLETION_TYPE_COMPLETED = 8;
        public const int INVOICE_ERROR = 9;
        public const int INVOICE_COMPLETION_TYPE_STRALFORS_EFAKTURA = 10;
        public const int INVOICE_COMPLETION_TYPE_STRALFORS_EHF = 11;
        public const int INVOICE_COMPLETION_TYPE_STRALFORS_WEMAILNO = 12;
        public const int INVOICE_COMPLETION_TYPE_STRALFORS_EMAIL = 13;
        public const int INVOICE_COMPLETION_TYPE_STRALFORS_TRACKER = 20;
        public const string INVOICE_STRALFORS_STATUS_SENT = "EHF Sent";
        public const string INVOICE_STRALFORS_STATUS_FAILED = "EHF Failed";


        public const int CHECKLIST_STATUS_NOT_COMPLETED = 1;
        public const int CHECKLIST_STATUS_COMPLETED = 2;

        //order overview entry type
        public const int ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT = 1;
        public const int ORDER_OVERVIEW_ENTRY_TYPE_HOUR = 2;
        public const int ORDER_OVERVIEW_ENTRY_TYPE_INVOICE = 3;
        public const int ORDER_OVERVIEW_ENTRY_TYPE_DRAINFILL = 4;
        public const int ORDER_OVERVIEW_ENTRY_TYPE_DEVIATON = 5;
        public const int ORDER_OVERVIEW_ENTRY_TYPE_ADDITIONAL_TAX = 6;

        public const int DRAINFILL_TYPE_REUSE = 1;
        public const int DRAINFILL_TYPE_RETURN = 2;

        public const int PO_ENV_DEMO = 1;
        public const int PO_ENV_TEST = 2;
        public const int PO_ENV_PRODUCTION = 3;

        public const string CUSTOMER_PRIVATE = "private";
        public const string CUSTOMER_BUSINESS = "company";

        public const int CUSTOMER_TYPE_PRIVATE = 1;
        public const int CUSTOMER_TYPE_BUSINESS = 2;

        public const string CUSTOMER_CREATION_BY_NAME = "name";
        public const string CUSTOMER_CREATION_BY_NUMBER_NAME = "number_name";

        // customer sale type
        public const string CUSTOMER_CREDIT_SALE_TYPE = "credit_sale";
        public const string CUSTOMER_CASH_SALE_TYPE = "cash_sale";
        public const string CUSTOMER_NORMAL_SALE_TYPE = "normal_sale";

        // equipmentDetailType settings
        public const string EQUIPMENT_DETAIL_INPUT_TYPE_TEXT = "text";
        public const string EQUIPMENT_DETAIL_INPUT_TYPE_NUMBER = "number";
        public const string EQUIPMENT_DETAIL_INPUT_TYPE_SELECT = "select";

        // sms settings
        public const string SMS_SETTING_NOTIFY_ON_HOUR = "hour";
        public const string SMS_SETTING_NOTIFY_ON_TIME = "time";
        public const string SMS_SETTING_NOTIFY_AT_ORDER_CREATION = "at_order_creation";
        public const string SMS_SETTING_NOTIFY_AT_ORDER_DATE_TIME_CHANGE = "at_order_date_time_change";

        public const string SMS_SETTING_NOTIFY_BY_SMS = "sms";
        public const string SMS_SETTING_NOTIFY_BY_EMAIL = "email";
        public const string SMS_SETTING_NOTIFY_BY_SMS_AND_EMAIL = "sms_and_email";

        // customer address type
        public const int CUSTOMER_POSTAL_ADDRESS = 1;
        public const int CUSTOMER_VISITING_ADDRESS = 2;
        public const int CUSTOMER_PROJECT_ADDRESS = 3;
        public const int CUSTOMER_DISTRICT_ADDRESS = 4;
        public const int CUSTOMER_INVOICE_ADDRESS = 5;

        // customer order status
        public const int CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED = 1;
        public const int CUSTOMER_ORDER_STATUS_ON_GOING = 2;
        public const int CUSTOMER_ORDER_STATUS_COMPLETED = 3;
        public const int CUSTOMER_ORDER_STATUS_CONTROLLED = 4;
        public const int CUSTOMER_ORDER_STATUS_INVOICED = 5;
        public const int CUSTOMER_ORDER_STATUS_ON_SERVICE = 6;
        public const int CUSTOMER_ORDER_STATUS_PAUSED = 7;
        //
        public const int CUSTOMER_OFFER_STATUS_Draft = 5000;
        public const int CUSTOMER_OFFER_STATUS_NEW = 5001;
        public const int CUSTOMER_OFFER_STATUS_SENT = 5002;
        public const int CUSTOMER_OFFER_STATUS_ACCEPTED = 5003;
        public const int CUSTOMER_OFFER_STATUS_DECLINED = 5004;
        public const int CUSTOMER_OFFER_STATUS_CONTACT_ME = 5005;

        public static List<string> DEFAULT_STATUS_TRANSLATION_KEYS = new List<string>() { "toBeAssigned", "onGoing", "completed", "controlled", "invoiced", "onService", "paused" };

        public const string TENANT_LOGOS_PATH = "system_logos";

        public const string DEFAULT_PHONE_DIAL_CODE = "+47";


        public static List<string> SuperAdmins = new List<string>() {
                                                            "ruban@processdrive.com",
                                                            "subash@processdrive.com",
                                                            "moses@processdrive.com",
                                                            "gopinath@processdrive.com",
                                                            "kent@avalia.no",
                                                            "ruban@avalia.no",
                                                            "vitali@avalia.no",
                                                            "timothy@avalia.no",
                                                            "aevin.rabago@gmail.com",
                                                            "systemuser@avalia.no"
                                                };

        public const int INVALID_TOKEN_STATUS_CODE = 410;


        public const string ATTACHMENT_SUPPLIER = "SUPPLIER";
        public const string ATTACHMENT_SALE = "SALE";
        public const string ATTACHMENT_SHAREPOINT = "_SHAREPOINT";

        // product insurance cost type 
        public const string INSURANCE_COST_TYPE_PRICE = "price";
        public const string INSURANCE_COST_TYPE_PERCENTAGE = "percentage";


        /*************** Warehouse part ***************/

        public const string WAREHOUSE = "warehouse";
        public const string CUSTOMER = "customer";
        public const string CCSHEET = "ccsheet";

        //CCSheet elements
        public const string CCSHEET_STATE_ON_GOING = "ongoing";
        public const string CCSHEET_STATE_COMPLETED = "completed";
        public const string CCSHEET_STATE_COUNTED = "counted";
        public const string CCSHEET_STATE_RECOUNT = "recount";
        public const string CCSHEET_STATE_COMPLETED_AND_ADJUSTED = "completed_and_adjusted";

        //CCSheet type
        // public const string CCSHEET_TYPE_PARTIAL = "partial";
        public const string CCSHEET_TYPE_FULL = "full";
        public const string CCSHEET_TYPE_QUICK = "quick";
        public const string CCSHEET_TYPE_PER_LOCATION = "per_location"; // per_location or per_location_group
        public const string CCSHEET_TYPE_PER_PRODUCT_GROUP = "per_product_group";

        // public const string CURRENCY_NOK = "NOK";
        public const string PRODUCT_UPDATE_BY_IMPORT = "by_import";
        public const string PRODUCT_UPDATE_BY_DIRECT_UPDATE = "by_direct_update";

        //
        public const string PRODUCT_PRICE_IMPORT_BY_IMPORT = "by_import";
        public const string PRODUCT_PRICE_IMPORT_BY_DIRECT_UPDATE = "by_direct_update";
        public const string PRODUCT_PRICE_IMPORT_BY_MASS_ADJUSTMENT = "by_mass_adjust";
        public const string PRODUCT_PRICE_IMPORT_BY_GROSSMARGIN_UPDATE = "by_gross_margin";

        public const string ORDER_STATE_DRAFT = "draft";
        public const string ORDER_STATE_ORDERED = "ordered";
        public const string ORDER_STATE_READY = "ready";
        public const string ORDER_STATE_IN_PROGRESS = "inprogress";
        public const string ORDER_STATE_PARTIALLY_RECEIVED = "partiallyreceived";
        public const string ORDER_STATE_REQUEST = "request";
        public const string ORDER_STATE_PARTIALLY_PICKED = "partiallypicked";
        public const string ORDER_STATE_PICKED = "picked";
        public const string ORDER_STATE_RECEIVED = "received";
        public const string ORDER_STATE_ARCHIVED = "archived";

        public const string ORDER_TYPE_SUPPLIER = "supplier";
        public const string ORDER_TYPE_ADJUSTMENT = "adjustment";
        public const string ORDER_TYPE_RETURN = "return";
        public const string ORDER_TYPE_TRANSFER = "transfer";

        public const string ORDER_PRIORITY_MEDIUM = "medium";
        public const string ORDER_PRIORITY_LOW = "low";
        public const string ORDER_PRIORITY_HIGH = "high";

        public const string CUSTOMER_ORDER_TYPE_OFFER = "offer";
        public const string CUSTOMER_ORDER_TYPE_ORDER = "order";


        public const string PRODUCT_TYPE_PRODUCT = "product";
        public const string PRODUCT_TYPE_WORK = "work";
        public const string PRODUCT_TYPE_GAS = "gas";
        public const string PRODUCT_TYPE_VERKSTEDMATERIELL = "verkstedmateriell";

        // product surcharge type
        public const string SURCHARGE_TYPE_FIXED = "fixed";
        public const string SURCHARGE_TYPE_PERCENTAGE = "percentage";

        //public static string CUSTOMER_ORDER_TYPE_REST_ORDER = "rest_order";

        /************** Warehouse part ends ***********/

        public const int AUTH_METHOD_SHAREPOINT_LOGIN = 1;
        public const int AUTH_METHOD_PASSWORD = 2;
        public const int AUTH_METHOD_TWO_FACTOR = 3;

        public const int DMS_TYPE_SHAREPOINT = 1;
        public const int DMS_TYPE_AZURE_SHARE = 2;

        public static string WIKI_STATUS_DRAFT = "draft";
        public static string WIKI_STATUS_PUBLISHED = "published";

        // TWENTY_FOUR_SEVEN Integration 
        //public const string TWENTY_FOUR_SEVEN_ADDRESS_TYPE_DELIVERY = "delivery";
        //public const string TWENTY_FOUR_SEVEN_ADDRESS_TYPE_VISIT = "visit";
        //public const string TWENTY_FOUR_SEVEN_ADDRESS_TYPE_INVOICE = "invoice";
        //public const string TWENTY_FOUR_SEVEN_ADDRESS_TYPE_POST = "post";
        //Invoice type
        public const int TWENTY_FOUR_SEVEN_INVOICE_TYPE_INVOICE = 1;
        public const int TWENTY_FOUR_SEVEN_INVOICE_TYPE_CREDITNOTE = 2;

        //Supplier Invoice Clarification Staus
        public const int SUPPLIER_INVOICE_STATUS_WAITING_FOR_CLARIFICATION = 1;
        public const int SUPPLIER_INVOICE_STATUS_CLARIFIED = 2;



        public const int EVENT_TYPE_DEVIATION = 1;

        //public const string EARNING = "earning";
        public const string PRICING_MARGIN = "margin";
        public const string DISCOUNT = "discount";
        public const string EARNING = "earning";
        public const string PRODUCT = "product";
        public const string HOUR = "hour";

        public const string PRODUCT_VIEW_TYPE_SIMPLIFIED = "simplified_form";
        public const string PRODUCT_VIEW_TYPE_ADVANCED = "advanced_form";

        public const string ORDER_INVOICE_FOLDER = "Fakturaer";
        public const string INSPECTION_HISTORY = "Inspection report history";

        //kid templates
        public const int KID_TEMPLATE_DEFAULT = 0;
        public const int KID_TEMPLATE_TRUCKTECH = 1;
        public const int KID_TEMPLATE_DBLIKK = 2;
        public const int KID_TEMPLATE_TRUCKTECH_NEW = 3;
        public const int KID_TEMPLATE_6_DIGITS_KID = 4;
        public const int KID_TEMPLATE_FIKEN = 5;
        public const int KID_CUSTOMERNUM_INVOICENUM_CHECKDIGIT_11_DIGITS = 6;
        public const int KID_16DIGIT_CUSTOMERNR_2LEADINGZEROS_INVOICENR_3LEADINGZEROS_CONTROLNR = 7;
        public const int KID_10DIGIT_8DIGITINVOICENUMBER_CONSTANT1_CONTROLNR = 8;
        public const int KID_16DIGIT_7CUSTOMERNR_8INVOICEDIGITS_CHECKDIGIT = 9;
        public const int KID_TEMPLATE_NOSO = 10;
        public const int KID_9DIGIT = 11;
        public const int KID_14DIGIT_6CUSTOMERNR_7INVOICENUMBER_1CHECKDIGIT = 12;
        public const int KID_TEMPLATE_GRONN_ENERGI = 13;
        public const int KID_15DIGIT_7INVOICEDIGITS_7CUSTOMERNR_CHECKDIGIT = 14;

        // background jobs
        public const string BG_JOB_STATUS_NEW = "new";
        public const string BG_JOB_STATUS_INPROGRESS = "inprogress";
        public const string BG_JOB_STATUS_PARTIALLY_COMPLETED = "partially_completed";
        public const string BG_JOB_STATUS_COMPLETED = "completed";
        public const string BG_JOB_STATUS_FAILED = "failed";

        public const string BG_JOB_ACTION_BULK_DOC_META_UPDATE = "bulk_doc_meta_update";
        public const string BG_JOB_ACTION_BULK_DOC_HEADER_FOOTER_UPDATE = "bulk_doc_header_footer_update";
        public const string BG_JOB_ACTION_EXPENSE_REPORT_SHARE = "expense_report_share";
        public const string BG_JOB_ACTION_SYNC_SHAREPOINT_FOLDER_DOCS = "sync_sharepoint_folder_docs";

        public const string BUDGET_TYPE_SIMPLE = "simple";
        public const string BUDGET_TYPE_QUARTERLY = "quarterly";

        public const string RENTAL_PRICE_PERIOD_DAY = "day";
        public const string RENTAL_PRICE_PERIOD_WEEK = "week";
        public const string RENTAL_PRICE_PERIOD_MONTH = "month";
        public const string RENTAL_PRICE_PERIOD_QUARTER = "quarter";

        public const string RENTAL_INVOICE_TYPE_ADVANCE = "advance_invoicing";
        public const string RENTAL_INVOICE_TYPE_POST_PAYMENT = "post_payment_invoicing";

        // Skip Weekends dropdown options
        public const int SKIP_WEEKENDS_NONE = 0;
        public const int SKIP_WEEKENDS_WEEKENDS = 1;
        public const int SKIP_WEEKENDS_SATURDAY = 2;
        public const int SKIP_WEEKENDS_SUNDAY = 3;

        public static List<string> DEFAULT_LANGUAGES = new List<string> { "en", "no" };
        public const string STANDARD_FOOTER = "standard_footer";
        public static List<string> EXCEL_COLUMNS = new List<string>() { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z",
                                                                        "AA", "AB", "AC", "AD", "AE", "AF", "AG", "AH", "AI", "AJ", "AK", "AL", "AM", "AN", "AO", "AP", "AQ", "AR", "AS", "AT", "AU", "AV", "AW", "AX", "AY", "AZ",
                                                                        "BA", "BB", "BC", "BD", "BE", "BF", "BG", "BH", "BI", "BJ", "BK", "BL", "BM", "BN", "BO", "BP", "BQ", "BR", "BS", "BT", "BU", "BV", "BW", "BX", "BY", "BZ",
                                                                        };
        //Return Production sections
        public const string RETURN_PRODUCTION_SECTION_TAKE = "take";
        public const string RETURN_PRODUCTION_SECTION_RETURN = "return";

        public const int RETURN_PRODUCTION_SECTION_TAKE_ID = 1;
        public const int RETURN_PRODUCTION_SECTION_RETURN_ID = 2;

        //product order item production_state
        public const string PRODUCTION_ORDER_ITEM_PRODUCTION_STATE_NOT_STARTED = "not_started";
        public const string PRODUCTION_ORDER_ITEM_PRODUCTION_STATE_STARTED = "started";
        public const string PRODUCTION_ORDER_ITEM_PRODUCTION_STATE_COMPLETED = "completed";

        //Tenant templates
        public const string TENANT_TEMPLATE_DIGITOOL = "digitool";
        public const string TENANT_TEMPLATE_QUALITY_MANAGEMENT = "quality_management";

        public const string PRODUCTION = "production";
        //Stock transactions types
        public const string STOCK_TRANSACTION_TYPE_SUPPLIER_ORDER = "supplier_order";
        public const string STOCK_TRANSACTION_TYPE_ADJUSTMENT_ORDER = "adjustment_order";
        public const string STOCK_TRANSACTION_TYPE_RETURN_ORDER = "return_order";
        public const string STOCK_TRANSACTION_TYPE_PRODUCED = "produced";
        //public const string STOCK_TRANSACTION_TYPE_USED = "used";
        public const string STOCK_TRANSACTION_TYPE_RETURNED = "returned";
        public const string STOCK_TRANSACTION_TYPE_TAKEN = "taken";
        public const string STOCK_TRANSACTION_TYPE_UNI_IMPORT = "uni_import";
        public const string STOCK_TRANSACTION_TYPE_CYCLE_COUNT = "cycle_count";


        // system customization constants
        public const string SYSTEM_CUSTOMIZATION_ORDERDASHBOARD_CHARTBARS = "orderdashboard_chartbars";

        // Appointment constants
        public const string APPOINTMENT_CREATED = "calendar_appointment_created";
        public const string APPOINTMENT_UPDATED = "calendar_appointment_updated";
        public const string APPOINTMENT_REMINDER = "calendar_appointment_reminder";

        public const string APPOINTMENT_REMINDER_ONEHOUR = "one_hour";
        public const string APPOINTMENT_REMINDER_THIRTYMINS = "thirty_mins";

        public const string APPOINTMENT_NOTIFY_IN_MAIL = "by_email";
        public const string APPOINTMENT_NOTIFY_IN_SMS = "by_sms";

        public const string APPOINTMENT_RECURRENT_TYPE_DAY = "day";
        public const string APPOINTMENT_RECURRENT_TYPE_WEEK = "week";
        public const string APPOINTMENT_RECURRENT_TYPE_MONTH = "month";

        public const int INVOICE_PDF_TEMPLATE_DEFAULT = 1;
        public const int INVOICE_PDF_TEMPLATE_URDAL = 2;
        public const int INVOICE_PDF_TEMPLATE_TRUCKTECH = 3;
        public const int INVOICE_PDF_TEMPLATE_DF_RENTAL = 4;
        public const int INVOICE_PDF_TEMPLATE_PRIVATE_CUSTOMER = 5;
        public const int INVOICE_PDF_TEMPLATE_SKAU_BRANNSERVICE = 6;
        public const int INVOICE_PDF_TEMPLATE_ANDHEIM = 7;
        public const int INVOICE_PDF_TEMPLATE_TERMOTEAM = 8;
        public const int INVOICE_PDF_TEMPLATE_ALPHAMASKIN = 9;
        public const int INVOICE_PDF_TEMPLATE_JAKOBSEN = 10;
        public const int INVOICE_PDF_TEMPLATE_POWERMEC = 11;
        public const int INVOICE_PDF_TEMPLATE_DF_WIIG = 12;
        public const int INVOICE_PDF_TEMPLATE_UTSTYRSLEVRENDOREN = 14;
        public const int INVOICE_PDF_TEMPLATE_GODT_VARMT_AS = 15;
        public const int INVOICE_PDF_TEMPLATE_NOSO = 16;
        public const int INVOICE_PDF_TEMPLATE_URD_KLIMA = 17;
        public const int INVOICE_PDF_TEMPLATE_HK_MASKINSERVICE = 18;
        public const int INVOICE_PDF_TEMPLATE_STRYSSE_MEK_AS = 19;
        public const int INVOICE_PDF_TEMPLATE_NORFLO = 20;
        public const int INVOICE_PDF_TEMPLATE_SANDHAUG = 21;

        // Lead excel import
        public const string LEAD_IMPORT_DUPLICATES_IN_EXCEL = "duplicates_from_excel";
        public const string LEAD_IMPORT_DUPLICATES_FROM_SYSTEM = "duplicates_from_system";
        public const string EQUIPMENT_INSPECTION_BY_ORDER = "inspection_by_order";
        public const string EQUIPMENT_DEFAULT_INSPECTION = "default_inspection";

        public const string INSPECTION_STATUS_NOT_CONTROLLED = "not_controlled";
        public const string INSPECTION_STATUS_NOT_APPROVED = "not_approved";
        public const string INSPECTION_STATUS_APPROVED = "approved";
        public const string INSPECTION_STATUS_REPAIRED_APPROVED = "repaired_approved";
        public const string INSPECTION_STATUS_OVERDUE = "overdue";
        public const string INSPECTION_STATUS_REPAIRED_APPROVED_WITH_REMARKS = "repaired_approved_with_remarks";
        public const string INSPECTION_STATUS_APPROVED_WITH_REMARKS = "approved_with_remarks";

        // Inspection history type
        public const string INSPECTION_HISTORY_TYPE_ARCHIVE = "archive";
        public const string INSPECTION_HISTORY_TYPE_SHARE = "share";

        //common background jobs status
        public const int COMMON_BACKGROUND_JOB_STATUS_OPEN = 1;
        public const int COMMON_BACKGROUND_JOB_STATUS_COMPLETED = 2;
        public const int COMMON_BACKGROUND_JOB_STATUS_ERROR = 3;

        // Project chart data
        public const string PROJECT_CHART = "project";
        public const string DASHBOARD_CHART = "dashboard";


        // First page custom template script constants
        public const string LAKK_SPESIALISTEN_AS_FIRST_PAGE_TEMPLATE = "LAKK_SPESIALISTEN_AS_FIRST_PAGE_TEMPLATE";

        //MS consents
        public const string MS_CONSENTS = "all_basics,outlook_sync,mail,mail_send";

        // Customer history types
        public const string CUSTOMER_CREATED = "customer_created";
        public const string CUSTOMER_UPDATED = "customer_updated";

        // Customer history types
        public const string PRODUCT_CREATED = "product_created";
        public const string PRODUCT_UPDATED = "product_updated";
        public const string PRODUCT_CREATED_FROM_EXCEL_IMPORT = "product_created_from_excel_import";
        public const string PRODUCT_UPDATED_FROM_EXCEL_IMPORT = "product_updated_from_excel_import";

        // Appointment Recurrent type
        public const string THIS_EVENT_ONLY = "this_event_only";
        public const string UPCOMING_EVENTS = "upcoming_events";
        public const string ALL_EVENTS_IN_SERIES = "all_events_in_series";

        // Invoice Payment type
        public const string BANK = "bank";
        public const string CASHIER = "cashier";

        // lead constants
        public const string LEAD_STATUS_CHANGED = "status_changed";

        public const string OFFER_FILTER_NO_ZONE = "no_zone";

        // booking constants
        public const string BOOKING_SEND_NOTIFICATION_EQUIPMENT = "booking_send_notification";
        public const string BOOKING_SEND_NOTIFICATION_ORDER = "booking_send_notification_order";
        public const int BOOKING_STATUS_OPEN = 1;
        public const int BOOKING_STATUS_CANCELLED = 3;
        public const int BOOKING_STATUS_CLOSED = 2;

        // offer constants
        public const string ORDER_ORDER_NOTIFICATION = "order_order_notification";
        public const string OFFER_OFFER_NOTIFICATION = "offer_offer_notification";

        // expense constants
        public const string EXPENSE_SENDPDF_NOTIFICATION = "expense_sendpdf_email";

        //notification status
        public const int NOTIFICATION_STATUS_INFO = 1;
        public const int NOTIFICATION_STATUS_DOWNLOAD_READY = 2;
        public const int NOTIFICATION_STATUS_ERROR = 3;
        public const int NOTIFICATION_STATUS_SUCCESS = 4;

        public const string INSPECTION_CONTROL_TYPE_YEARLY = "yearly";
        public const string INSPECTION_CONTROL_TYPE_PERIODIC = "periodic";

        public const string INSPECTION_INTERVAL_TYPE_MONTHLY = "month";
        public const string INSPECTION_INTERVAL_TYPE_HOURLY = "hour";
        public const string INSPECTION_INTERVAL_TYPE_DAILY = "hour";
        public const string INSPECTION_INTERVAL_TYPE_WEEKLY = "week";
        public const string INSPECTION_INTERVAL_TYPE_YEARLY = "year";

        public const string VISMA_LAKKS_CONTACT_SYNC_STATUS_APPROVED = "approved";
        public const string VISMA_LAKKS_CONTACT_SYNC_STATUS_DENIED = "denied";
        public const string VISMA_LAKKS_CONTACT_SYNC_STATUS_FAILED = "failed";

        //Customer paymentmethod
        public const int SERVICECONTRACT_STATUS_ACTIVE = 1;
        public const int SERVICECONTRACT_STATUS_INACTIVE = 0;
        public const int SERVICECONTRACT_STATUS_ENDED= 2;

        // Order material code generator prints
        public static string MATERIAL_LABEL = "common";
        public static string MATERIAL_HOSE_LABEL = "hose";

        // INVOICE factoring File types for SOAP integration
        public static string INVOICE_CUSTOMER_TYPE = "customer";
        public static string INVOICE_FACTORING_TYPE = "factoring";
        public static string INVOICE_FAKTURA_TYPE = "faktura";

        public static string PAYMENTMETHOD1_DIRECT = "Direkte";
        public static string PAYMENTMETHOD1_DIRECT_LOWERCASE = "direkte";
        public static string PAYMENTMETHOD1_DIRECT_EN = "Direct";
        public static string PAYMENTMETHOD1_DIRECT_EN_LOWERCASE = "direct";

        public const string ENABLE_NETPRICE_OPTION = "EnableCustomerNetPrice";
        public const string ENABLE_PAYMENTMETHOD1 = "EnablePaymentMethod1";


        public const int CUSTOMER_STATE_BUYING_CUSTOMER = 1;
        public const int CUSTOMER_STATE_POTENTIAL_CUSTOMER = 2;
        public const int CUSTOMER_STATE_SUPPLIER = 3;

        public const string CUSTOMER_STATE_BUYING_CUSTOMER_TEXT_ID = "buying";
        public const string CUSTOMER_STATE_POTENTIAL_CUSTOMER_TEXT_ID = "potential";
        public const string CUSTOMER_STATE_SUPPLIER_TEXT_ID = "supplier";

        public const string LANGUAGE_EN = "en";
        public const string LANGUAGE_NO = "no";

        public const string LOCATION_NORWEGIAN = "norwegian";
        public const string LOCATION_FOREIGN = "foreign";

        public static int? PAYMENTMETHOD1_SAVE_AND_MAIL = 1;
        public static int? PAYMENTMETHOD1_SAVE_AND_EHF = 2;
        public static int? PAYMENTMETHOD1_SHOPIFY = 3;

        // ENABLE/DISABLE MODULE
        public static string ENABLEHOSE_GENERATION = "EnableHoseGeneration";
        public static string PRINT_ONLY_PACKAGE_FOR_PACKING = "PrintOnlyPackageForPacking";
        public static string AUTO_SEND_CERTIFICATE_WHEN_INVOICED = "AutoSendCertificateWhenInvoiced";
        public static string ENABLE_CERTIFICATE_GENERATION = "EnableCertificateGeneration";
        public static string INCLUDE_TASK_PERFORMED_IN_EHF = "IncludeTasksPerformedInEHF";
        public static string SHOULD_STOP_COSTANDSALEPRICE_CALCULATION_FOR_OPENSTRUCTURE_PACKAGE = "ShouldStopCostAndSalePriceCalculationForOpenStructure";
        public static string SENDNOTIFICATION_ABOUT_SALEORDER = "SendNotificationAboutSaleOrderPicking";
        public static List<string> HOSE_CODE_TYPES = new List<string>() { "hose", "sleeve", "coupling" };

        //Offer History Type
        public const string OFFER_HISTORY_TYPE_MAIL = "Mail";
        public const string OFFER_HISTORY_TYPE_SMS = "Sms";

        //Auth types
        public const string GOOGLE_AUTH = "google";
        public const string MICROSOFT_AUTH = "microsoft";
        public const string NORMAL_AUTH = "other";

        //using it for ticket auto assign of status and user/group
        public const string EMAIL_MUST_BE_FROM = "from";
        public const string EMAIL_MUST_BE_TO = "to";

        public static string NO_MESSAGE_ID_PREFIX = "no_mail_id";
        // Equipment
        public const int MAX_EQUIPMENT_EXPORT_LIMIT = 501;

        // Mail bounce handler
        public const string EMAIL_BOUNCED = "bounced";
        public const string NOTIFICATION_TYPE_WHEN_MAIL_BOUNCED_FOR_SENDER = "sender";
        public const string NOTIFICATION_TYPE_WHEN_MAIL_BOUNCED_CUSTOM_RECEIVER = "default_receivers";
        public const string NOTIFICATION_TYPE_WHEN_MAIL_BOUNCED_NOTIFY_NONE = "none";
        // Timer Status
        public const int TIMER_STATUS_ACTIVE = 1;
        public const int TIMER_STATUS_INACTIVE = 0;

        // POWERMEC VAT display SALE TYPE Id
        public const int POWERMEC_SALE_TYPE_FOR_SEK = 2;
        public const int POWERMEC_SALE_TYPE_FOR_NOK = 6;

        public const string SEABROKERS_DOMAIN = "seabrokers_no";

        //DIGIQUIP
        public const string DIGIQUIP_DIGIQUIP_QR = "digiquip_qr";
        public const string DIGIQUIP_DIGIQUIP_HOST = "qr.digiquip.com";
        //Order earning and discount and saletypefrom!
        public const string ORDER_EARNINGANDDISCOUNT_SALETYPE_FROM_CUSTOMER = "customer";
        public const string ORDER_EARNINGANDDISCOUNT_SALETYPE_FROM_INVOICETO_CUSTOMER = "invoiceto_customer";

        // New pricing source type constants
        public const string PRICING_SOURCE_ORDER_CUSTOMER = "OrderCustomer";
        public const string PRICING_SOURCE_INVOICE_TO = "InvoiceTo";

        public const string STALFORS_ORDER_REFERENCE_DEFAULT = "default";
        public const string STALFORS_ORDER_REFERENCE_YOURREFERENCE = "your_reference";
        public const string STALFORS_ORDER_REFERENCE_REFERENCECOMMENT = "referencecomment";
        // Purchase order folder name
        public const string PURCHASE_ORDER_FOLDER_NAME = "Bestillinger";

        // Alternative products
        public const string RELATION_TYPE_SCRAP = "replaced_by_scrap";
        public const string RELATION_TYPE_USE_UP_STOCK = "replaced_by_stock";
        public const string RELATION_TYPE_ALTERNATIVE = "alternative";
        public const string FIELD_NAME_ALTERNATIVE_NUMBERS = "alternativenumbers";
    }
}
