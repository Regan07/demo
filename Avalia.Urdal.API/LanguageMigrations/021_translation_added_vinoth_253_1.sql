IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'risks')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'settings', N'risks', N'Risks', N'Risiko')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'danger')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'settings', N'danger', N'Danger', N'Farepiktogram')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'createRisk')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'settings', N'createRisk', N'Create risk', N'Create risk')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'updateRisk')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'settings', N'updateRisk', N'Update risk', N'Update risk')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'createDanger')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'settings', N'createDanger', N'Create danger', N'Create danger')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'updateDanger')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'settings', N'updateDanger', N'Update danger', N'Update danger')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'createCategory')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'settings', N'createCategory', N'Create category', N'Create category')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'updateCategory')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'settings', N'updateCategory', N'Update category', N'Update category')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'confirmRisk')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'common', N'confirmRisk', N'Do you want add new risk', N'Do you want add new risk')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'confirmDanger')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'common', N'confirmDanger', N'Do you want add new danger', N'Do you want add new danger')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'hse' AND [Key] = 'revisionFrom')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'hse', N'revisionFrom', N'Revision from', N'Revision from')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'hse' AND [Key] = 'revisionTo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'hse', N'revisionTo', N'Revision to', N'Revision to')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'whOrder' AND [Key] = 'facilityBuildingAddress')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'whOrder', N'facilityBuildingAddress', N'Facility building address', N'Facility building address')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'whOrder' AND [Key] = 'facility')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'whOrder', N'facility', N'Facility', N'Facility')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'whOrder' AND [Key] = 'supplierPartNr')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'whOrder', N'supplierPartNr', N'Supplier partnr', N'Supplier partnr')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'whOrder' AND [Key] = 'saleOrder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'whOrder', N'saleOrder', N'Sale order', N'Sale order')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'actualEarningFromAllSupplierInvoiceAndHours')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'actualEarningFromAllSupplierInvoiceAndHours', N'Actual earning (from all sup.inv + hours)', N'Faktisk fortjeneste (Alle lev.fakt. + timer)')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'copyDocuments')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'documents', N'copyDocuments', N'Copy documents', N'Copy documents')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'sharepointSettings' AND [Key] = 'userListName')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'sharepointSettings', N'userListName', N'User list name', N'User list name')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'documentBuilder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'layout', N'documentBuilder', N'Document builder', N'Document builder')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'modules')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'documents', N'modules', N'Modules', N'Modules')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'addReport')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'documents', N'addReport', N'Add report', N'Add report')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'updateReport')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'documents', N'updateReport', N'Update report', N'Update report')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'noDocumentsAdded')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'documents', N'noDocumentsAdded', N'No documents added!', N'No documents added!')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'sharepointSettings' AND [Key] = 'enablePropertyUpdateonDocument')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'sharepointSettings', N'enablePropertyUpdateonDocument', N'Enable property update on document', N'Enable property update on document')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'firstpageContent')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'documents', N'firstpageContent', N'Firstpage content', N'Firstpage content')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'Reports')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'documents', N'Reports', N'Reports', N'Reports')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'downloadOnly')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'documents', N'downloadOnly', N'Download only', N'Download only')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'downloadAndSave')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'documents', N'downloadAndSave', N'Download & Save', N'Download & Save')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'props' AND [Key] = 'forDeviation')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'props', N'forDeviation', N'For deviation', N'For deviation')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'bulkEdit')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'documents', N'bulkEdit', N'Bulk edit', N'Bulk edit')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'packId')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'packId', N'Pack id:', N'Pack id:')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'packageInformation')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'packageInformation', N'Package Information', N'Package Information')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'id')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'id', N'Id', N'Id')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'packedBy')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'packedBy', N'Packed by', N'Packed by')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'packedOn')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'packedOn', N'Packed On', N'Packed On')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'manageWiki')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'manageWiki', N'Manage wiki', N'Manage wiki')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'viewWiki')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'viewWiki', N'View wiki', N'View wiki')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'quickReport')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'documents', N'quickReport', N'Quick report', N'Quick report')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'confirmToCopy')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'common', N'confirmToCopy', N'Confirm to copy', N'Confirm to copy')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'areYouSureToCopy')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'common', N'areYouSureToCopy', N'Are you sure you want to copy ?', N'Are you sure you want to copy ?')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integration' AND [Key] = 'loadCompanies')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'integration', N'loadCompanies', N'Load companies', N'Load companies')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integration' AND [Key] = 'selectCompany')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'integration', N'selectCompany', N'Select company', N'Select company')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'editEventPlan')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'editEventPlan', N'Edit event plan', N'Edit event plan')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'movedSuccess')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'common', N'movedSuccess', N'Moved successfully!', N'Moved successfully!')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'loadFromRoot')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'documents', N'loadFromRoot', N'Load from root', N'Load from root')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'invoiceDate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'invoice', N'invoiceDate', N'Invoice date', N'Faktura dato')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'createdInfo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'invoice', N'createdInfo', N'Created info', N'Created info')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'products' AND [Key] = 'isHour')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'products', N'isHour', N'Is hour', N'Is hour')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'onlySave')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'documents', N'onlySave', N'Only save', N'Only save')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'caseBusiness')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'settings', N'caseBusiness', N'Sak. virksomhet', N'Sak. virksomhet')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'caseBusinessDepartment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'settings', N'caseBusinessDepartment', N'Sak. virksomhet avd.', N'Sak. virksomhet avd.')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'certificationBody')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'settings', N'certificationBody', N'Sertifiseringsorgan', N'Sertifiseringsorgan')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'warehouseReports')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'layout', N'warehouseReports', N'Warehouse reports', N'Warehouse reports')
END;

-- Warehouse Report Translation copy from Noso

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'turnover')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'reports', N'turnover', N'Turnover report', N'Omsetningsrapport')
END;
        
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'runReport')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'reports', N'runReport', N'Run report', N'Kjør rapport')
END;
        
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'inventoryReport')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'reports', N'inventoryReport', N'Inventory report', N'Lagerverdirapport')
END;
        
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'totalInventoryValue')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'reports', N'totalInventoryValue', N'Total Inventory value', N'Verdi totalt')
END;
        
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'locations')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'reports', N'locations', N'Locations', N'Lokasjoner')
END;
        
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'vendor')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'reports', N'vendor', N'Vendor', N'Vendor')
END;
        
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'totalInventory')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'reports', N'totalInventory', N'Total Inventory', N'Verdi totalt')
END;
        
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'prodNo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'reports', N'prodNo', N'Prod.nr', N'Prod.nr')
END;
        
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'totalCosts')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'reports', N'totalCosts', N'Total costs', N'Sum kostnader')
END;
        
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'averageDG')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'reports', N'averageDG', N'Average DG', N'Gjennomsnitt DG')
END;
        
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'monthUsage')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'reports', N'monthUsage', N'12 months usage', N'12 months usage')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'withProductNumber')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'withProductNumber', N'With product number', N'Med produktnummer')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'syncToErp')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'invoice', N'syncToErp', N'Sync to ERP', N'Sync to ERP')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'noEquipmentFound')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'equipment', N'noEquipmentFound', N'Equipment not found', N'Equipment not found')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'task' AND [Key] = 'forOrder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'task', N'forOrder', N'Task for order', N'Task for order')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'task' AND [Key] = 'forProject')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'task', N'forProject', N'Task for project', N'Task for project')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'task' AND [Key] = 'forCustomer')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'task', N'forCustomer', N'Task for customer', N'Task for customer')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'task' AND [Key] = 'forEquipment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'task', N'forEquipment', N'Task for equipment', N'Task for equipment')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'task' AND [Key] = 'newTask')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'task', N'newTask', N'New task', N'New task')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'notifications')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'common', N'notifications', N'Notifications', N'Notifications')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'notification')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'common', N'notification', N'Notification', N'Notification')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'notification' AND [Key] = 'markAllAsRead')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'notification', N'markAllAsRead', N'Mark all as read', N'Mark all as read')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'notification' AND [Key] = 'gotoNotifications')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'notification', N'gotoNotifications', N'Go to notifications', N'Go to notifications')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'notification' AND [Key] = 'viewAll')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'notification', N'viewAll', N'View all', N'View all')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'notification' AND [Key] = 'noNewNotifications')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'notification', N'noNewNotifications', N'All read! No new notifications', N'All read! No new notifications')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'task' AND [Key] = 'tasks')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'task', N'tasks', N'Tasks', N'Tasks')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'task' AND [Key] = 'customerTasks')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'task', N'customerTasks', N'Customer tasks', N'Customer tasks')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'task' AND [Key] = 'orderTasks')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'task', N'orderTasks', N'Order tasks', N'Order tasks')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'task' AND [Key] = 'equipmentTasks')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'task', N'equipmentTasks', N'Equipment tasks', N'Equipment tasks')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'productViewType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'admin', N'productViewType', N'Product view type', N'Product view type')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'simplifiedForm')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'admin', N'simplifiedForm', N'Simplified form', N'Simplified form')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'advancedForm')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'admin', N'advancedForm', N'Advanced form', N'Advanced form')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'autoAddToOrder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'product', N'autoAddToOrder', N'Auto add to order', N'Auto add to order')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'invoiceAddress')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'customer', N'invoiceAddress', N'Invoice address', N'Invoice address')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'warehouse' AND [Key] = 'locationGroups')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'warehouse', N'locationGroups', N'Location groups', N'Location groups')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'warehouse' AND [Key] = 'addLocationGroup')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'warehouse', N'addLocationGroup', N'Add location group', N'Add location group')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'warehouse' AND [Key] = 'updateLocationGroup')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'warehouse', N'updateLocationGroup', N'Update location group', N'Update location group')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ccsheet' AND [Key] = 'showLocationGroups')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'ccsheet', N'showLocationGroups', N'Show location groups', N'Show location groups')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'warehouse' AND [Key] = 'manageWarehouse')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'warehouse', N'manageWarehouse', N'Manage warehouse', N'Manage warehouse')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'invoiceOptions')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'admin', N'invoiceOptions', N'Invoice options', N'Invoice options')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'swift')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'settings', N'swift', N'SWIFT', N'SWIFT')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'withDiscount')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'withDiscount', N'With discount', N'With discount')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'equipmentListNumber')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'equipment', N'equipmentListNumber', N'Equipment number', N'Equipment number')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'groupNumberExists')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'product', N'groupNumberExists', N'Group with same number exists already!', N'Group with same number exists already!')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'internalComments')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'internalComments', N'Internal comments', N'Internal comments')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'invoiceComments')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'invoiceComments', N'Invoice comments', N'Invoice comments')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'orderTypes')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'orderTypes', N'Order types', N'Order types')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'defaultPaymentTerm')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'invoice', N'defaultPaymentTerm', N'Default payment term', N'Default payment term')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'updatedOn')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'common', N'updatedOn', N'Updated on', N'Updated on')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'products' AND [Key] = 'addProductEarningGroup')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'products', N'addProductEarningGroup', N'Add product earning group', N'Updated on')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'products' AND [Key] = 'updateProductEarningGroup')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'products', N'updateProductEarningGroup', N'Update product earning group', N'Update product earning group')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'products' AND [Key] = 'earningGroups')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'products', N'earningGroups', N'Earning groups', N'Earning groups')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'canReopenOrder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'canReopenOrder', N'Can reopen order', N'Can reopen order')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'confirmToAddSupplierToProduct')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'confirmToAddSupplierToProduct', N'Are you sure you want to add "{suppliername}" as supplier to this product ?', N'Are you sure you want to add "{suppliername}" as supplier to this product ?')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'priceRequestSent')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'priceRequestSent', N'Price request sent', N'Price request sent')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'warehouse' AND [Key] = 'moveProduct')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'warehouse', N'moveProduct', N'Move product', N'Move product')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'warehouse' AND [Key] = 'changeDefaultLoc')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'warehouse', N'changeDefaultLoc', N'Change default location', N'Change default location')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'products' AND [Key] = 'earning')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'products', N'earning', N'Earning', N'Earning')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'createDeviation')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'createDeviation', N'Create deviation', N'Create deviation')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'deviation')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'deviation', N'Deviation', N'Deviation')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'deviations')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'deviations', N'Deviations', N'Deviations')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'offerWasCreatedFromDeviation')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'offerWasCreatedFromDeviation', N'This offer was created from deviation', N'This offer was created from deviation')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'setCostpriceFromSaleprice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'customer', N'setCostpriceFromSaleprice', N'Set cost price from sale price', N'Set cost price from sale price')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'isDefaultForApprovedHours')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'settings', N'isDefaultForApprovedHours', N'Is default for approved hours', N'Is default for approved hours')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'isDefaultForSupplierInvoice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'settings', N'isDefaultForSupplierInvoice', N'Is default for supplier invoice', N'Is default for supplier invoice')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'hideProductNumberInInvoicePdfAndEhf')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'admin', N'hideProductNumberInInvoicePdfAndEhf', N'Hide product number in invoice pdf & EHF', N'Hide product number in invoice pdf & EHF')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'machineName')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'reports', N'machineName', N'Maskinnavn', N'Maskinnavn')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'machineNumber')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'reports', N'machineNumber', N'Maskinnr', N'Maskinnr')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'invoiceInformation')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'reports', N'invoiceInformation', N'Fakturainformasjon', N'Fakturainformasjon')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'kid')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'reports', N'kid', N'KID', N'KID')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'bankAccount')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'reports', N'bankAccount', N'Bankkonto', N'Bankkonto')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'dueDate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'reports', N'dueDate', N'Forfallsdato', N'Forfallsdato')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'amount')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'reports', N'amount', N'Beløp', N'Beløp')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'billingInformation')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'reports', N'billingInformation', N'Betalingsinformasjon', N'Betalingsinformasjon')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'vatRate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'reports', N'vatRate', N'Mva-sats', N'Mva-sats')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'basis')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'reports', N'basis', N'Grunnlag', N'Grunnlag')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'mva')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'reports', N'mva', N'Mva', N'Mva')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'sumExclMva')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'reports', N'sumExclMva', N'Sum eksl. mva', N'Sum eksl. mva')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'sumMva')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'reports', N'sumMva', N'Sum mva', N'Sum mva')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'rounding')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'reports', N'rounding', N'Avrunding', N'Avrunding')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'totalPay')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'reports', N'totalPay', N'Totalt å betale', N'Totalt å betale')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'hideComments')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'common', N'hideComments', N'Hide comments', N'Hide comments')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'showComments')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'common', N'showComments', N'Show comments', N'Show comments')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'clicksendConfiguration')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'layout', N'clicksendConfiguration', N'Clicksend configuration', N'Clicksend configuration')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orderReport' AND [Key] = 'product')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'orderReport', N'product', N'Produkt', N'Produkt')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orderReport' AND [Key] = 'description')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'orderReport', N'description', N'Beskrivelse', N'Beskrivelse')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orderReport' AND [Key] = 'qty')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'orderReport', N'qty', N'Antall', N'Antall')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orderReport' AND [Key] = 'salePrice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'orderReport', N'salePrice', N'Salgspris', N'Salgspris')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orderReport' AND [Key] = 'discount')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'orderReport', N'discount', N'Rabatt', N'Rabatt')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orderReport' AND [Key] = 'priceExVat')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'orderReport', N'priceExVat', N'Eks MVA', N'Eks MVA')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orderReport' AND [Key] = 'sum')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'orderReport', N'sum', N'Sum', N'Sum')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orderReport' AND [Key] = 'vat')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'orderReport', N'vat', N'MVA', N'MVA')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orderReport' AND [Key] = 'rounding')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'orderReport', N'rounding', N'Avrund', N'Avrund')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orderReport' AND [Key] = 'totalSum')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'orderReport', N'totalSum', N'Total sum', N'Total sum')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'updateHeaderFooter')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'documents', N'updateHeaderFooter', N'Update Header & Footer', N'Update Header & Footer')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'documentsBulkActionStarted')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'documents', N'documentsBulkActionStarted', N'Documents bulk action started successfully!', N'Documents bulk action started successfully!')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'backgroundJobStatus' AND [Key] = 'new')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'backgroundJobStatus', N'new', N'New', N'New')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'backgroundJobStatus' AND [Key] = 'inprogress')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'backgroundJobStatus', N'inprogress', N'In progress', N'In progress')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'backgroundJobStatus' AND [Key] = 'completed')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'backgroundJobStatus', N'completed', N'Completed', N'Completed')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'backgroundJobStatus' AND [Key] = 'failed')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'backgroundJobStatus', N'failed', N'Failed', N'Failed')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'viewAllActions')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'documents', N'viewAllActions', N'View all actions', N'View all actions')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'headerFooterUpdate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'documents', N'headerFooterUpdate', N'Header & Footer Update', N'Header & Footer Update')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'percentageWillbeAppliedOnAllProducts')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'percentageWillbeAppliedOnAllProducts', N'This will be applied on all products', N'This will be applied on all products')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'percentageWillbeAppliedOnAllHours')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'percentageWillbeAppliedOnAllHours', N'This will be applied on all hours', N'This will be applied on all hours')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'productEarnings')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'productEarnings', N'Product Earnings', N'Product Earnings')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'productDiscounts')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'productDiscounts', N'Product Discounts', N'Product Discounts')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'hourEarnings')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'hourEarnings', N'Hour Earnings', N'Hour Earnings')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'hourDiscounts')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'hourDiscounts', N'Hour Discounts', N'Hour Discounts')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'calendar' AND [Key] = 'employeeFilter')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'calendar', N'employeeFilter', N'Employee filter', N'Employee filter')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'expenses')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'layout', N'expenses', N'Expenses', N'Expenses')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'form' AND [Key] = 'notificationOfAdditionalWork')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'form', N'notificationOfAdditionalWork', N'Varsling om tilleggsarbeider', N'Varsling om tilleggsarbeider')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integration' AND [Key] = 'alreadyLoggedIn')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'integration', N'alreadyLoggedIn', N'Already logged in', N'Already logged in')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integration' AND [Key] = 'loginNotCompleted')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'integration', N'loginNotCompleted', N'Login not completed', N'Login not completed')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'projectNumber')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'reports', N'projectNumber', N'Project number', N'Project number')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'proformaInvoice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'proformaInvoice', N'Proforma faktura', N'Proforma faktura')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'supplierPartNr')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'supplierPartNr', N'Supplier partnr', N'Supplier partnr')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'noDiscount')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'product', N'noDiscount', N'No discount', N'Ikke rabatt')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'noDiscountAndEarning')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'product', N'noDiscountAndEarning', N'No discount and earning', N'No discount and earning')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'withEquipments')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'withEquipments', N'With equipments', N'With equipments')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'withFacilityAddress')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'withFacilityAddress', N'With facility address', N'With facility address')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offer' AND [Key] = 'descriptionForPDF')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'offer', N'descriptionForPDF', N'Description (PDF)', N'Beskrivelse (PDF)')
END;

-- Offer Report -- 
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offerReport' AND [Key] = 'organizationNumber')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'offerReport', N'organizationNumber', N'Foretaksregisteret', N'Foretaksregisteret')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offerReport' AND [Key] = 'phone')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'offerReport', N'phone', N'Telefon', N'Telefon')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offerReport' AND [Key] = 'email')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'offerReport', N'email', N'E-post', N'E-post')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offerReport' AND [Key] = 'offer')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'offerReport', N'offer', N'Tilbud', N'Tilbud')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offerReport' AND [Key] = 'offerNumber')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'offerReport', N'offerNumber', N'Tilbudsnummer', N'Tilbudsnummer')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offerReport' AND [Key] = 'customerNumber')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'offerReport', N'customerNumber', N'Kundenr.', N'Kundenr.')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offerReport' AND [Key] = 'product')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'offerReport', N'product', N'Produkt', N'Produkt')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offerReport' AND [Key] = 'description')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'offerReport', N'description', N'Beskrivelse', N'Beskrivelse')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offerReport' AND [Key] = 'qty')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'offerReport', N'qty', N'Antall', N'Antall')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offerReport' AND [Key] = 'price')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'offerReport', N'price', N'Pris', N'Pris')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offerReport' AND [Key] = 'discount')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'offerReport', N'discount', N'Rabatt', N'Rabatt')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offerReport' AND [Key] = 'sum')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'offerReport', N'sum', N'Sum', N'Sum')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offerReport' AND [Key] = 'vat')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'offerReport', N'vat', N'Mva', N'Mva')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offerReport' AND [Key] = 'sumNok')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'offerReport', N'sumNok', N'Sum (NOK)', N'Sum (NOK)')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offerReport' AND [Key] = 'sumExVat')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'offerReport', N'sumExVat', N'Sum eksl. mva', N'Sum eksl. mva')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offerReport' AND [Key] = 'totalVat')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'offerReport', N'totalVat', N'Sum mva', N'Sum mva')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offerReport' AND [Key] = 'sumInclVat')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'offerReport', N'sumInclVat', N'Sum ink. mva', N'Sum ink. mva')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offerReport' AND [Key] = 'project')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'offerReport', N'project', N'Prosjekt', N'Prosjekt')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offerReport' AND [Key] = 'ourContact')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'offerReport', N'ourContact', N'Vår kontakt.', N'Vår kontakt.')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offerReport' AND [Key] = 'yourContact')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'offerReport', N'yourContact', N'Deres kontakt', N'Deres kontakt')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offerReport' AND [Key] = 'reference')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'offerReport', N'reference', N'Referanse', N'Referanse')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offerReport' AND [Key] = 'paymentTerm')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'offerReport', N'paymentTerm', N'Betalingsbetingelser', N'Betalingsbetingelser')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'project')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'common', N'project', N'Project', N'Prosjekt')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'report' AND [Key] = 'orderNumber')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'report', N'orderNumber', N'Order number', N'Order number')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'report' AND [Key] = 'orderDate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'report', N'orderDate', N'Order date', N'Order date')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'sentBy')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'sentBy', N'Sent by', N'Sent by')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'dateSent')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'dateSent', N'Date sent', N'Date sent')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'priceRequestHistory')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'priceRequestHistory', N'Price request history', N'Price request history')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'productSettings')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'product', N'productSettings', N'Product settings', N'Product settings')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'numberPrefix')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'product', N'numberPrefix', N'Prefix', N'Prefix')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'generateNewNumber')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'product', N'generateNewNumber', N'Generate new number', N'Generate new number')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'budget' AND [Key] = 'budgetType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'budget', N'budgetType', N'Budget type', N'Budget type')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'budget' AND [Key] = 'simple')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'budget', N'simple', N'Simple', N'Enkel')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'budget' AND [Key] = 'quarterly')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'budget', N'quarterly', N'Quarterly', N'Quarterly')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'budget' AND [Key] = 'newSales')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'budget', N'newSales', N'New sales', N'Ordreinngang')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'budget' AND [Key] = 'restFrom')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'budget', N'restFrom', N'Rest from', N'Overført fra')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'budget' AND [Key] = 'expectedCoverage')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'budget', N'expectedCoverage', N'Forventet dekning', N'Forventet dekning')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'budget' AND [Key] = 'turnoverPerQuarter')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'budget', N'turnoverPerQuarter', N'Turnover per quarter', N'Omsetning per kvartall')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'budget' AND [Key] = 'turnOver')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'budget', N'turnOver', N'Turnover', N'Omsetning')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'budget' AND [Key] = 'coverage')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'budget', N'coverage', N'Coverage', N'Sum dekning')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'budget' AND [Key] = 'restSales')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'budget', N'restSales', N'Rest sales', N'Rest.omsetning')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'budget' AND [Key] = 'budget')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'budget', N'budget', N'Budjet', N'Budsjett')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'budget' AND [Key] = 'result')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'budget', N'result', N'Result', N'Resultat')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'budget' AND [Key] = 'difference')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'budget', N'difference', N'Difference', N'Differanse')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'budget' AND [Key] = 'lastUpdatedBy')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'budget', N'lastUpdatedBy', N'Last updated by', N'Sist oppdatert av')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'budget' AND [Key] = 'on')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'budget', N'on', N'on', N'den')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integration' AND [Key] = 'integrationKey')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'integration', N'integrationKey', N'Integration key', N'Integration key')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integration' AND [Key] = 'clientKey')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'integration', N'clientKey', N'Client key', N'Client key')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integration' AND [Key] = 'invoicevouchertype')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'integration', N'invoicevouchertype', N'Invoice voucher type', N'Invoice voucher type')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integration' AND [Key] = 'creditnotevouchertype')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'integration', N'creditnotevouchertype', N'Credit note voucher type', N'Credit note voucher type')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integration' AND [Key] = 'salesaccountcode')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'integration', N'salesaccountcode', N'Sales account code', N'Sales account code')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integration' AND [Key] = 'salesaccountvouchertype')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'integration', N'salesaccountvouchertype', N'Sales account voucher type', N'Sales account voucher type')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integration' AND [Key] = 'toSeeVoucherTypes')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'integration', N'toSeeVoucherTypes', N'To see voucher types:', N'To see voucher types:')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'bulkUpdate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'bulkUpdate', N'Bulk update', N'Bulk update')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'setCostPriceToSalePrice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'setCostPriceToSalePrice', N'Set cost price to sale price', N'Set cost price to sale price')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'recalculateDiscountAndEarning')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'recalculateDiscountAndEarning', N'Recalculate discount and earning', N'Recalculate discount and earning')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'for')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'common', N'for', N'for', N'for')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'areYouSureYouWantToSetCostpriceToSaleprice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'areYouSureYouWantToSetCostpriceToSaleprice', N'Are you sure you want to set costprice to saleprice', N'Are you sure you want to set costprice to saleprice')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'areYouSureYouWantToRecalculateDiscountAndEarning')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'areYouSureYouWantToRecalculateDiscountAndEarning', N'Are you sure you want to re-calculate discount and earning', N'Are you sure you want to re-calculate discount and earning')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'selectedOrderlines')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'selectedOrderlines', N'selected orderlines', N'selected orderlines')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'allOrderlines')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'allOrderlines', N'all orderlines', N'all orderlines')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'user' AND [Key] = 'isExternalEmployee')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'user', N'isExternalEmployee', N'Is external employee', N'Is external employee')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'gasType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'product', N'gasType', N'Gas type', N'Gas type')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'normalHoursReport')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'reports', N'normalHoursReport', N'Normal hours report', N'Normal hours report')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'absenceHoursReport')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'reports', N'absenceHoursReport', N'Absence hours report', N'Absence hours report')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'employeeStatusReport')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'reports', N'employeeStatusReport', N'Employee status', N'Employee status')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'unimicroReport')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'reports', N'unimicroReport', N'Unimicro report', N'Unimicro report')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'user' AND [Key] = 'hrResponsible')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'user', N'hrResponsible', N'HR responsible', N'HR ansvarlig')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'user' AND [Key] = 'lastLoggedInAt')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'user', N'lastLoggedInAt', N'Last logged in at', N'Last logged in at')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'measure')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'layout', N'measure', N'Measures', N'Measures')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'products' AND [Key] = 'defaultVat')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'products', N'defaultVat', N'Default VAT', N'Standard MVA')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'products' AND [Key] = 'keywords')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'products', N'keywords', N'Keywords', N'Keywords')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'uninvoicedHours')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'uninvoicedHours', N'Uninvoiced hours', N'Uninvoiced hours')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'uninvoicedProducts')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'uninvoicedProducts', N'Uninvoiced products', N'Uninvoiced products')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'addExpensePaymentType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'settings', N'addExpensePaymentType', N'Add expense payment type', N'Add expense payment type')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'updateExpensePaymentType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'settings', N'updateExpensePaymentType', N'Update expense payment type', N'Update expense payment type')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'expensePaymentType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'settings', N'expensePaymentType', N'Expense payment type', N'Expense payment type')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'polish')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'common', N'polish', N'Polish', N'Polish')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'appMenu' AND [Key] = 'poName')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'appMenu', N'poName', N'Po Name', N'Po Name')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'mustCompleteToCloseOrderAndEnterHours')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'settings', N'mustCompleteToCloseOrderAndEnterHours', N'Must complete to close order & enter hours', N'Must complete to close order & enter hours', N'Must complete to close order & enter hours')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'thereAreIncompleteChecklistsCompleteThemToAddEdithours')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'order', N'thereAreIncompleteChecklistsCompleteThemToAddEdithours', N'Disabled hour add edit actions due to Incomplete checklists!', N'Disabled hour add edit actions due to Incomplete checklists!', N'Disabled hour add edit actions due to Incomplete checklists!')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'organizationNumberPostFix')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'settings', N'organizationNumberPostFix', N'Organization number postfix term', N'Organization number postfix term', N'Organization number postfix term')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'selectProject')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'common', N'selectProject', N'Select project', N'Select project', N'Select project')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'noOrderFound')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'order', N'noOrderFound', N'No order found!', N'No order found!', N'No order found!')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'newproject')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'customer', N'newproject', N'New project', N'New project', N'New project')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integration' AND [Key] = 'taxLineVoucherType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'integration', N'taxLineVoucherType', N'Taxline voucher type', N'Taxline voucher type', N'Taxline voucher type')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integration' AND [Key] = 'taxLineVatCode')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'integration', N'taxLineVatCode', N'Taxline vat code', N'Taxline vat code', N'Taxline vat code')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integration' AND [Key] = 'taxtLineAccountCode')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'integration', N'taxtLineAccountCode', N'Taxline account code', N'Taxline account code', N'Taxline account code')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'sendInvoiceReminder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'invoice', N'sendInvoiceReminder', N'Send invoice reminder', N'Send invoice reminder', N'Send invoice reminder')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'warehouseOrder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'layout', N'warehouseOrder', N'Warehouse order', N'Warehouse order', N'Warehouse order')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'standardFooter')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'settings', N'standardFooter', N'Standard footer', N'Standard footer', N'Standard footer')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'defaultMailContents')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'layout', N'defaultMailContents', N'Default mail contents', N'Default mail contents', N'Default mail contents')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'whOrder' AND [Key] = 'common')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'whOrder', N'common', N'Common', N'Common', N'Common')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'downloadAsPdf')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'common', N'downloadAsPdf', N'Download as PDF', N'Download as PDF', N'Download as PDF')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'domain')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'admin', N'domain', N'Domain', N'Domain', N'Domain')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'convertToPdf')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'common', N'convertToPdf', N'Convert to PDF', N'Convert to PDF', N'Convert to PDF')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'convertSuccess')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'common', N'convertSuccess', N'Converted successfully!', N'Converted successfully!', N'Converted successfully!')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orderReport' AND [Key] = 'startDate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'orderReport', N'startDate', N'Start date', N'Start date', N'Start date')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orderReport' AND [Key] = 'startTime')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'orderReport', N'startTime', N'Start time', N'Start time', N'Start time')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'budget' AND [Key] = 'invoice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'budget', N'invoice', N'Invoice', N'Fakturert', 'Invoice')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'budget' AND [Key] = 'costs')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'budget', N'costs', N'Costs', N'Kostnader', 'Costs')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'budget' AND [Key] = 'rest')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'budget', N'rest', N'Rest', N'Rest', 'Rest')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'moveToAnotherOrder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'order', N'moveToAnotherOrder', N'Move to another order', N'Move to another order', N'Move to another order')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'copyOrMove')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'order', N'copyOrMove', N'Copy/Move', N'Copy/Move', N'Copy/Move')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'totalUninvoicedPrice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'order', N'totalUninvoicedPrice', N'Total uninvoiced price', N'Total uninvoiced price', N'Total uninvoiced price')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'appMenu' AND [Key] = 'swName')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'appMenu', N'swName', N'Sw Name', N'Sw Name', N'Sw Name')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'swedish')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'common', N'swedish', N'Swedish', N'Swedish', N'Swedish')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'dashboardWidget' AND [Key] = 'projectsBudget')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'dashboardWidget', N'projectsBudget', N'Projects Budget', N'Projects Budget', N'Projects Budget', N'Projects Budget')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'dashboardWidget' AND [Key] = 'eventReport')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'dashboardWidget', N'eventReport', N'Event Report', N'Event Report', N'Event Report', N'Event Report')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'dashboardWidget' AND [Key] = 'expiringExpertiseList')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'dashboardWidget', N'expiringExpertiseList', N'Expiring expertise list', N'Expiring expertise list', N'Expiring expertise list', N'Expiring expertise list')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'groupByProductGroup')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'reports', N'groupByProductGroup', N'Group by product group', N'Group by product group', N'Group by product group', N'Group by product group')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'restSale')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'restSale', N'Rest sale', N'Rest sale', N'Rest sale', N'Rest sale')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'withChecklists')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'withChecklists', N'With checklists', N'With checklists', N'With checklists', N'With checklists')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'systemSettings')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'layout', N'systemSettings', N'System settings', N'System innstillinger', N'System settings', N'System settings')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'crmSettings')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'layout', N'crmSettings', N'CRM Settings', N'CRM innstillinger', N'CRM Settings', N'CRM Settings')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'customerType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'layout', N'customerType', N'Customer type', N'Customer type', N'Customer type', N'Customer type')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'timerEarningAndDiscount')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'layout', N'timerEarningAndDiscount', N'Timer earning & discount', N'Timer earning & discount', N'Timer earning & discount', N'Timer earning & discount')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'addCustomerType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'settings', N'addCustomerType', N'Add customer type', N'Add customer type', N'Add customer type', N'Add customer type')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'updateCustomerType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'settings', N'updateCustomerType', N'Update customer type', N'Update customer type', N'Update customer type', N'Update customer type')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'customerType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customer', N'customerType', N'Customer type', N'Customer type', N'Customer type', N'Customer type')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'saveAndUpdateInCustomers')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'settings', N'saveAndUpdateInCustomers', N'Save & update customers', N'Save & update customers', N'Save & update customers', N'Save & update customers')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'relateFrom')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customer', N'relateFrom', N'Relate from', N'Relate from', N'Relate from', N'Relate from')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'postCode_short')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customer', N'postCode_short', N'Zip', N'Postnr', N'Zip', N'Zip')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'products' AND [Key] = 'earningGroup')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'products', N'earningGroup', N'Earning group', N'Earning group', N'Earning group', N'Earning group')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'rental')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'layout', N'rental', N'Rental', N'Rental', N'Rental', N'Rental')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'task' AND [Key] = 'forEmployee')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'task', N'forEmployee', N'Task for employee', N'Task for employee', N'Task for employee', N'Task for employee')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'task' AND [Key] = 'closed')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'task', N'closed', N'Closed', N'Closed', N'Closed', N'Closed')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'customerReferenceNr')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'customerReferenceNr', N'Customer referencenr', N'Kundens referansenr', N'Customer referencenr', N'Customer referencenr')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipmentRental' AND [Key] = 'pricePerMonth')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipmentRental', N'pricePerMonth', N'Price per month', N'Price per month', N'Price per month', N'Price per month')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'emailNotRegisterMsg')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
    VALUES
    (N'invoice', N'emailNotRegisterMsg',
    N'Email is not registered. Invoice cannot be sent. Please add email or download manually after it has been generated.',
    N'Email is not registered. Invoice cannot be sent. Please add email or download manually after it has been generated.',
    N'Email is not registered. Invoice cannot be sent. Please add email or download manually after it has been generated.',
    N'Email is not registered. Invoice cannot be sent. Please add email or download manually after it has been generated.'
    )
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'sendBy')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'sendBy', N'Send by', N'Send by', N'Send by', N'Send by')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'ehfOrEmail')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'ehfOrEmail', N'EHF / Email', N'EHF / Email', N'EHF / Email', N'EHF / Email')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'ehf')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'ehf', N'EHF', N'EHF', N'EHF', N'EHF')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'email')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'email', N'Email', N'Epost', N'Email', N'Email')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'folderPath')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'folderPath', N'Folder path', N'Folder path', N'Folder path', N'Folder path')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'appointment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'layout', N'appointment', N'Appointment', N'Appointment', N'Appointment', N'Appointment')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'getInvoiceCopy')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'getInvoiceCopy', N'Get invoice copy', N'Get invoice copy', N'Get invoice copy', N'Get invoice copy')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'checklist' AND [Key] = 'manualSave')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'checklist', N'manualSave', N'Manual save', N'Manuell lagring', N'Manual save', N'Manual save')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'props' AND [Key] = 'conditional')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'props', N'conditional', N'Conditional', N'Conditional', N'Conditional', N'Conditional')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'props' AND [Key] = 'logical')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'props', N'logical', N'Logical', N'Logical', N'Logical', N'Logical')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'props' AND [Key] = 'logical')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'props', N'logical', N'Logical', N'Logical', N'Logical', N'Logical')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'props' AND [Key] = 'showField')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'props', N'showField', N'Show field', N'Show field', N'Show field', N'Show field')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'props' AND [Key] = 'when')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'props', N'when', N'When', N'When', N'When', N'When')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'props' AND [Key] = 'hasTheValue')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'props', N'hasTheValue', N'Has the value', N'Has the value', N'Has the value', N'Has the value')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'props' AND [Key] = 'defaultValueKeyword')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'props', N'defaultValueKeyword', N'Default value by keyword', N'Default value by keyword', N'Default value by keyword', N'Default value by keyword')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'props' AND [Key] = 'event')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'props', N'event', N'Event', N'Event', N'Event', N'Event')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'props' AND [Key] = 'show')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'props', N'show', N'Show', N'Show', N'Show', N'Show')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'props' AND [Key] = 'hide')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'props', N'hide', N'Hide', N'Hide', N'Hide', N'Hide')
END;

-- Invoice PDF Translation --
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoicePdf' AND [Key] = 'sender')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoicePdf', N'sender', N'Avsender', N'Avsender', N'Avsender', N'Avsender')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoicePdf' AND [Key] = 'telePhone')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoicePdf', N'telePhone', N'Telefon', N'Telefon', N'Telefon', N'Telefon')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoicePdf' AND [Key] = 'emailLabel')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoicePdf', N'emailLabel', N'E-post', N'E-post', N'E-post', N'E-post')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoicePdf' AND [Key] = 'website')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoicePdf', N'website', N'Web', N'Web', N'Web', N'Web')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoicePdf' AND [Key] = 'orgNumber')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoicePdf', N'orgNumber', N'Orgnr', N'Orgnr', N'Orgnr', N'Orgnr')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoicePdf' AND [Key] = 'businessRegister')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoicePdf', N'businessRegister', N'Foretaksregisteret', N'Foretaksregisteret', N'Foretaksregisteret', N'Företagsregistret')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoicePdf' AND [Key] = 'accountNo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoicePdf', N'accountNo', N'Kontonr', N'Kontonr', N'Kontonr', N'Bankgiro')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoicePdf' AND [Key] = 'kid')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoicePdf', N'kid', N'KID', N'KID', N'KID', N'KID')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoicePdf' AND [Key] = 'iban')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoicePdf', N'iban', N'IBAN', N'IBAN', N'IBAN', N'IBAN')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoicePdf' AND [Key] = 'swift')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoicePdf', N'swift', N'SWIFT', N'SWIFT', N'SWIFT', N'SWIFT')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoicePdf' AND [Key] = 'Invoice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoicePdf', N'Invoice', N'Faktura : ', N'Faktura : ', N'Faktura : ', N'Faktura : ')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoicePdf' AND [Key] = 'dueDate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoicePdf', N'dueDate', N'Forfallsdato', N'Forfallsdato', N'Forfallsdato', N'Forfallsdato')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoicePdf' AND [Key] = 'visitingAddress')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoicePdf', N'visitingAddress', N'Besøksadresse:', N'Besøksadresse:', N'Besøksadresse:', N'Besøksadresse:')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoicePdf' AND [Key] = 'postalAddress')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoicePdf', N'postalAddress', N'Postadresse:', N'Postadresse:', N'Postadresse:', N'Postadresse:')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoicePdf' AND [Key] = 'telephoneNumber')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoicePdf', N'telephoneNumber', N'Telefonnummer:', N'Telefonnummer:', N'Telefonnummer:', N'Telefonnummer:')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoicePdf' AND [Key] = 'invoiceAmount')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoicePdf', N'invoiceAmount', N'Fakturabeløp:', N'Fakturabeløp:', N'Fakturabeløp:', N'Fakturabeløp:')
END;

-- ** --

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'props' AND [Key] = 'numberOfRows')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'props', N'numberOfRows', N'Number of rows', N'Number of rows', N'Number of rows', N'Number of rows')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'props' AND [Key] = 'left')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'props', N'left', N'Left', N'Left', N'Left', N'Left')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'props' AND [Key] = 'center')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'props', N'center', N'Center', N'Center', N'Center', N'Center')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'props' AND [Key] = 'right')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'props', N'right', N'Right', N'Right', N'Right', N'Right')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'props' AND [Key] = 'top')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'props', N'top', N'Top', N'Top', N'Top', N'Top')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'props' AND [Key] = 'bottom')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'props', N'bottom', N'Bottom', N'Bottom', N'Bottom', N'Bottom')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'props' AND [Key] = 'horizontalAlignment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'props', N'horizontalAlignment', N'Horizontal alignment', N'Horizontal alignment', N'Horizontal alignment', N'Horizontal alignment')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'props' AND [Key] = 'verticalAlignment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'props', N'verticalAlignment', N'Vertical alignment', N'Vertical alignment', N'Vertical alignment', N'Vertical alignment')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'props' AND [Key] = 'mappingText')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'props', N'mappingText', N'Mapping text', N'Mapping text', N'Mapping text', N'Mapping text')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'props' AND [Key] = 'productsMappingInformation')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'props', N'productsMappingInformation', N'Products mapping information', N'Products mapping information', N'Products mapping information', N'Products mapping information')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'props' AND [Key] = 'inActive')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'props', N'inActive', N'Inactive', N'Inaktiv', N'Inactive', N'Inactive')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'checklist' AND [Key] = 'checklistFormOverrideWarningMsg')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'checklist', N'checklistFormOverrideWarningMsg',
    N'This template has already been completed. Any changes done to this template will update existing checklists based on this template. To avoid issues please deactivate this template, clone the template to new one and edit it.',
    N'Denne malen er allerede aktivert. Endringene gjort her vil bli gjort i alle sjekklister som er basert på denne malen. For å unngå feil vennligst deaktiver denne malen, lag en kopi og rediger den nye kopien.',
    N'This template has already been completed. Any changes done to this template will update existing checklists based on this template. To avoid issues please deactivate this template, clone the template to new one and edit it.',
    N'This template has already been completed. Any changes done to this template will update existing checklists based on this template. To avoid issues please deactivate this template, clone the template to new one and edit it.')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'fixedPricePerGroup')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'fixedPricePerGroup', N'Fixed price per group', N'Fixed price per group', N'Fixed price per group', N'Fixed price per group')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'noOrderlinesToGroupMsg')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'noOrderlinesToGroupMsg',
    N'No orderlines found to create fixed price group.',
    N'No orderlines found to create fixed price group.',
    N'No orderlines found to create fixed price group.',
    N'No orderlines found to create fixed price group.')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'permissions' AND [Key] = 'viewOthersOrders')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'permissions', N'viewOthersOrders', N'View other''s orders', N'View other''s orders', N'View other''s orders', N'View other''s orders')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'permissions' AND [Key] = 'editOthersOrders')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'permissions', N'editOthersOrders', N'Edit other''s orders', N'Edit other''s orders', N'Edit other''s orders', N'Edit other''s orders')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'budget' AND [Key] = 'budgetReports')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'budget', N'budgetReports', N'Budget reports', N'Budget reports', N'Budget reports', N'Budget reports')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'budget' AND [Key] = 'quarter1')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'budget', N'quarter1', N'Quarter1', N'Quarter1', N'Quarter1', N'Quarter1')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'budget' AND [Key] = 'quarter2')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'budget', N'quarter2', N'Quarte2', N'Quarter2', N'Quarter2', N'Quarter2')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'budget' AND [Key] = 'quarter3')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'budget', N'quarter3', N'Quarter3', N'Quarter3', N'Quarter3', N'Quarter3')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'budget' AND [Key] = 'quarter4')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'budget', N'quarter4', N'Quarter4', N'Quarter4', N'Quarter4', N'Quarter4')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'productNotFoundCreateNew')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'productNotFoundCreateNew', N'Product not found! Add new product', N'Product not found! Add new product', N'Product not found! Add new product', N'Product not found! Add new product')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'productNotFoundCreateNew')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'productNotFoundCreateNew', N'Product not found! Add new product', N'Product not found! Add new product', N'Product not found! Add new product', N'Product not found! Add new product')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'searchForProduct')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'searchForProduct', N'Search for product', N'Search for product', N'Search for product', N'Search for product')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'productWithSameNumberExists')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'productWithSameNumberExists',
    N'A product with the same number already exists. It will be set automatically.',
    N'A product with the same number already exists. It will be set automatically.',
    N'A product with the same number already exists. It will be set automatically.',
    N'A product with the same number already exists. It will be set automatically.')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'props' AND [Key] = 'columnsLg')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'props', N'columnsLg', N'Columns lg', N'Columns lg', N'Columns lg', N'Columns lg')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'props' AND [Key] = 'columnsMd')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'props', N'columnsMd', N'Columns md', N'Columns md', N'Columns md', N'Columns md')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'props' AND [Key] = 'columnsSm')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'props', N'columnsSm', N'Columns sm', N'Columns sm', N'Columns sm', N'Columns sm')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'props' AND [Key] = 'columnsXs')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'props', N'columnsXs', N'Columns xs', N'Columns xs', N'Columns xs', N'Columns xs')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'permissions' AND [Key] = 'hseWheel')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'permissions', N'hseWheel', N'HSE Wheel', N'HSE Wheel', N'HSE Wheel', N'HSE Wheel')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'availableLabel2')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'availableLabel2', N'Available', N'Tilgjengelig', N'Available', N'Available')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'leads')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'layout', N'leads', N'Leads', N'Leads', N'Leads', N'Leads')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'leadName')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customer', N'leadName', N'Lead name', N'Lead name', N'Lead name', N'Lead name')
END;

---------------

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'inspections')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'layout', N'inspections', N'Inspections', N'Inspections', N'Inspections', N'Inspections')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'finalize')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inspection', N'finalize', N'Finalize', N'Finalize', N'Finalize', N'Finalize')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'unLock')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inspection', N'unLock', N'Unlock', N'Unlock', N'Unlock', N'Unlock')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'approve')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inspection', N'approve', N'Approve', N'Approve', N'Approve', N'Approve')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'repairAndApprove')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inspection', N'repairAndApprove', N'Repair & approve', N'Repair & approve', N'Repair & approve', N'Repair & approve')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'checkpointsHasDefectsMsg')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inspection', N'checkpointsHasDefectsMsg',
    N'There are checklist(s) with {defectsCount} defects not handled!',
    N'There are checklist(s) with {defectsCount} defects not handled!',
    N'There are checklist(s) with {defectsCount} defects not handled!',
    N'There are checklist(s) with {defectsCount} defects not handled!')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'inspectionStatus')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inspection', N'inspectionStatus', N'Inspection status', N'Inspection status', N'Inspection status', N'Inspection status')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'upcomingInspections')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inspection', N'upcomingInspections', N'Upcoming inspections', N'Upcoming inspections', N'Upcoming inspections', N'Upcoming inspections')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'checklist' AND [Key] = 'unhandledDefectsMsg')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'checklist', N'unhandledDefectsMsg',
    N'There are checkpoints with unresolved defects',
    N'There are checkpoints with unresolved defects',
    N'There are checkpoints with unresolved defects',
    N'There are checkpoints with unresolved defects')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'contact' AND [Key] = 'allowCustomerPortalAccess')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'contact', N'allowCustomerPortalAccess', N'Allow customer portal access', N'Allow customer portal access', N'Allow customer portal access', N'Allow customer portal access')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'dueOn')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'dueOn', N'Due on', N'Due on', N'Due on', N'Due on')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'thisMonth')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'thisMonth', N'This month', N'This month', N'This month', N'This month')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'nextMonth')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'nextMonth', N'Next month', N'Next month', N'Next month', N'Next month')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'next3Month')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'next3Month', N'Next 3 month', N'Next 3 month', N'Next 3 month', N'Next 3 month')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'next6Month')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'next6Month', N'Next 6 month', N'Next 6 month', N'Next 6 month', N'Next 6 month')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'dueVisit')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'dueVisit', N'Due Visit', N'Due Visit', N'Due Visit', N'Due Visit')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'dueFrom')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'dueFrom', N'Due from', N'Due from', N'Due from', N'Due from')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'dueTill')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'dueTill', N'Due to', N'Due to', N'Due to', N'Due to')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'archivingChecklistsMsg')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inspection', N'archivingChecklistsMsg',
    N'Archived checklist will updated soon',
    N'Archived checklist will updated soon',
    N'Archived checklist will updated soon',
    N'Archived checklist will updated soon')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'defectsToBeHandledMsg')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inspection', N'defectsToBeHandledMsg',
    N'There are defects in the inspection that require your attention. Please unlock the checklist(s) to handle.',
    N'There are defects in the inspection that require your attention. Please unlock the checklist(s) to handle.',
    N'There are defects in the inspection that require your attention. Please unlock the checklist(s) to handle.',
    N'There are defects in the inspection that require your attention. Please unlock the checklist(s) to handle.')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'noChecklistFoundForInspection')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inspection', N'noChecklistFoundForInspection',
    N'Checklist is not found for the inspection. Please add checklist!',
    N'Checklist is not found for the inspection. Please add checklist!',
    N'Checklist is not found for the inspection. Please add checklist!',
    N'Checklist is not found for the inspection. Please add checklist!')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'checklistStatus' AND [Key] = 'completed')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'checklistStatus', N'completed', N'Completed', N'Completed', N'Completed', N'Completed')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'checklistStatus' AND [Key] = 'not_completed')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'checklistStatus', N'not_completed', N'Not completed', N'Not completed', N'Not completed', N'Not completed')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'checklistsNotCompleted')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inspection', N'checklistsNotCompleted',
    N'There is/are checklist(s) not completed. Please complete and proceed.',
    N'There is/are checklist(s) not completed. Please complete and proceed.',
    N'There is/are checklist(s) not completed. Please complete and proceed.',
    N'There is/are checklist(s) not completed. Please complete and proceed.')
END;

---------------

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ccsheet' AND [Key] = 'includeReservedProducts')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ccsheet', N'includeReservedProducts',
    N'Include reserved products (from orders)',
    N'Include reserved products (from orders)',
    N'Include reserved products (from orders)',
    N'Include reserved products (from orders)')
END;



IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'permissions' AND [Key] = 'viewMyOwn')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'permissions', N'viewMyOwn', N'View my own', N'View my own', N'View my own', N'View my own')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'permissions' AND [Key] = 'manageMyOwn')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'permissions', N'manageMyOwn', N'Manage my own', N'Manage my own', N'Manage my own', N'Manage my own')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'permissions' AND [Key] = 'viewOthers2')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'permissions', N'viewOthers2', N'View others', N'View others', N'View others', N'View others')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'permissions' AND [Key] = 'manageOthers')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'permissions', N'manageOthers', N'Manage others', N'Manage others', N'Manage others', N'Manage others')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'azureStorageConfigurationIsMissing')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES
    (N'common', N'azureStorageConfigurationIsMissing',
    N'Azure storage configuration is missing!',
    N'Azure storage configuration is missing!',
    N'Azure storage configuration is missing!',
    N'Azure storage configuration is missing!')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'notSet')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'notSet', N'Not set', N'Not set', N'Not set', N'Not set')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'checklist' AND [Key] = 'BrukAnbefalt')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'checklist', N'BrukAnbefalt', N'Bruk anbefalt', N'Bruk anbefalt', N'Bruk anbefalt', N'Bruk anbefalt')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'checklist' AND [Key] = 'enableCustomizedChecklistDownloadName')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'checklist', N'enableCustomizedChecklistDownloadName',
    N'Enable customized checklist download name',
    N'Enable customized checklist download name',
    N'Enable customized checklist download name',
    N'Enable customized checklist download name')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'checklist' AND [Key] = 'customizedChecklistDownloadName')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'checklist', N'customizedChecklistDownloadName',
    N'Customized checklist download name',
    N'Customized checklist download name',
    N'Customized checklist download name',
    N'Customized checklist download name')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'checklist' AND [Key] = 'checklistPlaceholders')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'checklist', N'checklistPlaceholders',
    N'Checklist placeholders:',
    N'Checklist placeholders:',
    N'Checklist placeholders:',
    N'Checklist placeholders:')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'checklistsEmail')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'checklistsEmail',
    N'Checklists email',
    N'Checklists email',
    N'Checklists email',
    N'Checklists email')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'warehouse' AND [Key] = 'ccsheetWarehouseExists')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'warehouse', N'ccsheetWarehouseExists',
    N'CCSheet for warehouse already exists!',
    N'CCSheet for warehouse already exists!',
    N'CCSheet for warehouse already exists!',
    N'CCSheet for warehouse already exists!')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'customerCreated')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customer', N'customerCreated',
    N'Customer created',
    N'Customer created',
    N'Customer created',
    N'Customer created')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'customerUpdated')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customer', N'customerUpdated',
    N'Customer updated',
    N'Customer updated',
    N'Customer updated',
    N'Customer updated')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ccsheet' AND [Key] = 'fullCount')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ccsheet', N'fullCount',
    N'Full count',
    N'Full telling',
    N'Full telling',
    N'Full telling')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ccsheet' AND [Key] = 'quickCount')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ccsheet', N'quickCount',
    N'Quick count',
    N'Enkeltvare',
    N'Enkeltvare',
    N'Enkeltvare')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ccsheet' AND [Key] = 'locationCount')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ccsheet', N'locationCount',
    N'Location count',
    N'Per lokasjon',
    N'Per lokasjon',
    N'Per lokasjon')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ccsheet' AND [Key] = 'productGroup')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ccsheet', N'productGroup',
    N'Product group',
    N'Per produktgruppe',
    N'Per produktgruppe',
    N'Per produktgruppe')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'invalidDataFound')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'invalidDataFound',
    N'Invalid data found!',
    N'Invalid data found!',
    N'Invalid data found!',
    N'Invalid data found!')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'appointment' AND [Key] = 'description')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'appointment', N'description', N'Description', N'Beskrivelse', N'Beskrivelse', N'Beskrivelse')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'sendSmsToMainContact')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'lead', N'sendSmsToMainContact', N'Send SMS to main contact', N'Send SMS to main contact', N'Send SMS to main contact', N'Send SMS to main contact')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'sendMailToMainContact')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'lead', N'sendMailToMainContact', N'Send email to main contact', N'Send email to main contact', N'Send email to main contact', N'Send email to main contact')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'sms' AND [Key] = 'phoneNumbers')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'sms', N'phoneNumbers', N'Phone numbers', N'Phone numbers', N'Phone numbers', N'Phone numbers')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'emailSent')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'emailSent', N'Email sent', N'Email sent', N'Email sent', N'Email sent')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'lastNoteAddedAt')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'lead', N'lastNoteAddedAt', N'Last note added at', N'Last note added at', N'Last note added at', N'Last note added at')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'emailSentFromDigitoolToCustomer')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'lead', N'emailSentFromDigitoolToCustomer',
    N'Any Email sent to customer',
    N'Any Email sent to customer',
    N'Any Email sent to customer',
    N'Any Email sent to customer'
)
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'orderLineCreatedDate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'orderLineCreatedDate',
    N'Orderline created date',
    N'Orderline created date',
    N'Orderline created date',
    N'Orderline created date'
)
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'leadNote')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'lead', N'leadNote',
    N'Lead note',
    N'Lead note',
    N'Lead note',
    N'Lead note'
)
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'leadStatus')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'lead', N'leadStatus',
    N'Lead status',
    N'Lead status',
    N'Lead status',
    N'Lead status'
)
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'primaryResponsible')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'primaryResponsible',
    N'Primary responsible',
    N'Primary responsible',
    N'Primary responsible',
    N'Primary responsible'
)
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'secondaryResponsible')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'secondaryResponsible',
    N'Secondary responsible',
    N'Secondary responsible',
    N'Secondary responsible',
    N'Secondary responsible'
)
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'primaryResponsibleUpdateRestrictedMsg')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'lead', N'primaryResponsibleUpdateRestrictedMsg',
    N'You can update the primary responsible for {updateCount} out of {totalSelection} records. Would you like to proceed?',
    N'You can update the primary responsible for {updateCount} out of {totalSelection} records. Would you like to proceed?',
    N'You can update the primary responsible for {updateCount} out of {totalSelection} records. Would you like to proceed?',
    N'You can update the primary responsible for {updateCount} out of {totalSelection} records. Would you like to proceed?'
)
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'youCannotUpdatePrimaryResponsible')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'lead', N'youCannotUpdatePrimaryResponsible',
    N'You are secondary responsible for the selected leads. you do not have the permissions to update the primary responsible',
    N'You are secondary responsible for the selected leads. you do not have the permissions to update the primary responsible',
    N'You are secondary responsible for the selected leads. you do not have the permissions to update the primary responsible',
    N'You are secondary responsible for the selected leads. you do not have the permissions to update the primary responsible'
)
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'originalInvoiceDate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'originalInvoiceDate',
    N'Original invoice date',
    N'Opprinnelig fakturadato',
    N'Opprinnelig fakturadato',
    N'Opprinnelig fakturadato'
)
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'originalInvoiceDueDate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'originalInvoiceDueDate',
    N'Original invoice duedate',
    N'Opprinnelig forfallsdato',
    N'Opprinnelig forfallsdato',
    N'Opprinnelig forfallsdato'
)
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'reminderInvoiceTitle')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'reminderInvoiceTitle',
    N'Betalingspåminnelse',
    N'Betalingspåminnelse',
    N'Betalingspåminnelse',
    N'Betalingspåminnelse'
)
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'reminderDueDate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'reminderDueDate',
    N'Reminder due date',
    N'Påminnelse forfallsdato',
    N'Påminnelse forfallsdato',
    N'Påminnelse forfallsdato'
)
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'senderName')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'senderName',
    N'Sender name',
    N'Sender name',
    N'Sender name',
    N'Sender name'
)
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'mainStatus')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'lead', N'mainStatus', N'Main status', N'Main status', N'Main status', N'Main status')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'secondaryStatus')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'lead', N'secondaryStatus', N'Secondary status', N'Secondary status', N'Secondary status', N'Secondary status')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'leadMainStatus')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'lead', N'leadMainStatus',
    N'Lead main status',
    N'Lead main status',
    N'Lead main status',
    N'Lead main status'
)
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'leadSecondaryStatus')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'lead', N'leadSecondaryStatus',
    N'Lead secondary status',
    N'Lead secondary status',
    N'Lead secondary status',
    N'Lead secondary status'
)
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'showLeadsWhereIAmResponsibleFor')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'lead', N'showLeadsWhereIAmResponsibleFor',
    N'Show leads where I am responsible for',
    N'Show leads where I am responsible for',
    N'Show leads where I am responsible for',
    N'Show leads where I am responsible for'
)
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'showCustomersWhereIAmResponsibleFor')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'lead', N'showCustomersWhereIAmResponsibleFor',
    N'Show customers where I am responsible for',
    N'Show customers where I am responsible for',
    N'Show customers where I am responsible for',
    N'Show customers where I am responsible for'
)
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'primary')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'lead', N'primary',
    N'Primary',
    N'Primary',
    N'Primary',
    N'Primary'
)
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'secondary')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'lead', N'secondary',
    N'Secondary',
    N'Secondary',
    N'Secondary',
    N'Secondary'
)
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'primaryOrSecondary')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'lead', N'primaryOrSecondary',
    N'Primary or secondary',
    N'Primary or secondary',
    N'Primary or secondary',
    N'Primary or secondary'
)
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'showAvailable')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'lead', N'showAvailable',
    N'Show available',
    N'Vis TILGJENGELIG',
    N'Vis TILGJENGELIG',
    N'Vis TILGJENGELIG'
)
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'showOnlyAvailable')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'lead', N'showOnlyAvailable',
    N'Show only available',
    N'Show only available',
    N'Show only available',
    N'Show only available'
)
END; -- Vis kun tilgjengelig


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'dashboard' AND [Key] = 'leadChartByStatus')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'dashboard', N'leadChartByStatus',
    N'Lead chart by status',
    N'Lead chart by status',
    N'Lead chart by status',
    N'Lead chart by status'
)
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'dashboard' AND [Key] = 'leadSellerChart')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'dashboard', N'leadSellerChart',
    N'Lead chart',
    N'Lead chart',
    N'Lead chart',
    N'Lead chart'
)
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'dashboard' AND [Key] = 'leadsCountByUserAndStatus')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'dashboard', N'leadsCountByUserAndStatus',
    N'Leads count by user and status',
    N'Leads count by user and status',
    N'Leads count by user and status',
    N'Leads count by user and status'
)
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'dashboard' AND [Key] = 'numberOfLeadsInEachStatus')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'dashboard', N'numberOfLeadsInEachStatus',
    N'Number of leads in each status',
    N'Number of leads in each status',
    N'Number of leads in each status',
    N'Number of leads in each status'
)
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'numberOfEmployees')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'lead', N'numberOfEmployees',
    N'Number of employees',
    N'Number of employees',
    N'Number of employees',
    N'Number of employees'
)
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'appointmentFrom')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'lead', N'appointmentFrom',
    N'From',
    N'Fra',
    N'From',
    N'From'
)
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'appointmentTill')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'lead', N'appointmentTill',
    N'To',
    N'Til',
    N'To',
    N'To'
)
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'from')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'lead', N'from',
    N'From',
    N'Fra',
    N'From',
    N'From'
)
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'to')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'lead', N'to',
    N'To',
    N'Til',
    N'To',
    N'To'
)
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'oldMainStatus')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'lead', N'oldMainStatus',
    N'Old main status',
    N'Old main status',
    N'Old main status',
    N'Old main status'
)
END;



IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'permissions' AND [Key] = 'showManageColumns')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'permissions', N'showManageColumns',
    N'Show manage columns',
    N'Show manage columns',
    N'Show manage columns',
    N'Show manage columns'
)
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'permissions' AND [Key] = 'showExportAction')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'permissions', N'showExportAction',
    N'Show export action',
    N'Show export action',
    N'Show export action',
    N'Show export action'
)
END;



IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'permissions' AND [Key] = 'showImportAction')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'permissions', N'showImportAction',
    N'Show import action',
    N'Show import action',
    N'Show import action',
    N'Show import action'
)
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'waitingForClarificationInvoicesOnlyListedhere')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'waitingForClarificationInvoicesOnlyListedhere',
    N'Supplier invoices that are <span class="font-weight-bold">Waitting for clarification</span> only listed here!',
    N'Supplier invoices that are <span class="font-weight-bold">Waitting for clarification</span> only listed here!',
    N'Supplier invoices that are <span class="font-weight-bold">Waitting for clarification</span> only listed here!',
    N'Supplier invoices that are <span class="font-weight-bold">Waitting for clarification</span> only listed here!'
)
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offerReport' AND [Key] = 'productNumber')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'offerReport', N'productNumber',
    N'Product number',
    N'Product number',
    N'Product number',
    N'Product number'
)
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offerReport' AND [Key] = 'productName')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'offerReport', N'productName',
    N'Product name',
    N'Product name',
    N'Product name',
    N'Product name'
)
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offerReport' AND [Key] = 'totalPercentage')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'offerReport', N'totalPercentage',
    N'% of total',
    N'% of total',
    N'% of total',
    N'% of total'
)
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offerReport' AND [Key] = 'total')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'offerReport', N'total',
    N'Total',
    N'Totalt',
    N'Totalt',
    N'Totalt'
)
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'numberOfEmployees')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'lead', N'numberOfEmployees',
    N'Number of employees',
    N'Number of employees',
    N'Number of employees',
    N'Number of employees'
)
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'batchNumbers')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'batchNumbers',
    N'Batch numbers',
    N'Batch numbers',
    N'Batch numbers',
    N'Batch numbers'
)
END;

/* Department settings translations */

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'departments')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'layout', N'departments',
    N'Departments',
    N'Departments',
    N'Departments',
    N'Departments'
)
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'departments' AND [Key] = 'addDepartment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'departments', N'addDepartment',
    N'Add department',
    N'Add department',
    N'Add department',
    N'Add department'
)
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'departments' AND [Key] = 'updateDepartment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'departments', N'updateDepartment',
    N'Update department',
    N'Update department',
    N'Update department',
    N'Update department'
)
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'departments' AND [Key] = 'selectDepartment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'departments', N'selectDepartment',
    N'Select department',
    N'Select department',
    N'Select department',
    N'Select department'
)
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'departments' AND [Key] = 'selectDepartments')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'departments', N'selectDepartments',
    N'Select departments',
    N'Select departments',
    N'Select departments',
    N'Select departments'
)
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'production')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'layout', N'production', N'Production', N'Production', N'Production', N'Production')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'props' AND [Key] = 'addNewRows')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'props', N'addNewRows', N'Add new rows', N'Add new rows', N'Add new rows', N'Add new rows')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'dashboard' AND [Key] = 'leadCallsChart')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'dashboard', N'leadCallsChart',
    N'Lead calls chart',
    N'Lead calls chart',
    N'Lead calls chart',
    N'Lead calls chart'
)
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'dashboard' AND [Key] = 'numberOfCallsChartTitle')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'dashboard', N'numberOfCallsChartTitle',
    N'Number of calls by status',
    N'Number of calls by status',
    N'Number of calls by status',
    N'Number of calls by status'
)
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'earningOnSale')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'earningOnSale',
    N'Earning on sale',
    N'Earning on sale',
    N'Earning on sale',
    N'Earning on sale'
)
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'earningOnCost')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'earningOnCost',
    N'Earning on cost',
    N'Earning on cost',
    N'Earning on cost',
    N'Earning on cost'
)
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orderReport' AND [Key] = 'facility')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'orderReport', N'facility',
    N'Anlegg:',
    N'Anlegg:',
    N'Anlegg:',
    N'Anlegg:'
)
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orderReport' AND [Key] = 'facilityAddress')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'orderReport', N'facilityAddress',
    N'Anleggsadresse(r):',
    N'Anleggsadresse(r):',
    N'Anleggsadresse(r):',
    N'Anleggsadresse(r):'
)
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'equipmentStatus')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'settings', N'equipmentStatus',
    N'Equipment status',
    N'Equipment status',
    N'Equipment status',
    N'Equipment status'
)
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'dontDoRoundingInInvoice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'settings', N'dontDoRoundingInInvoice',
    N'Don''t do rounding in invoice',
    N'Don''t do rounding in invoice',
    N'Don''t do rounding in invoice',
    N'Don''t do rounding in invoice'
)
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'deliveryTime')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'deliveryTime',
    N'Delivery time',
    N'Delivery time',
    N'Delivery time',
    N'Delivery time'
)
END;

/* Invoice translations */
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'standardEnglishInvoiceText')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'standardEnglishInvoiceText',
    N'Standard English invoice text',
    N'Standard English invoice text',
    N'Standard English invoice text',
    N'Standard English invoice text'
)
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoicePdf' AND [Key] = 'paymentReminder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoicePdf', N'paymentReminder',
    N'BETALINGSPÅMINNELSE',
    N'BETALINGSPÅMINNELSE',
    N'BETALINGSPÅMINNELSE',
    N'BETALINGSPÅMINNELSE'
)
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoicePdf' AND [Key] = 'paymentReminderMessage')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoicePdf', N'paymentReminderMessage',
    N'Vi kan ikke se å ha mottatt innbetaling for denne fakturaen. Vi ber om at utestående beløp betales inn omgående. Dersom dere har betalt i løpet av de siste dagene ber vi dere om å se bort i fra denne henvendelsen.',
    N'Vi kan ikke se å ha mottatt innbetaling for denne fakturaen. Vi ber om at utestående beløp betales inn omgående. Dersom dere har betalt i løpet av de siste dagene ber vi dere om å se bort i fra denne henvendelsen.',
    N'Vi kan ikke se å ha mottatt innbetaling for denne fakturaen. Vi ber om at utestående beløp betales inn omgående. Dersom dere har betalt i løpet av de siste dagene ber vi dere om å se bort i fra denne henvendelsen.',
    N'Vi kan ikke se å ha mottatt innbetaling for denne fakturaen. Vi ber om at utestående beløp betales inn omgående. Dersom dere har betalt i løpet av de siste dagene ber vi dere om å se bort i fra denne henvendelsen.'
)
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'avaliaPrintService')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'settings', N'avaliaPrintService',
    N'Avalia print service',
    N'Avalia print service',
    N'Avalia print service',
    N'Avalia print service'
)
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'dashboard' AND [Key] = 'leadsCallsChartPerUser')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'dashboard', N'leadsCallsChartPerUser',
    N'Leads call chart per user',
    N'Leads call chart per user',
    N'Leads call chart per user',
    N'Leads call chart per user'
)
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'dashboard' AND [Key] = 'leadsCallsChartPerUserTitle')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'dashboard', N'leadsCallsChartPerUserTitle',
    N'Number of calls per user per period',
    N'Number of calls per user per period',
    N'Number of calls per user per period',
    N'Number of calls per user per period'
)
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'nextInspectionOn')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'nextInspectionOn', N'Next inspection on', N'Next inspection on', N'Next inspection on', N'Next inspection on')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'nextInspectionFrom')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'nextInspectionFrom', N'Next inspection from', N'Next inspection from', N'Next inspection from', N'Next inspection from')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'nextInspectionTill')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'nextInspectionTill', N'Next inspection till', N'Next inspection till', N'Next inspection till', N'Next inspection till')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'scheduledDate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'scheduledDate', N'Scheduled date', N'Scheduled date', N'Scheduled date', N'Scheduled date')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'openInspectionFound')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inspection', N'openInspectionFound', N'Open inspection found', N'Open inspection found', N'Open inspection found', N'Open inspection found')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'openInspectionFoundWithStatusMsg')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inspection', N'openInspectionFoundWithStatusMsg',
        N'There is an open inspection found with status <strong>{inspectionStatus}</strong>.',
        N'There is an open inspection found with status <strong>{inspectionStatus}</strong>.',
        N'There is an open inspection found with status <strong>{inspectionStatus}</strong>.',
        N'There is an open inspection found with status <strong>{inspectionStatus}</strong>.'
    )
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'openExisting')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inspection', N'openExisting',
        N'Open existing',
        N'Open existing',
        N'Open existing',
        N'Open existing'
    )
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'dashboard' AND [Key] = 'leadsCallsChartPerUserAndStatus')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'dashboard', N'leadsCallsChartPerUserAndStatus',
    N'Leads call chart per user and status',
    N'Leads call chart per user and status',
    N'Leads call chart per user and status',
    N'Leads call chart per user and status'
)
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'dashboard' AND [Key] = 'leadsCallsChartPerUserAndStatusTitle')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'dashboard', N'leadsCallsChartPerUserAndStatusTitle',
    N'Number of calls per user and status',
    N'Number of calls per user and status',
    N'Number of calls per user and status',
    N'Number of calls per user and status'
)
END;