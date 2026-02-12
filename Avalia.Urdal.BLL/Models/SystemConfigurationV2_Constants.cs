using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Models
{
    public static class SystemConfigurationV2_Constants
    {
        public const string INCLUDE_PROJECTLEADR_IN_ORDER_OUTLOOK_EVENT = "include_projectleadr_in_order_outlook_event";
        public const string SHOW_EQUIPMENT_ON_RESOURCE_PLANNER = "show_eq_on_resource_planner";
        public const string ENABLE_SIMPLIFIED_PRODUCT_PAGINATION = "EnableSimplifiedProductPagination";
        public const string ENABLE_SIMPLIFIED_PRODUCT_SEARCH = "EnableSimplifiedProductSearch";

        public const string MAKE_TIMETELLER_CUSTOMER_REFNR_REQUIRED_IN_CHECKLIST = "Make_Timeteller_Customer_Refnr_Required_In_Checklist";
        public const string LEAVE_TIMETELLER_EMPTY_AND_REQUIRED_IN_CHECKLIST = "leave_timeteller_empty_and_required_in_checklist";

        public const string CONSIDER_ORDER_AS_OFFER = "Consider_Order_As_Offer";
        public const string ALLOW_TO_SET_OWN_CONTROL_NUMBER = "Allow_To_Set_Own_Control_Number";

        public const string MAKE_RESPONSIBLE_MANDATORY_WHEN_ORDER_STARTDATE_ENDDATE_ARE_FILLED = "Make_Responsible_Mandatory_When_Order_Startdate_Enddate_Are_Filled";
        public const string ORDER_PDF_SHOW_PRICES_CHECKED_DEFAULT = "order_pdf_show_prices_checked_default";
        
        public const string SHOW_SUPPLIER_NUMBER_INSTEAD_PRODUCT_NUMBER_SUPPLIER_PDF = "Show_Supplier_Number_Instead_Product_Number_Supplier_Pdf";
        public const string DISABLE_HIDE_LOCATION_ON_SUPPLIER_ORDER_PDF = "Disable_Hide_Location_On_Supplier_Order_Pdf";

        public const string MAKE_PRODUCT_NUMBER_NOT_REQUIRED = "Make_Product_Number_Not_Required";
        public const string SET_SYNCTOPO_FLASG_AS_TRUE_WHILE_EQUIP_CREATE = "set_synctopo_flag_as_true_while_equip_create";


        public const string SHOW_CHECKLIST_IMAGES_IN_MODULE_IMAGES_TAB = "Show_checklist_images_in_module_images_tab";
        public const string ACTIVATE_REST_ORDER = "ActivateRestOrder";
        public const string ENABLE_PRODUCT_SHORTNAME_SEARCH = "EnableProductShortNameSearch";

        public const string SHOW_INSPECTION_STATUS_PDF_WATERMARK = "show_inspection_status_as_watermark";
        public const string SET_CURRENT_DATE_ON_NEXT_INSPECTION_NOT_APPROVED_ON_CHECKLIST = "set_current_date_on_next_inspection_not_approved_on_checklist";
        public const string USE_CRM_REFERENCE_ON_ORDERS_AND_INVOICES = "use_crm_reference_on_order_and_invoice";
    }
}
