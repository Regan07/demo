
/* Web menus */
Update WebPage Set TranslationKey = 'layout.dashboard' WHERE Path = '/dashboard' AND Is_Mobile_Page = 0 AND Is_Setting_Page = 0
Update WebPage Set TranslationKey = 'layout.crm' WHERE Path = '/customers' AND Is_Mobile_Page = 0 AND Is_Setting_Page = 0
Update WebPage Set TranslationKey = 'timer.employees' WHERE Path = '/employees' AND Is_Mobile_Page = 0 AND Is_Setting_Page = 0

Update WebPage Set TranslationKey = 'facilities.address' WHERE Path = '/buildings' AND Is_Mobile_Page = 0 AND Is_Setting_Page = 0
Update WebPage Set TranslationKey = 'layout.equipments' WHERE Path = '/equipments' AND Is_Mobile_Page = 0 AND Is_Setting_Page = 0

Update WebPage Set TranslationKey = 'layout.projects' WHERE Path = '/projects' AND Is_Mobile_Page = 0 AND Is_Setting_Page = 0
Update WebPage Set TranslationKey = 'common.Offers' WHERE Path = '/offers' AND Is_Mobile_Page = 0 AND Is_Setting_Page = 0

Update WebPage Set TranslationKey = 'common.Orders' WHERE Path = '/orders' AND Is_Mobile_Page = 0 AND Is_Setting_Page = 0

Update WebPage Set TranslationKey = 'customer.invoice' WHERE Path = '/invoice' AND Is_Mobile_Page = 0 AND Is_Setting_Page = 0
Update WebPage Set TranslationKey = 'common.simplelist' WHERE Path = '/tasks' AND Is_Mobile_Page = 0 AND Is_Setting_Page = 0
Update WebPage Set TranslationKey = 'layout.products' WHERE Path = '/products' AND Is_Mobile_Page = 0 AND Is_Setting_Page = 0
Update WebPage Set TranslationKey = 'layout.hours' WHERE Path = '/timer' AND Is_Mobile_Page = 0 AND Is_Setting_Page = 0
Update WebPage Set TranslationKey = 'layout.hse' WHERE Name_EN = 'HSE' AND Is_Mobile_Page = 0 AND Is_Setting_Page = 0

Update WebPage Set TranslationKey = 'layout.evenReport' WHERE Path = '/event_report' AND Is_Mobile_Page = 0 AND Is_Setting_Page = 0
Update WebPage Set TranslationKey = 'layout.chemicalList' WHERE Path = '/chemical_list' AND Is_Mobile_Page = 0 AND Is_Setting_Page = 0
Update WebPage Set TranslationKey = 'layout.expertise' WHERE Path = '/expertise' AND Is_Mobile_Page = 0 AND Is_Setting_Page = 0
Update WebPage Set TranslationKey = 'layout.documents' WHERE Path = '/hse_documents' AND Is_Mobile_Page = 0 AND Is_Setting_Page = 0

Update WebPage Set TranslationKey = 'layout.reports' WHERE Name_EN = 'Reports' AND Is_Mobile_Page = 0 AND Is_Setting_Page = 0

Update WebPage Set TranslationKey = 'layout.hourreports' WHERE Path = '/standardreports' AND Is_Mobile_Page = 0 AND Is_Setting_Page = 0
Update WebPage Set TranslationKey = 'layout.projects' WHERE Path = '/order_reports' AND Is_Mobile_Page = 0 AND Is_Setting_Page = 0
Update WebPage Set TranslationKey = 'report.productUsage' WHERE Path = '/product_reports' AND Is_Mobile_Page = 0 AND Is_Setting_Page = 0
Update WebPage Set TranslationKey = 'equipment.reportOverview' WHERE Path = '/equipments_reports' AND Is_Mobile_Page = 0 AND Is_Setting_Page = 0
Update WebPage Set TranslationKey = 'layout.logg' WHERE Path = '/logs' AND Is_Mobile_Page = 0 AND Is_Setting_Page = 0


/*Mob menus*/
Update WebPage Set TranslationKey = 'common.Orders' WHERE Path = '/orders' AND Is_Mobile_Page = 1 AND Is_Setting_Page = 0
Update WebPage Set TranslationKey = 'order.hseDocuments' WHERE Path = '/hse_documents' AND Is_Mobile_Page = 1 AND Is_Setting_Page = 0
Update WebPage Set TranslationKey = 'order.myOrders' WHERE Path = '/orders?type=1' AND Is_Mobile_Page = 1 AND Is_Setting_Page = 0
Update WebPage Set TranslationKey = 'order.unassigned' WHERE Path = '/orders?type=2' AND Is_Mobile_Page = 1 AND Is_Setting_Page = 0

Update WebPage Set TranslationKey = 'layout.customers' WHERE Path = '/customers' AND Is_Mobile_Page = 1 AND Is_Setting_Page = 0
Update WebPage Set TranslationKey = 'layout.equipments' WHERE Path = '/equipments' AND Is_Mobile_Page = 1 AND Is_Setting_Page = 0
Update WebPage Set TranslationKey = 'equipment.buildings' WHERE Path = '/buildings' AND Is_Mobile_Page = 1 AND Is_Setting_Page = 0
Update WebPage Set TranslationKey = 'layout.chemicalList' WHERE Path = '/chemical_list' AND Is_Mobile_Page = 1 AND Is_Setting_Page = 0
Update WebPage Set TranslationKey = 'layout.expertise' WHERE Path = '/expertise' AND Is_Mobile_Page = 1 AND Is_Setting_Page = 0
Update WebPage Set TranslationKey = 'layout.timer' WHERE Path = '/timer' AND Is_Mobile_Page = 1 AND Is_Setting_Page = 0
Update WebPage Set TranslationKey = 'layout.evenReport' WHERE Path = '/event_report' AND Is_Mobile_Page = 1 AND Is_Setting_Page = 0
Update WebPage Set TranslationKey = 'common.calender' WHERE Path = '/resourcechart' AND Is_Mobile_Page = 1 AND Is_Setting_Page = 0
Update WebPage Set TranslationKey = 'layout.projects' WHERE Path = '/projects' AND Is_Mobile_Page = 1 AND Is_Setting_Page = 0

/*Settings menues */
Update WebPage Set TranslationKey = 'admin.systemConfig' WHERE Path = '/system_config' AND Is_Setting_Page = 1
Update WebPage Set TranslationKey = 'settings.generalSettings' WHERE Path = '/general_settings' AND Is_Setting_Page = 1
Update WebPage Set TranslationKey = 'layout.userRoles' WHERE Path = '/userrole' AND Is_Setting_Page = 1
Update WebPage Set TranslationKey = 'invoice.invoiceEmail' WHERE Path = '/invoice_settings' AND Is_Setting_Page = 1
Update WebPage Set TranslationKey = 'settings.notificationTemplate' WHERE Path = '/notification_template' AND Is_Setting_Page = 1
Update WebPage Set TranslationKey = 'settings.taskStatus' WHERE Path = '/task_status' AND Is_Setting_Page = 1
Update WebPage Set TranslationKey = 'layout.checklists' WHERE Name_EN = 'Checklists' AND Is_Setting_Page = 1
Update WebPage Set TranslationKey = 'layout.forms' WHERE Path = '/checklist_forms' AND Is_Setting_Page = 1
Update WebPage Set TranslationKey = 'layout.properties' WHERE Path = '/properties' AND Is_Setting_Page = 1

Update WebPage Set TranslationKey = 'layout.products' WHERE Name_EN = 'Products' AND Is_Setting_Page = 1
Update WebPage Set TranslationKey = 'products.productType' WHERE Path = '/product_type' AND Is_Setting_Page = 1
Update WebPage Set TranslationKey = 'products.productUnits' WHERE Path = '/product_units' AND Is_Setting_Page = 1
Update WebPage Set TranslationKey = 'products.productTaxes' WHERE Path = '/product_tax' AND Is_Setting_Page = 1
Update WebPage Set TranslationKey = 'layout.productGroups' WHERE Path = '/product_group' AND Is_Setting_Page = 1

Update WebPage Set TranslationKey = 'settings.equipmentType' WHERE Path = '/equipmenttypes' AND Is_Setting_Page = 1
Update WebPage Set TranslationKey = 'products.model' WHERE Path = '/equipmentmodel' AND Is_Setting_Page = 1
Update WebPage Set TranslationKey = 'equipment.fabricate' WHERE Path = '/equipmentfabricate' AND Is_Setting_Page = 1

Update WebPage Set TranslationKey = 'layout.timer' WHERE Name_EN = 'Timer' AND Is_Setting_Page = 1
Update WebPage Set TranslationKey = 'layout.worktypes' WHERE Path = '/worktypes' AND Is_Setting_Page = 1
Update WebPage Set TranslationKey = 'layout.absencetypes' WHERE Path = '/absencetypes' AND Is_Setting_Page = 1

Update WebPage Set TranslationKey = 'layout.projectType' WHERE Path = '/order-type' AND Is_Setting_Page = 1
Update WebPage Set TranslationKey = 'products.category' WHERE Path = '/order_category' AND Is_Setting_Page = 1
Update WebPage Set TranslationKey = 'layout.standard' WHERE Path = '/standard-type' AND Is_Setting_Page = 1

Update WebPage Set TranslationKey = 'layout.template' WHERE Path = '/document_templates' AND Is_Setting_Page = 1

Update WebPage Set TranslationKey = 'hse.notification' WHERE Path = '/event_notification' AND Is_Setting_Page = 1
Update WebPage Set TranslationKey = 'hse.eventCategory' WHERE Path = '/event_category' AND Is_Setting_Page = 1
Update WebPage Set TranslationKey = 'hse.eventLocation' WHERE Path = '/event_location' AND Is_Setting_Page = 1
Update WebPage Set TranslationKey = 'hse.expertiseType' WHERE Path = '/expertise_type' AND Is_Setting_Page = 1
Update WebPage Set TranslationKey = 'layout.customTiles' WHERE Path = '/custom_tiles' AND Is_Setting_Page = 1
Update WebPage Set TranslationKey = 'layout.sharePoint' WHERE Path = '/sharepoint' AND Is_Setting_Page = 1
Update WebPage Set TranslationKey = 'common.permissions' WHERE Path = '/permissions' AND Is_Setting_Page = 1

