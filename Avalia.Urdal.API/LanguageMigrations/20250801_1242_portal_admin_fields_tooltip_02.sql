IF OBJECT_ID('tempdb..#TempTranslations') IS NOT NULL
    DROP TABLE #TempTranslations;
   
-- Create a temporary table to store translations
CREATE TABLE #TempTranslations (
    [SectionKey] NVARCHAR(100),
    [Key] NVARCHAR(100),
    [En_Value] NVARCHAR(MAX),
    [No_Value] NVARCHAR(MAX),
    [Po_Value] NVARCHAR(MAX),
    [Sw_Value] NVARCHAR(MAX)
);

-- Insert values into the temporary table
INSERT INTO #TempTranslations ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
VALUES 
    (N'portalinfo', N'name', N'Name of the tenant', N'Name of the tenant', N'Name of the tenant', N'Name of the tenant'),
    (N'portalinfo', N'customerdomain', N'Customer domain', N'Customer domain', N'Customer domain', N'Customer domain'),
    (N'portalinfo', N'customersubdomain', N'Customer sub-domain', N'Customer sub-domain', N'Customer sub-domain', N'Customer sub-domain'),
    (N'portalinfo', N'tenanttemplate', N'Tenant template', N'Tenant template', N'Tenant template', N'Tenant template'),
    (N'portalinfo', N'defaultcurrency', N'Default currency', N'Default currency', N'Default currency', N'Default currency'),
    (N'portalinfo', N'allowalluserunderorganizationtologin', N'Allow organization users to login', N'Allow organization users to login', N'Allow organization users to login', N'Allow organization users to login'),
    (N'portalinfo', N'notusingsharepoint', N'Enable this to ensure not using sharepoint for storage', N'Enable this to ensure not using sharepoint for storage', N'Enable this to ensure not using sharepoint for storage', N'Enable this to ensure not using sharepoint for storage'),
    (N'portalinfo', N'isactive', N'Activates the tenant', N'Activates the tenant', N'Activates the tenant', N'Activates the tenant'),
    (N'portalinfo', N'haveoutlookeventsync', N'Enable outlook event sync', N'Enable outlook event sync', N'Enable outlook event sync', N'Enable outlook event sync'),
    (N'portalinfo', N'showonlymydepartmentusers', N'Show only my department users', N'Show only my department users', N'Show only my department users', N'Show only my department users'),

    (N'portalinfo', N'invoice_pdf_template_file_id', N'Invoice pdf template', N'Invoice pdf template', N'Invoice pdf template', N'Invoice pdf template'),
    (N'portalinfo', N'kidnumbertemplate', N'Select KID number template', N'Select KID number template', N'Select KID number template', N'Select KID number template'),
    (N'portalinfo', N'customernumberforkidnumbergeneration', N'Enter customernumber for kid number generation', N'Enter customernumber for kid number generation', N'Enter customernumber for kid number generation', N'Enter customernumber for kid number generation'),
    (N'portalinfo', N'dontshowproductnumberininvoicepdfandehf', N'Hide productnumber ininvoice PDF and EHF', N'Hide productnumber ininvoice PDF and EHF', N'Hide productnumber ininvoice PDF and EHF', N'Hide productnumber ininvoice PDF and EHF'),
    (N'portalinfo', N'autosettoinvoiceonlywhenallareinvoiced', N'Auto set to invoice only when all are invoiced', N'Auto set to invoice only when all are invoiced', N'Auto set to invoice only when all are invoiced', N'Auto set to invoice only when all are invoiced'),
    (N'portalinfo', N'hideequipmentdetailsoninvoice', N'Hide equipment details on invoice', N'Hide equipment details on invoice', N'Hide equipment details on invoice', N'Hide equipment details on invoice'),
    (N'portalinfo', N'hasakontocalculation', N'Has Akonto calculation', N'Has Akonto calculation', N'Has Akonto calculation', N'Has Akonto calculation'),
    (N'portalinfo', N'dontgeneratekidininvoice', N'Don''t generate KID in invoice', N'Don''t generate KID in invoice', N'Don''t generate KID in invoice', N'Don''t generate KID in invoice'),
    (N'portalinfo', N'enableeinvoice', N'Enable invoice', N'Enable invoice', N'Enable invoice', N'Enable invoice'),
    (N'portalinfo', N'isorderinvoicedonce', N'Is order invoiced once?', N'Is order invoiced once?', N'Is order invoiced once?', N'Is order invoiced once?'),
    (N'portalinfo', N'showavaliaprintservice', N'Show Avalia print service', N'Show Avalia print service', N'Show Avalia print service', N'Show Avalia print service'),
    (N'portalinfo', N'setordernroninvoicereference', N'Set order nr. on invoice reference', N'Set order nr. on invoice reference', N'Set order nr. on invoice reference', N'Set order nr. on invoice reference'),
    (N'portalinfo', N'invoiceusestralforsapi', N'Use Stralfors API', N'Use Stralfors API', N'Use Stralfors API', N'Use Stralfors API'),
    (N'portalinfo', N'invoicestralforsactionid', N'Use custom Stralfors action Id', N'Use custom Stralfors action Id', N'Use custom Stralfors action Id', N'Use custom Stralfors action Id'),

    (N'portalinfo', N'order_confirmation_pdf_template_file_id', N'Choose order confirmation pdf template', N'Choose order confirmation pdf template', N'Choose order confirmation pdf template', N'Choose order confirmation pdf template'),
    (N'portalinfo', N'order_service_report_pdf_template_id', N'Choose service report pdf template', N'Choose service report pdf template', N'Choose service report pdf template', N'Choose service report pdf template'),
    (N'portalinfo', N'order_packing_slip_pdf_template_id', N'Choose packing slip report pdf template', N'Choose packing slip report pdf template', N'Choose packing slip report pdf template', N'Choose packing slip report pdf template'),
    (N'portalinfo', N'proforma_faktura_pdf_template_id', N'Choose proforma faktura pdf template', N'Choose proforma faktura pdf template', N'Choose proforma faktura pdf template', N'Choose proforma faktura pdf template'),

    (N'portalinfo', N'order_rental_confirmation_pdf_template_id', N'Choose rental order confirmation template', N'Choose rental order confirmation template', N'Choose rental order confirmation template', N'Choose rental order confirmation template'),

    (N'portalinfo', N'offer_report_pdf_template_file_id', N'Choose offer report pdf template', N'Choose offer report pdf template', N'Choose offer report pdf template', N'Choose offer report pdf template'),

    (N'portalinfo', N'enable_disable_module_panel', N'Enable or disable modules', N'Enable or disable modules', N'Enable or disable modules', N'Enable or disable modules'),
    (N'portalinfo', N'integration_panel', N'Select integrations', N'Select integration', N'Select integration', N'Select integration'),
    (N'portalinfo', N'language_panel', N'Select languages', N'Select language', N'Select language', N'Select language'),
    (N'portalinfo', N'dashboardoption_panel', N'Select dashboard options', N'Select dashboard options', N'Select dashboard options', N'Select dashboard options'),

    (N'portalinfo', N'hasprojectmodule', N'Enable project module', N'Enable project module', N'Enable project module', N'Enable project module'),
    (N'portalinfo', N'make_project_field_required', N'Make project field required', N'Make project field required', N'Make project field required', N'Make project field required'),
    (N'portalinfo', N'make_create_order_option_enabled', N'Make create order option as enabled', N'Make create order option as enabled', N'Make create order option as enabled', N'Make create order option as enabled'),
    (N'portalinfo', N'hasbrreglookup', N'Enable BRREG lookup', N'Enable BRREG lookup', N'Enable BRREG lookup', N'Enable BRREG lookup'),
    (N'portalinfo', N'has1881lookup', N'Enable 1881 lookup', N'Enable 1881 lookup', N'Enable 1881 lookup', N'Enable 1881 lookup'),
    (N'portalinfo', N'autoimportsupplierinvoices', N'Auto import supplier invoices', N'Auto import supplier invoices', N'Auto import supplier invoices', N'Auto import supplier invoices'),
    (N'portalinfo', N'canappendorganizationnumberpostfix', N'Can append organization number postfix?', N'Can append organization number postfix?', N'Can append organization number postfix?', N'Can append organization number postfix?'),
    (N'portalinfo', N'showcheckboxtonotifiyadditionalwork', N'Show checkbox to notifiy additional work', N'Show checkbox to notifiy additional work', N'Show checkbox to notifiy additional work', N'Show checkbox to notifiy additional work'),
    (N'portalinfo', N'include_projectleader_also_in_myorders', N'Include project leader in my orders', N'Include project leader in my orders', N'Include project leader in my orders', N'Include project leader in my orders'),
    (N'portalinfo', N'defaultcustomertype', N'Default customer type', N'Default customer type', N'Default customer type', N'Default customer type'),
    (N'portalinfo', N'tracknumberofphonecall', N'Enable phone call tracking', N'Enable phone call tracking', N'Enable phone call tracking', N'Enable phone call tracking'),
    (N'portalinfo', N'enable_only_po_to_digitool_sync', N'Enable only PO to Digitool sync', N'Enable only PO to Digitool sync', N'Enable only PO to Digitool sync', N'Enable only PO to Digitool sync'),
    (N'portalinfo', N'customerformtemplate', N'Customer form template', N'Customer form template', N'Customer form template', N'Customer form template'),
    (N'portalinfo', N'showfaciltiesaddress', N'Show facilities address', N'Show facilities address', N'Show facilities address', N'Show facilities address'),
    (N'portalinfo', N'issuppliersyncfromexternal', N'Sync supplier from external', N'Sync supplier from external', N'Sync supplier from external', N'Sync supplier from external'),
    (N'portalinfo', N'showemployeekickback', N'Show employee kickback', N'Show employee kickback', N'Show employee kickback', N'Show employee kickback'),
    (N'portalinfo', N'useoffersendersystememail', N'Set system email as default for offer sending', N'Set system email as default for offer sending', N'Set system email as default for offer sending', N'Set system email as default for offer sending'),
    (N'portalinfo', N'sendnotificationaboutsaleorderpicking', N'Send notification about sales orders with stock available', N'Send notification about sales orders with stock available', N'Send notification about sales orders with stock available', N'Send notification about sales orders with stock available'),
    (N'portalinfo', N'enablehosegeneration', N'Enable hose generation', N'Enable hose generation', N'Enable hose generation', N'Enable hose generation'),
    (N'portalinfo', N'enablecertificategeneration', N'Enable certificate generation', N'Enable certificate generation', N'Enable certificate generation', N'Enable certificate generation'),
    (N'portalinfo', N'enablevippspayment', N'Enable VIPPS payment', N'Enable VIPPS payment', N'Enable VIPPS payment', N'Enable VIPPS payment'),
    (N'portalinfo', N'enableorderproductonlist', N'Enable orderproduct order on list', N'Enable orderproduct order on list', N'Enable orderproduct order on list', N'Enable orderproduct order on list'),
    (N'portalinfo', N'enablepaymentmethod1', N'Enable payment method1', N'Enable payment method1', N'Enable payment method1', N'Enable payment method1'),
    (N'portalinfo', N'enableofferprobability', N'Enable offer probability', N'Enable offer probability', N'Enable offer probability', N'Enable offer probability'),
    (N'portalinfo', N'enablecustomeraddon', N'Enable supplier addon', N'Enable supplier addon', N'Enable supplier addon', N'Enable supplier addon'),
    (N'portalinfo', N'enablecustomernetprice', N'Enable customer net price', N'Enable customer net price', N'Enable customer net price', N'Enable customer net price'),
    (N'portalinfo', N'enablestoresales', N'Enable store sales', N'Enable store sales', N'Enable store sales', N'Enable store sales'),
    (N'portalinfo', N'enablecommercialinvoice', N'Enable commercial invoice', N'Enable commercial invoice', N'Enable commercial invoice', N'Enable commercial invoice'),
    (N'portalinfo', N'enablelabelgeneration', N'Enable label generation', N'Enable label generation', N'Enable label generation', N'Enable label generation'),
    (N'portalinfo', N'imageforlabelgeneration', N'Convert the image to ZPL format and put it here', N'Convert the image to ZPL format and put it here', N'Convert the image to ZPL format and put it here', N'Convert the image to ZPL format and put it here'),
    (N'portalinfo', N'printonlypackageforpacking', N'Show only package for packing report', N'Show only package for packing report', N'Show only package for packing report', N'Show only package for packing report'),
    (N'portalinfo', N'showdownloadalloptiononpackinglist', N'Enable option to download all products on packing slip', N'Enable option to download all products on packing slip', N'Enable option to download all products on packing slip', N'Enable option to download all products on packing slip'),
    (N'portalinfo', N'shouldstopcostandsalepricecalculationforopenstructure', N'Stop price calculation for open structure whn overwritten', N'Stop price calculation for open structure whn overwritten', N'Stop price calculation for open structure whn overwritten', N'Stop price calculation for open structure whn overwritten'),
    (N'portalinfo', N'allowmailsending', N'Allow mail sending', N'Allow mail sending', N'Allow mail sending', N'Allow mail sending'),
    (N'portalinfo', N'requirefacilityinterval', N'Require interval in facility address', N'Require interval in facility address', N'Require interval in facility address', N'Require interval in facility address'),
    (N'portalinfo', N'show_checklist_images_in_module_images_tab', N'Show checklist images in module images tab', N'Show checklist images in module images tab', N'Show checklist images in module images tab', N'Show checklist images in module images tab'),

    (N'portalinfo', N'get_hour_cost_from_employee', N'Get hour cost from employee', N'Get hour cost from employee', N'Get hour cost from employee', N'Get hour cost from employee'),
    (N'portalinfo', N'hourenterstyle', N'Choose hour add type', N'Choose hour add type', N'Choose hour add type', N'Choose hour add type'),
    (N'portalinfo', N'enableloggedhours', N'Enable hour view on calendar', N'Enable hour view on calendar', N'Enable hour view on calendar', N'Enable hour view on calendar'),
    (N'portalinfo', N'autoapproveandinvoicehours_enabled', N'Auto approve hours and add to billing', N'Auto approve hours and add to billing', N'Auto approve hours and add to billing', N'Auto approve hours and add to billing'),

    (N'portalinfo', N'hasequipmentandfacilityaddress', N'Having equipments & facilities address?', N'Having equipments & facilities address?', N'Having equipments & facilities address?', N'Having equipments & facilities address?'),
    (N'portalinfo', N'showequipmentinfoinorderconfirmationpdf', N'Show equipment info in order confirmation pdf', N'Show equipment info in order confirmation pdf', N'Show equipment info in order confirmation pdf', N'Show equipment info in order confirmation pdf'),
    (N'portalinfo', N'makeequipmentnumberautoincrement', N'Equipment number auto increment', N'Equipment number auto increment', N'Equipment number auto increment', N'Equipment number auto increment'),
    (N'portalinfo', N'nextequipmentnumber', N'Next equipment number', N'Next equipment number', N'Next equipment number', N'Next equipment number'),
    (N'portalinfo', N'equipment_as_machine', N'Equipment as Machine', N'Equipment as Machine', N'Equipment as Machine', N'Equipment as Machine'),
    (N'portalinfo', N'equipment_having_sensors', N'Equipment having sensors', N'Equipment having sensors', N'Equipment having sensors', N'Equipment having sensors'),
    (N'portalinfo', N'equipment_as_trackingdevice', N'Equipment as tracking device', N'Equipment as tracking device', N'Equipment as tracking device', N'Equipment as tracking device'),
    (N'portalinfo', N'disableequipmentserialnumber', N'Disable serial number editing', N'Disable serial number editing', N'Disable serial number editing', N'Disable serial number editing'),
    (N'portalinfo', N'show_eq_on_resource_planner', N'Show Equipment number on resource planner', N'Show Equipment number on resource planner', N'Show Equipment number on resource planner', N'Show Equipment number on resource planner'),
    (N'portalinfo', N'concat_all_models_labels_show_it_on_modeldetails', N'Concat all models labels show it on model details', N'Concat all models labels show it on model details', N'Concat all models labels show it on model details', N'Concat all models labels show it on model details'),
    (N'portalinfo', N'always_show_all_equipment_details_from_settings', N'Always show all equipment details from settings', N'Always show all equipment details from settings', N'Always show all equipment details from settings', N'Always show all equipment details from settings'),
    (N'portalinfo', N'set_synctopo_flag_as_true_while_equip_create', N'Set synctopo flag as true while equip. create', N'Set synctopo flag as true while equip. create', N'Set synctopo flag as true while equip. create', N'Set synctopo flag as true while equip. create'),

    (N'portalinfo', N'price_per_day', N'Price per day', N'Price per day', N'Price per day', N'Price per day'),
    (N'portalinfo', N'price_per_month', N'Next equipment number', N'Next equipment number', N'Next equipment number', N'Next equipment number'),
    (N'portalinfo', N'start_fee', N'Start fee', N'Start fee', N'Start fee', N'Start fee'),

    (N'portalinfo', N'inspectionby', N'Choose default inspected by', N'Choose default inspected by', N'Choose default inspected by', N'Choose default inspected by'),
    (N'portalinfo', N'allow_to_set_own_control_number', N'Allow own controll number for inspections', N'Allow own controll number for inspections', N'Allow own controll number for inspections', N'Allow own controll number for inspections'),
    (N'portalinfo', N'send_equipment_inspection_summary_on_every_month', N'Send equipment inspection summary on every month', N'Send equipment inspection summary on every month', N'Send equipment inspection summary on every month', N'Send equipment inspection summary on every month'),

    (N'portalinfo', N'hasproductionmodule', N'Enable production module', N'Enable production module', N'Enable production module', N'Enable production module'),
    (N'portalinfo', N'productiontype', N'Select production type', N'Select production type', N'Select production type', N'Select production type'),
    (N'portalinfo', N'productionmodulelayout', N'Select production module layout', N'Select production module layout', N'Select production module layout', N'Select production module layout'),
    (N'portalinfo', N'haslabelprintingonproduct', N'Has label printing on product?', N'Has label printing on product?', N'Has label printing on product?', N'Has label printing on product?'),
    (N'portalinfo', N'hideproductionordertabs', N'Hide production order tabs', N'Hide production order tabs', N'Hide production order tabs', N'Hide production order tabs'),

    (N'portalinfo', N'warehouseenabled', N'Enable warehouse', N'Enable warehouse', N'Enable warehouse', N'Enable warehouse'),
    (N'portalinfo', N'initialstockenabled', N'Activate initial stock popup', N'Activate initial stock popup', N'Activate initial stock popup', N'Activate initial stock popup'),
    (N'portalinfo', N'enableproductstockitem', N'Enable product stock item', N'Enable product stock item', N'Enable product stock item', N'Enable product stock item'),
    (N'portalinfo', N'disable_hide_location_on_supplier_order_pdf', N'Disable & hide location on supplier order pdf', N'Disable & hide location on supplier order pdf', N'Disable & hide location on supplier order pdf', N'Disable & hide location on supplier order pdf'),
    (N'portalinfo', N'show_supplier_number_instead_product_number_supplier_pdf', N'Show supplier number instead product number supplier pdf', N'Show supplier number instead product number supplier pdf', N'Show supplier number instead product number supplier pdf', N'Show supplier number instead product number supplier pdf'),
    (N'portalinfo', N'make_product_number_not_required', N'Make product number not required', N'Make product number not required', N'Make product number not required', N'Make product number not required'),
    (N'portalinfo', N'showproductnumberbydefaultonpackingslip', N'Show product number on packing slip by default', N'Show product number on packing slip by default', N'Show product number on packing slip by default', N'Show product number on packing slip by default'),
    (N'portalinfo', N'supplier_order_pdf_template_file_id', N'Choose supplier order pdf template', N'Choose supplier order pdf template', N'Choose supplier order pdf template', N'Choose supplier order pdf template'),

    (N'portalinfo', N'isgenerateprojectnumber', N'Has auto generate project number', N'Has auto generate project number', N'Has auto generate project number', N'Has auto generate project number'),
    (N'portalinfo', N'projectnumberstartsat', N'Set project number start', N'Set project number start', N'Set project number start', N'Set project number start'),
    (N'portalinfo', N'resourceplannershowprojectnr', N'Show project number on resource planner', N'Show project number on resource planner', N'Show project number on resource planner', N'Show project number on resource planner'),
    (N'portalinfo', N'projectautoimportsupplierinvoice', N'Keep "Auto supplier import invoices" enabled by default', N'Keep "Auto supplier import invoices" enabled by default', N'Keep "Auto supplier import invoices" enabled by default', N'Keep "Auto supplier import invoices" enabled by default'),

    (N'portalinfo', N'setorderenddate_next30thday', N'Set order end date as next 30th day', N'Set order end date as next 30th day', N'Set order end date as next 30th day', N'Set order end date as next 30th day'),
    (N'portalinfo', N'setorderdateasendofyear', N'Set order date as end of year', N'Set order date as end of year', N'Set order date as end of year', N'Set order date as end of year'),
    (N'portalinfo', N'hide_add_rates_from_overview', N'Hide add rates from overview', N'Hide add rates from overview', N'Hide add rates from overview', N'Hide add rates from overview'),
    (N'portalinfo', N'hide_add_hours_from_overview', N'Hide add hours from overview', N'Hide add hours from overview', N'Hide add hours from overview', N'Hide add hours from overview'),
    (N'portalinfo', N'orderstatusfollowsresponsiblestatus', N'Change order''s status by responsible status', N'Change order''s status by responsible status', N'Change order''s status by responsible status', N'Change order''s status by responsible status'),
    (N'portalinfo', N'make_responsible_mandatory_when_order_startdate_enddate_are_filled', N'Make responsible mandatory when order startdate and enddate are filled', N'Make responsible mandatory when order startdate and enddate are filled', N'Make responsible mandatory when order startdate and enddate are filled', N'Make responsible mandatory when order startdate and enddate are filled'),
    (N'portalinfo', N'consider_order_as_offer', N'Consider order as offer', N'Consider order as offer', N'Consider order as offer', N'Consider order as offer'),
    (N'portalinfo', N'show_products_in_order_detail', N'Show products in order detail', N'Show products in order detail', N'Show products in order detail', N'Show products in order detail'),
    (N'portalinfo', N'order_pdf_show_prices_checked_default', N'Order pdf show prices enabled by default', N'Order pdf show prices enabled by default', N'Order pdf show prices enabled by default', N'Order pdf show prices enabled by default'),
    (N'portalinfo', N'showprefixforordercomments', N'Date and Initial prefix for order comments', N'Date and Initial prefix for order comments', N'Date and Initial prefix for order comments', N'Date and Initial prefix for order comments'),
    (N'portalinfo', N'autosendcertificatewheninvoiced', N'Send certificate when invoice is created', N'Send certificate when invoice is created', N'Send certificate when invoice is created', N'Send certificate when invoice is created'),
    (N'portalinfo', N'showplacementinordersequipment', N'Show placement in order''s equipment', N'Show placement in order''s equipment', N'Show placement in order''s equipment', N'Show placement in order''s equipment'),
    (N'portalinfo', N'include_projectleadr_in_order_outlook_event', N'Include project leader in order outlook event', N'Include project leader in order outlook event', N'Include project leader in order outlook event', N'Include project leader in order outlook event'),
    (N'portalinfo', N'has_autogenerate_order_name', N'Has auto generate order name', N'Has auto generate order name', N'Has auto generate order name', N'Has auto generate order name'),
    (N'portalinfo', N'automated_order_name_format', N'Automated order name format', N'Automated order name format', N'Automated order name format', N'Automated order name format'),
    (N'portalinfo', N'enabletimestamp', N'Enable Timestamp', N'Enable Timestamp', N'Enable Timestamp', N'Enable Timestamp'),

    (N'portalinfo', N'ordercopyoptionproduct', N'Copy order with products', N'Copy order with products', N'Copy order with products', N'Copy order with products'),
    (N'portalinfo', N'ordercopyoptiondocument', N'Copy order with documents', N'Copy order with documents', N'Copy order with documents', N'Copy order with documents'),
    (N'portalinfo', N'ordercopyoptionimage', N'Copy order with images', N'Copy order with images', N'Copy order with images', N'Copy order with images'),
    (N'portalinfo', N'ordercopyoptionequipment', N'Copy order with equipments', N'Copy order with equipments', N'Copy order with equipments', N'Copy order with equipments'),
    (N'portalinfo', N'ordercopyoptionfacilityaddress', N'Copy order with facility address', N'Copy order with facility address', N'Copy order with facility address', N'Copy order with facility address'),
    (N'portalinfo', N'ordercopyoptionchecklist', N'Copy order with checklist', N'Copy order with checklist', N'Copy order with checklist', N'Copy order with checklist'),
    (N'portalinfo', N'ordercopyoptionsetcost', N'Set cost to 0', N'Set cost to 0', N'Set cost to 0', N'Set cost to 0'),
    (N'portalinfo', N'ordercopyfixedpriceline', N'Copy fixed price lines only', N'Copy fixed price lines only', N'Copy fixed price lines only', N'Copy fixed price lines only'),

    (N'portalinfo', N'hideprojbookedlinkinexprtsrpt', N'Hide other columns in expense report', N'Hide other columns in expense report', N'Hide other columns in expense report', N'Hide other columns in expense report'),

    (N'portalinfo', N'leave_timeteller_empty_and_required_in_checklist', N'Leave timeteller empty and required', N'Leave timeteller empty and required', N'Leave timeteller empty and required', N'Leave timeteller empty and required'),
    (N'portalinfo', N'make_timeteller_customer_refnr_required_in_checklist', N'Make timeteller and customer ref.nr required', N'Make timeteller and customer ref.nr required', N'Make timeteller and customer ref.nr required', N'Make timeteller and customer ref.nr required'),
    (N'portalinfo', N'checklist_columns', N'Select checklist column', N'Select checklist column', N'Select checklist column', N'Select checklist column'),

    (N'portalinfo', N'orderdetail_panels', N'Select order page panels to show', N'Select order page panels to show', N'Select order page panels to show', N'Select order page panels to show'), -- add info icon on the Order page panels
    (N'portalinfo', N'comments', N'Comments', N'Comments', N'Comments', N'Comments');

SELECT * FROM #TempTranslations;-- Insert or update translations in the [dbo].[Translation] table using set-based operations
MERGE INTO [dbo].[Translation] AS Target
USING #TempTranslations AS Source
ON Target.[SectionKey] = Source.[SectionKey] AND Target.[Key] = Source.[Key]
WHEN MATCHED THEN
    UPDATE SET
        [No_Value] = CASE WHEN Target.[No_Value] = Source.[En_Value] THEN Source.[No_Value] ELSE Target.[No_Value] END
WHEN NOT MATCHED BY TARGET THEN
    INSERT ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
    VALUES (Source.[SectionKey], Source.[Key], Source.[En_Value], Source.[No_Value], Source.[Po_Value], Source.[Sw_Value]);

-- Drop the temporary table
DROP TABLE #TempTranslations;
