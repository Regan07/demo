
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'doNotAllowEmailSendingFromDomain')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'settings', N'doNotAllowEmailSendingFromDomain', N'Do not allow email sending from domain', N'Ikke tillatt epostutsending fra domene', N'Do not allow email sending from domain', N'Do not allow email sending from domain')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'file' AND [Key] = 'offer')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'file', N'offer', N'Offer', N'Tilbud', N'Offer', N'Offer')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'stockHistory')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'stockHistory', N'Stock history', N'Stock history', N'Stock history', N'Stock history')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'productCreated')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'productCreated', N'Product created', N'Product created', N'Product created', N'Product created')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'productUpdated')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'productUpdated', N'Product updated', N'Product updated', N'Product updated', N'Product updated')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'productCreatedFromExcelImport')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'productCreatedFromExcelImport', N'Product created from excel import', N'Product created from excel import', N'Product created from excel import', N'Product created from excel import')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'productUpdatedFromExcelImport')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'productCreatedFromExcelImport', N'Product updated from excel import', N'Product updated from excel import', N'Product updated from excel import', N'Product updated from excel import')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoicePdf' AND [Key] = 'bestiller')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoicePdf', N'bestiller', N'Bestiller', N'Bestiller', N'Bestiller', N'Bestiller')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'notFound')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'notFound', N'Not found', N'Not found', N'Not found', N'Not found')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'hideCheckpointIfNoLabelSet')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'hideCheckpointIfNoLabelSet', N'Hide checkpoint if no label set', N'Hide checkpoint if no label set', N'Hide checkpoint if no label set', N'Hide checkpoint if no label set')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integration' AND [Key] = 'syncMultipleEquipments')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'integration', N'syncMultipleEquipments', N'Sync multiple equipments', N'Sync multiple equipments', N'Sync multiple equipments', N'Sync multiple equipments')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'dialCode')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'dialCode', N'Dial code', N'Dial code', N'Dial code', N'Dial code')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'loggedInUser')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'loggedInUser', N'Logged in user', N'Logged in user', N'Logged in user', N'Logged in user')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'searchAll')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'searchAll', N'Search all', N'Search all', N'Search all', N'Search all')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'hidden')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'hidden', N'Hidden', N'Hidden', N'Hidden', N'Hidden')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'syncToPO')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'syncToPO', N'Sync to PO', N'Sync to PO', N'Sync to PO', N'Sync to PO')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoicePdf' AND [Key] = 'vatnr2')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoicePdf', N'vatnr2', N'VAT-No', N'MVA-No.', N'VAT-No', N'Momsnr.')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoicePdf' AND [Key] = 'serviceContractNumber')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoicePdf', N'serviceContractNumber', N'Service contract number', N'ServiceKontrakt nummer', N'Service contract number', N'Service contract number')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'canRelateEquipment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'canRelateEquipment', N'Can relate to equipment', N'Can relate to equipment', N'Can relate to equipment', N'Can relate to equipment')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'orderItemCreatedAt')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'orderItemCreatedAt', N'Order item created at', N'Ordrelinje opprettet den', N'Order item created at', N'Order item created at')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'orderItemInvoicedAt')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'orderItemInvoicedAt', N'Order item invoiced at', N'Ordrelinje fakturert den', N'Order item invoiced at', N'Order item invoiced at')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'setEquipmentSerialNumberForDimSetting')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'settings', N'setEquipmentSerialNumberForDimSetting', N'Set equipment serial number for dimension setting', N'Set equipment serial number for dimension setting', N'Set equipment serial number for dimension setting', N'Set equipment serial number for dimension setting')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'createAsFacilityAddress')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customer', N'createAsFacilityAddress', N'Create as facility address', N'Opprett som anleggsadresse', N'Create as facility address', N'Create as facility address')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'showMore')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'showMore', N'Show more', N'Show more', N'Show more', N'Show more')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'showLess')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'showLess', N'Show less', N'Show less', N'Show less', N'Show less')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'expenses' AND [Key] = 'notbooked')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'expenses', N'notbooked', N'Not booked', N'Ikke bokført', N'Not booked', N'Not booked')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'expenses' AND [Key] = 'book')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'expenses', N'book', N'Book', N'Bokfør', N'Book', N'Book')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'showAllFilesToCustomerPortal')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'settings', N'showAllFilesToCustomerPortal', N'Show all files in customerportal', N'Show all files in customerportal', N'Show all files in customerportal', N'Show all files in customerportal')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'allowedToShowAllFilesOnCustomerPortal')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'settings', N'allowedToShowAllFilesOnCustomerPortal', N'Allowed to show all files in customerportal', N'Allowed to show all files in customerportal', N'Allowed to show all files in customerportal', N'Allowed to show all files in customerportal')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'setEndDateAsEmpty')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'setEndDateAsEmpty', N'Set end date as empty', N'Sluttdato skal stå tom', N'Set end date as empty', N'Set end date as empty')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'progress')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'progress', N'Progress', N'Fremgang', N'Progress', N'Progress')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'preDateLastWeek')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'preDateLastWeek', N'Last week', N'Last week', N'Last week', N'Last week')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'showInvoicedStateWithUninvoicedLinesOnly')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'showInvoicedStateWithUninvoicedLinesOnly', N'Show invoiced orders with uninvoiced lines', N'Show invoiced orders with uninvoiced lines', N'Show invoiced orders with uninvoiced lines', N'Show invoiced orders with uninvoiced lines')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'leaveEmptyToGenerateNew')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customer', N'leaveEmptyToGenerateNew', N'Leave empty to generate new', N'La stå tomt for autonummer', N'Leave empty to generate new', N'Leave empty to generate new')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'intervalType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inspection', N'intervalType', N'Interval type', N'Interval type', N'Interval type', N'Interval type')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'intervalType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inspection', N'intervalType', N'Interval type', N'Interval type', N'Interval type', N'Interval type')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'intervalType' AND [Key] = 'hourly')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'intervalType', N'hourly', N'Hourly', N'Hourly', N'Hourly', N'Hourly')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'intervalType' AND [Key] = 'monthly')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'intervalType', N'monthly', N'Monthly', N'Monthly', N'Monthly', N'Monthly')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'interval')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inspection', N'interval', N'Interval', N'Interval', N'Interval', N'Interval')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'privateToCompanySwitchWarningForPO')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customer', N'privateToCompanySwitchWarningForPO', 
    
    N'There is a temporary error with changing customer type from Private to Company. The solution is to change the type in PowerOffice first and then press Update on this page. Otherwise, the changes will not be saved. We are working on a solution.', 
    N'Det er en midlertidig feil med endring av kundetype fra Privat til Selskap. Løsningen er å endre type i PowerOffice først og deretter trykke på Oppdater på denne siden. Ellers blir ikke endringene lagret. Vi jobber med å løse dette.', 
    N'There is a temporary error with changing customer type from Private to Company. The solution is to change the type in PowerOffice first and then press Update on this page. Otherwise, the changes will not be saved. We are working on a solution.', 
    N'There is a temporary error with changing customer type from Private to Company. The solution is to change the type in PowerOffice first and then press Update on this page. Otherwise, the changes will not be saved. We are working on a solution.')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'equipmentPnr')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'equipmentPnr', N'Equipment Pnr', N'Equipment Pnr', N'Equipment Pnr', N'Equipment Pnr')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orderReport' AND [Key] = 'equipmentNoShort')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'orderReport', N'equipmentNoShort', N'Anl.nr.', N'Anl.nr.', N'Anl.nr.', N'Anl.nr.')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orderReport' AND [Key] = 'equipmentNameShort')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'orderReport', N'equipmentNameShort', N'Anl.navn.', N'Anl.navn.', N'Anl.navn.', N'Anl.navn.')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'includeProductsFromEquipment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'includeProductsFromEquipment', N'Include products from equipment on this order.', N'Ta med produkter fra anlegget til ordre.', N'Include products from equipment on this order.', N'Include products from equipment on this order.')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'user' AND [Key] = 'sendMonthlyExpenseReport')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'user', N'sendMonthlyExpenseReport', N'Send monthly expense report', N'Send monthly expense report', N'Send monthly expense report', N'Send monthly expense report')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'user' AND [Key] = 'expenseReportRecipients')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'user', N'expenseReportRecipients', N'Expense report recipients', N'Expense report recipients', N'Expense report recipients', N'Expense report recipients')
END;



IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'allowMailSending')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'admin', N'allowMailSending', N'Allow mail sendiing', N'Allow mail sendiing', N'Allow mail sendiing', N'Allow mail sendiing')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'finalizing')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inspection', N'finalizing', N'Finalizing', N'Finalizing', N'Finalizing', N'Finalizing')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integration' AND [Key] = 'syncEQDimOnCreation')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'integration', N'syncEQDimOnCreation', N'Sync Dimension on Equipment creation', N'Sync Dimension on Equipment creation', N'Sync Dimension on Equipment creation', N'Sync Dimension on Equipment creation')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'archivingInspeciton')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inspection', N'archivingInspeciton', N'Archiving inspection', N'Archiving inspection', N'Archiving inspection', N'Archiving inspection')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'tabs')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'tabs', N'Tab(s)', N'Tab(s)', N'Tab(s)', N'Tab(s)')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'hse' AND [Key] = 'substitutionAssessment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'hse', N'substitutionAssessment', N'Substitution assessment', N'Substitution assessment', N'Substitution assessment', N'Substitution assessment')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'hse' AND [Key] = 'substitutionAssessmentComment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'hse', N'substitutionAssessmentComment', N'Substitution assessment comment', N'Substitution assessment comment', N'Substitution assessment comment', N'Substitution assessment comment')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'hse' AND [Key] = 'assessed')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'hse', N'assessed', N'Assessed', N'Assessed', N'Assessed', N'Assessed')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'hse' AND [Key] = 'notAssessed')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'hse', N'notAssessed', N'Not assessed', N'Not assessed', N'Not assessed', N'Not assessed')
END;