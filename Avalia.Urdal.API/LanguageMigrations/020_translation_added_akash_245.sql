
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'gotoWebApp')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'common', N'gotoWebApp', N'Go to web app', N'Go to web app')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'noLinesFoundForPacking')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'noLinesFoundForPacking', N'No lines found for packing', N'No lines found for packing')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'isFavourite')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'common', N'isFavourite', N'Is favourite', N'Is favourite')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'hse' AND [Key] = 'expiresFrom')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'hse', N'expiresFrom', N'Expires from', N'Utløper fra')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'hse' AND [Key] = 'expiresTo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'hse', N'expiresTo', N'Expires to', N'Utløper til')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'fromMailAddress')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'common', N'fromMailAddress', N'From Mail Address', N'From Mail Address')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'hse' AND [Key] = 'addMeasure')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'hse', N'addMeasure', N'Add measure', N'Add measure')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'hse' AND [Key] = 'updateMeasure')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'hse', N'updateMeasure', N'Update Measure', N'Update Measure')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'measure')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'layout', N'measure', N'Measure', N'Measure')
END;



IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'import' AND [Key] = 'importOrders')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'import', N'importOrders', N'Import Orders', N'Importer Ordrene')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'deviation')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'layout', N'deviation', N'Deviation', N'Deviation')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'downloadExcel')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'common', N'downloadExcel', N'Download Excel', N'Last ned Excel')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'invoiceAddress')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'invoiceAddress', N'Invoice Address', N'Fakturaadresse')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'searchEquipments')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'common', N'searchEquipments', N'Search equipments', N'Søke anlegg')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'install')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'common', N'install', N'Install', N'Install')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'company')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'layout', N'company', N'Company', N'Selskap')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'myStatus')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'myStatus', N'My status', N'Min status')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'timer' AND [Key] = 'billable')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'timer', N'billable', N'Project hours', N'Arbeidstimer')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'timer' AND [Key] = 'nonBillable')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'timer', N'nonBillable', N'Absence hours', N'Fraværstimer')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'timer' AND [Key] = 'absenceType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'timer', N'absenceType', N'Absence type', N'Fraværstype')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'warehouseDashboard' AND [Key] = 'scanText')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'warehouseDashboard', N'scanText', N'Scan order number or barcode', N'Skann ordrenummer eller strekkode')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'warehouseDashboard' AND [Key] = 'customerOrder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'warehouseDashboard', N'customerOrder', N'Customer orders', N'Kundeordre')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'warehouseDashboard' AND [Key] = 'receiveSupplierOrder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'warehouseDashboard', N'receiveSupplierOrder', N'Receive supplier orders', N'Motta leverandørordre')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'warehouseDashboard' AND [Key] = 'adjustmentOrders')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'warehouseDashboard', N'adjustmentOrders', N'Adjustment orders', N'Justeringsordre')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'warehouseDashboard' AND [Key] = 'transferOrders')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'warehouseDashboard', N'transferOrders', N'Transfer orders', N'Overføringsordre')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'warehouseDashboard' AND [Key] = 'cycleCount')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'warehouseDashboard', N'cycleCount', N'Cycle count', N'Varetelling')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'warehouseDashboard' AND [Key] = 'product')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'warehouseDashboard', N'product', N'Product', N'Produkter')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'warehouseDashboard' AND [Key] = 'inStoreSale')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'warehouseDashboard', N'inStoreSale', N'In store sale', N'In store sale')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ccsheet' AND [Key] = 'unit')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'ccsheet', N'unit', N'Unit', N'Unit')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'ordered')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'ordered', N'Ord.', N'Ord.')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'received')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'received', N'Rec.', N'Rec.')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'rest')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'rest', N'Rest', N'Rest')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'complete')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'complete', N'Complete', N'Ferdig')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'products')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'products', N'Products', N'Produkter')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'delivery')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'delivery', N'Del', N'Del')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'receiveOrder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'receiveOrder', N'Receive order', N'Motta ordre')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'scanProduct')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'scanProduct', N'Scan barcode of a product', N'Skann strekkode for et produkt')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ccsheet' AND [Key] = 'noSheetFound')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'ccsheet', N'noSheetFound', N'No CCSheet Found!', N'Ingen telleskjema funnet!')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ccsheet' AND [Key] = 'noProductOnLocation')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'ccsheet', N'noProductOnLocation', N'No product is found on this location!', N'Ingen produkter funnet på denne lokasjonen!')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ccsheet' AND [Key] = 'noProductOnLocation')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'ccsheet', N'noProductOnLocation', N'Stock take for the chosen location has already been performed. Do you want to continue counting in this location or clear data and perform new stock take?', N'Telling har blitt fullført for denne lokasjonen. Ønsker du å forsette med denne lokasjonen eller nullstille data og telle om igjen?')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ccsheet' AND [Key] = 'ccsheetAddProduct')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'ccsheet', N'ccsheetAddProduct', N'Product is not added to this ccsheet would like to add ?', N'Produkt ligger ikke i telleskjema. Vil du legge til?')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'rates')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'layout', N'rates', N'Rates', N'Rates')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'noFilesToUpload')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'common', N'noFilesToUpload', N'There are no files to upload', N'There are no files to upload')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'fileUploadHint')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'common', N'fileUploadHint', N'Drop your file(s) here, or click icon to select them.', N'Drop your file(s) here, or click icon to select them.')
END;

---

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'collect')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'collect', N'Collect', N'Collect')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'pick')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'pick', N'Pick', N'Hente')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'receive')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'receive', N'Receive', N'Mottat')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'orderComplete')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'orderComplete', N'Order will be completed. Continue?', N'Order will be completed. Continue?')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ccsheet' AND [Key] = 'info')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'ccsheet', N'info', N'Message!', N'Melding!')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ccsheet' AND [Key] = 'warehouse')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'ccsheet', N'warehouse', N'Warehouse', N'Lager')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ccsheet' AND [Key] = 'count')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'ccsheet', N'count', N'Count', N'Telle')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ccsheet' AND [Key] = 'created')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'ccsheet', N'created', N'Created', N'Opprettet')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ccsheet' AND [Key] = 'closeComplete')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'ccsheet', N'closeComplete', N'Close & Complete', N'Lukk og fullfør')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ccsheet' AND [Key] = 'stock')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'ccsheet', N'stock', N'Stock', N'Lager')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ccsheet' AND [Key] = 'scanLocation')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'ccsheet', N'scanLocation', N'Scan or enter location', N'Skann eller skriv inn lokasjon')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ccsheet' AND [Key] = 'nextLoc')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'ccsheet', N'nextLoc', N'Next Loc', N'Neste lok')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ccsheet' AND [Key] = 'continueCount')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'ccsheet', N'continueCount', N'Continue counting', N'Fortsett å telle')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ccsheet' AND [Key] = 'clearAndRecount')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'ccsheet', N'clearAndRecount', N'Clear & recount', N'Nullstill og telle om')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ccsheet' AND [Key] = 'completeRecount')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'ccsheet', N'completeRecount', N'Complete recount', N'Fullfør omtelling')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ccsheet' AND [Key] = 'stockTake')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'ccsheet', N'stockTake', N'Stock take for the chosen location has already been performed. Do you want to continue counting in this location or clear data and perform new stock take?', N'Telling har blitt fullført for denne lokasjonen. Ønsker du å forsette med denne lokasjonen eller nullstille data og telle om igjen?')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'qtyExceeds')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'qtyExceeds', N'Qty Exceeds', N'Antall overskrider')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'noLocFound')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'product', N'noLocFound', N'No Location Found!', N'Ingen lokasjon funnet!')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'noProductFound')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'product', N'noProductFound', N'No Product Found!', N'Ingen produkter funnet!')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'location')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'location', N'Loc', N'Loc')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'receiving')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'receiving', N'Receiving', N'Receiving')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'scanLoc')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'product', N'scanLoc', N'Scan Loc.', N'Skan lok.')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'availableToPick')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'availableToPick', N'Avail qty(s) to receive', N'Avail qty(s) to receive')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'pickedQty')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'pickedQty', N'Pic.', N'Pic.')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'app' AND [Key] = 'resetAndClose')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'app', N'resetAndClose', N'Reset & Close', N'Reset & Close')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'leakControlDate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'equipment', N'leakControlDate', N'Leak control Date', N'Leak control Date')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'incharge')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'common', N'incharge', N'Incharge', N'Incharge')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'warehouse' AND [Key] = 'segment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'warehouse', N'segment', N'Segment', N'Segment')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'copyToAnotherOrder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'copyToAnotherOrder', N'Copy to another order', N'Copy to another order')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'copyToAnotherProject')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'copyToAnotherProject', N'Copy to another prder', N'Copy to another prder')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'selectOrderToCopy')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'selectOrderToCopy', N'Select order to copy', N'Select order to copy')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'copiedTo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'copiedTo', N'Copied to', N'Copied to')
END;

-- 


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'equipmentHavingSensors')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'common', N'equipmentHavingSensors', N'Equipment having sensors', N'Equipment having sensors')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'sensorDetails')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'equipment', N'sensorDetails', N'Sensor details', N'Sensor details')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'minTemperature')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'equipment', N'minTemperature', N'Min temperature', N'Min temperature')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'maxTemperature')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'equipment', N'maxTemperature', N'Max temperature', N'Max temperature')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'createDeviationForTemperature')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'equipment', N'createDeviationForTemperature', N'Create deviation on temperature exceeding or decreasing', N'Create deviation on temperature exceeding or decreasing')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'minBattery')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'equipment', N'minBattery', N'Min battery', N'Min battery')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'maxBattery')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'equipment', N'maxBattery', N'Max battery', N'Max battery')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'createDeviationForBattery')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'equipment', N'createDeviationForBattery', N'Create deviation on battery exceeding or decreasing', N'Create deviation on battery exceeding or decreasing')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'sensorId')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'equipment', N'sensorId', N'Sensor Id', N'Sensor Id')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'copyFromPrevious')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'equipment', N'copyFromPrevious', N'Copy from previous', N'Opprett fra siste')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'createNew')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'equipment', N'createNew', N'Create new', N'Opprett ny')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'selectAddress')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'equipment', N'selectAddress', N'Select address', N'Velg adresse')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'equipmentNotFound')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'equipment', N'equipmentNotFound', N'Equipment with this barcode not found', N'Equipment with this barcode not found')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'approved')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'equipment', N'approved', N'Approved', N'Bruk anbefalt')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'started')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'equipment', N'started', N'Started', N'Påbegynt')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'permissions' AND [Key] = 'hseInternalEquipments')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'permissions', N'hseInternalEquipments', N'HSE Internal Equipments', N'HMS Internt Utstyr')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'permissions' AND [Key] = 'hseMeasures')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'permissions', N'hseMeasures', N'HSE Measures', N'HMS Measures')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'withProducts')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'withProducts', N'With products', N'With products')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'withDocuments')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'withDocuments', N'With documents', N'With documents')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'newOffer')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'common', N'newOffer', N'New offer', N'New offer')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'orderWasCreatedFromOffer')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'common', N'orderWasCreatedFromOffer', N'This order was created from offer', N'This order was created from offer')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'offerCreatedFromThisOrder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'common', N'offerCreatedFromThisOrder', N'The offer created from this order', N'The offer created from this order')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'offerWasCreatedFromOrder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'common', N'offerWasCreatedFromOrder', N'This offer was created from order', N'This offer was created from order')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'orderCreatedFromThisOffer')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'common', N'orderCreatedFromThisOffer', N'The order created from this offer', N'The order created from this offer')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'onlyProducts')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'onlyProducts', N'Only products', N'Only products')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'onlyHours')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'onlyHours', N'Only hours', N'Only hours')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'onlyInvoiced')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'onlyInvoiced', N'Only invoiced', N'Only invoiced')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'onlyNotInvoiced')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'onlyNotInvoiced', N'Only not invoiced', N'Only not invoiced')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'hourReport')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'reports', N'hourReport', N'Hour report', N'Time rapport')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'productReport')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'reports', N'productReport', N'Product report', N'Materialliste')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'invoice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'reports', N'invoice', N'Invoice', N'Faktura')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'profile')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'common', N'profile', N'Profile', N'Profile')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'urlNotFound')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'common', N'urlNotFound', N'URL not found', N'URL ikke funnet')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'withImages')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'withImages', N'With images', N'With images')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'alternativeProductNumber_1')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'product', N'alternativeProductNumber_1', N'Alternative partnr 1', N'Alternativ varenr 1')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'alternativeProductNumber_2')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'product', N'alternativeProductNumber_2', N'Alternative partnr 2', N'Alternativ varenr 2')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'calendar' AND [Key] = 'scheduler')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'calendar', N'scheduler', N'Scheduler', N'Scheduler')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'assignedTo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'common', N'assignedTo', N'Assigned to', N'Tildelt til')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'assignedBy')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'common', N'assignedBy', N'Assigned by', N'Opprettet av')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'importTranslations')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'common', N'importTranslations', N'Import translations', N'Import translations')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'pnr')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'equipment', N'pnr', N'Pnr', N'Pnr')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'equipmentFabricate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'equipmentFabricate', N'Equipment fabricate', N'Anlegg fabrikat')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'equipmentModel')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'equipmentModel', N'Equipment model', N'Anlegg modell')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'equipmentSNo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'equipmentSNo', N'Equipment S.No', N'Equipment S.No')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'employee' AND [Key] = 'powerofficeCode')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'employee', N'powerofficeCode', N'Poweroffice code', N'Poweroffice code')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'employee' AND [Key] = 'powerofficeCode')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'employee', N'powerofficeCode', N'Poweroffice code', N'Poweroffice code')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'hse' AND [Key] = 'internalCost')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'hse', N'internalCost', N'Internal cost', N'Internal cost')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'hse' AND [Key] = 'customerCost')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'hse', N'customerCost', N'Customer cost', N'Customer cost')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'hse' AND [Key] = 'addCostToOverview')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'hse', N'addCostToOverview', N'Add cost to overview', N'Add cost to overview')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'equipmentDetail')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'settings', N'equipmentDetail', N'Equipment detail', N'Equipment detail')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'detailType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'equipment', N'detailType', N'Detail type', N'Detail type')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'equipmentDetails')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'equipment', N'equipmentDetails', N'Equipment Details', N'Utstyrs detaljer')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'text')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'common', N'text', N'Text', N'Text')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integration' AND [Key] = 'takeInvoiceNumberFromTwentyFourSeven')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'integration', N'takeInvoiceNumberFromTwentyFourSeven', N'Take next invoice number from 24seven', N'Take next invoice number from 24seven')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integration' AND [Key] = 'lastInvoiceDateOnTwentyFourSeven')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'integration', N'lastInvoiceDateOnTwentyFourSeven', N'Last invoice date on 24seven', N'Last invoice date on 24seven')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'onlySumWithoutOrders')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'reports', N'onlySumWithoutOrders', N'Show only sum without orders', N'Show only sum without orders')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'hideAddRatesFromOverview')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'admin', N'hideAddRatesFromOverview', N'Hide add rates from overview', N'Hide add rates from overview')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'hideAddHoursFromOverview')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'admin', N'hideAddHoursFromOverview', N'hide add hours from overview', N'hide add hours from overview')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'genertatePnr')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'equipment', N'genertatePnr', N'Genertate Pnr', N'Genertate Pnr')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'fillDescriptionFromEquipment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'fillDescriptionFromEquipment', N'Fill description from equipment', N'Fill description from equipment')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'createProduct')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'equipment', N'createProduct', N'Create product', N'Create product')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'currency' AND [Key] = 'saveAndUpdateWithPrices')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'currency', N'saveAndUpdateWithPrices', N'Save/Update with prices', N'Save/Update with prices')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'creditSaleType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'customer', N'creditSaleType', N'Credit sale', N'Kreditt salg')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'cashSaleType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'customer', N'cashSaleType', N'Cash sale', N'Kontant salg')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'normalSaleType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'customer', N'normalSaleType', N'Sales abroad', N'Salg utland')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'defaultSaleType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'customer', N'defaultSaleType', N'Default sale type', N'Default sale type')
END;

--- 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'accountid')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'customer', N'accountid', N'Account Id', N'Account Id')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'updateSaleType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'customer', N'updateSaleType', N'Update sale type', N'Update sale type')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'addSalesType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'customer', N'addSalesType', N'Add sale type', N'Add sale type')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'backgroundJobStatus' AND [Key] = 'partially_completed')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'backgroundJobStatus', N'partially_completed', N'Partially completed', N'Partially completed')
END;

-- 13-02-2023

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'orderCreatedFrom')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'orderCreatedFrom', N'Order created from', N'Order created from')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'orderCreatedTo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'orderCreatedTo', N'Order created to', N'Order created to')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'orderItemCreatedFrom')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'orderItemCreatedFrom', N'Order item created from', N'Order item created from')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'orderItemCreatedTo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'orderItemCreatedTo', N'Order item created to', N'Order item created to')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'pickList')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'pickList', N'Pick list', N'Plukkliste')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'dashboardWidget' AND [Key] = 'totalDeviationInThisYear')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'dashboardWidget', N'totalDeviationInThisYear', N'Total deviation this year', N'Total deviation this year')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'dashboardWidget' AND [Key] = 'offerSumInThisYear')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'dashboardWidget', N'offerSumInThisYear', N'Offer values this year', N'Offer values this year')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'dashboardWidget' AND [Key] = 'acceptedOfferSumInThisYear')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'dashboardWidget', N'acceptedOfferSumInThisYear', N'Accepted offer values this year', N'Accepted offer values this year')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'dashboardWidget' AND [Key] = 'manageWidgets')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'dashboardWidget', N'manageWidgets', N'Manage Widgets', N'Manage Widgets')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'forExpense')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'common', N'forExpense', N'For expense', N'For expense')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'updateOfferType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'settings', N'updateOfferType', N'Update offer type', N'Update offer type')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'addOfferType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'settings', N'addOfferType', N'Add offer type', N'Add offer type')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'confirmNewOfferType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'common', N'confirmNewOfferType', N'Do you want add new offer type', N'Do you want add new offer type')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'vismaBusiness')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'layout', N'vismaBusiness', N'Visma business', N'Visma business')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integration' AND [Key] = 'databaseId')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'integration', N'databaseId', N'Database Id', N'Database Id')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'offerCreatedFrom')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'reports', N'offerCreatedFrom', N'Created from', N'Created from')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'offerCreatedTo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'reports', N'offerCreatedTo', N'Created to', N'Created to')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'cordel')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'layout', N'cordel', N'Cordel', N'Cordel')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'hasNextServiceCalculation')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'order', N'hasNextServiceCalculation', N'Has next service calculation', N'Has next service calculation', N'Has next service calculation')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'time')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'common', N'time', N'Time', N'Time', N'Time')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'hour')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'common', N'hour', N'Hour', N'Hour', N'Hour')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'noPermission')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'common', N'noPermission', N'No permission', N'No permission', N'No permission')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'user' AND [Key] = 'visibleForResourcePlanner')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'user', N'visibleForResourcePlanner', N'Visible for resource planner', N'Visible for resource planner', N'Visible for resource planner')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'preparingWorkspace')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'layout', N'preparingWorkspace', N'Please wait preparing your workspace', N'Please wait preparing your workspace', N'Please wait preparing your workspace')
END; 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'willPrepareAndSendThroughEmail')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'reports', N'willPrepareAndSendThroughEmail', N'We are preparing your report and it will be sent to your email when ready', N'We are preparing your report and it will be sent to your email when ready', N'We are preparing your report and it will be sent to your email when ready')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'documentSignature')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'documents', N'documentSignature', N'Document signature', N'Document signature', N'Document signature')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'documentSignature')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'documents', N'documentSignature', N'Document signature', N'Document signature', N'Document signature')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'validityTime')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'documents', N'validityTime', N'Validity time', N'Validity time', N'Validity time')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'signers')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'documents', N'signers', N'Signers', N'Signers', N'Signers')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'emailDocumentsAfterSigning')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'documents', N'emailDocumentsAfterSigning', N'Email documents after signing', N'Email documents after signing', N'Email documents after signing')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'requireSigneeToReadDocument')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'documents', N'requireSigneeToReadDocument', N'Require the signee to read the document', N'Require the signee to read the document', N'Require the signee to read the document')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'signaturesInSpecificOrder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'documents', N'signaturesInSpecificOrder', N'Signatures in a specific order', N'Signatures in a specific order', N'Signatures in a specific order')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'signaturesInSpecificOrder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'documents', N'signaturesInSpecificOrder', N'Signatures in a specific order', N'Signatures in a specific order', N'Signatures in a specific order')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'addSigner')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'documents', N'addSigner', N'Add signer', N'Add signer', N'Add signer')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'allowSigningWithoutStrongAuthentication')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'documents', N'allowSigningWithoutStrongAuthentication', N'Allow signing without strong authentication', N'Allow signing without strong authentication', N'Allow signing without strong authentication')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'signAsOrganization')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'documents', N'signAsOrganization', N'Sign as organization', N'Sign as organization', N'Sign as organization')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'notifyInviteesWhenEveryoneHasSigned')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'documents', N'notifyInviteesWhenEveryoneHasSigned', N'Notify invitees when everyone has signed', N'Notify invitees when everyone has signed', N'Notify invitees when everyone has signed')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'emailMessage')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'documents', N'emailMessage', N'Email message', N'Email message', N'Email message')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'invitationSetting')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'documents', N'invitationSetting', N'Invitation setting', N'Invitation setting', N'Invitation setting')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'invitationValidTill')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'documents', N'invitationValidTill', N'Invitation is valid until', N'Invitation is valid until', N'Invitation is valid until')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'hasReminder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'documents', N'hasReminder', N'Has reminder', N'Has reminder', N'Has reminder')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'tripletexElectric')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'layout', N'tripletexElectric', N'Tripletex Electric', N'Tripletex Electric', N'Tripletex Electric')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'beta')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'layout', N'beta', N'Beta', N'Beta', N'Beta')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'rememberToResendIinoviceOrEHF')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'invoice', N'rememberToResendIinoviceOrEHF', N'Important: Remember to resend the invoice as either EHF or on Mail based on how it was completed (see the history)', N'Important: Remember to resend the invoice as either EHF or on Mail based on how it was completed (see the history)', N'Important: Remember to resend the invoice as either EHF or on Mail based on how it was completed (see the history)')
END;

---

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'smsToCustomer')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'equipment', N'smsToCustomer', N'Sms to customer', N'Sms to customer', N'Sms to customer')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'defaultSmsContents')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'layout', N'defaultSmsContents', N'Default sms contents', N'Default sms contents', N'Default sms contents')
END;
--

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'calendar' AND [Key] = 'today')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'calendar', N'today', N'Today', N'Today', N'Today')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'calendar' AND [Key] = 'month')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'calendar', N'month', N'Month', N'Month', N'Month')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'calendar' AND [Key] = 'week')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'calendar', N'week', N'Week', N'Week', N'Week')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'calendar' AND [Key] = 'day')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'calendar', N'day', N'Day', N'Day', N'Day')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'calendar' AND [Key] = 'wweek')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'calendar', N'wweek', N'wweek', N'Auke', N'wweek')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'timer' AND [Key] = 'dateCreated')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'timer', N'dateCreated', N'Date created', N'Dato opprettet', N'Date created', N'Date created')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'timer' AND [Key] = 'dateOfWork')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'timer', N'dateOfWork', N'Date of work', N'Dato arbeidet', N'Date of work', N'Date of work')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'hse' AND [Key] = 'notifyTo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'hse', N'notifyTo', N'Notify to', N'Notify to', N'Notify to', N'Notify to')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'products' AND [Key] = 'relatedVatCodes')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'products', N'relatedVatCodes', N'Related vat codes', N'Related vat codes', N'Related vat codes', N'Related vat codes')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'products' AND [Key] = 'updateVatCode')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'products', N'updateVatCode', N'Update VAT code', N'Oppdater MVA koder', N'Update VAT code', N'Update VAT code')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'products' AND [Key] = 'createVatCode')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'products', N'createVatCode', N'Create VAT code', N'Legg til MVA koder', N'Create VAT code', N'Create VAT code')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'notification' AND [Key] = 'sms')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'notification', N'sms', N'SMS', N'SMS', N'SMS', N'SMS')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'notification' AND [Key] = 'email')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'notification', N'email', N'Email', N'Email', N'Email', N'Email')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'notification' AND [Key] = 'smsAndEmail')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'notification', N'smsAndEmail', N'SMS & Email', N'SMS & Email', N'SMS & Email', N'SMS & Email')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'notification' AND [Key] = 'notifyBy')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'notification', N'notifyBy', N'Notify by', N'Notify by', N'Notify by', N'Notify by')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'notification' AND [Key] = 'mailSubject')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'notification', N'mailSubject', N'Mail subject', N'Mail subject', N'Mail subject', N'Mail subject')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'excludeFromResourcePlannerAndCalendar')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'excludeFromResourcePlannerAndCalendar', N'Exl. from R.pl. and calendar', N'Exl. from R.pl. and calendar', N'Exl. from R.pl. and calendar', N'Exl. from R.pl. and calendar')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integration' AND [Key] = 'roundingLineSaleAccount')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'integration', N'roundingLineSaleAccount', N'Rounding line sale account', N'Rounding line sale account', N'Rounding line sale account', N'Rounding line sale account')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'defaultServiceInterval')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'defaultServiceInterval', N'Default service interval', N'Default service interval', N'Default service interval', N'Default service interval')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'calendar' AND [Key] = 'resources')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'calendar', N'resources', N'Resources', N'Resources', N'Resources', N'Resources')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'boligmappa')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'layout', N'boligmappa', N'Boligmappa', N'Boligmappa', N'Boligmappa', N'Boligmappa')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'import' AND [Key] = 'importEquipments')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'import', N'importEquipments', N'Import equipments', N'Import equipments', N'Import equipments', N'Import equipments')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'adjust')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'adjust', N'Adjust', N'Adjust', N'Adjust', N'Adjust')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'receiveWarning')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'receiveWarning', N'Would you like to add {qty} pcs of {product} to stock?', N'Would you like to add {qty} pcs of {product} to stock?', N'Would you like to add {qty} pcs of {product} to stock?', N'Would you like to add {qty} pcs of {product} to stock?')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integration' AND [Key] = 'boligmappaProperty')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'integration', N'boligmappaProperty', N'Boligmappa property/building', N'Boligmappa property/building', N'Boligmappa property/building', N'Boligmappa property/building')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'uploadToBoligmappa')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'documents', N'uploadToBoligmappa', N'Upload to boligmappa', N'Upload to boligmappa', N'Upload to boligmappa', N'Upload to boligmappa')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'boligmappa' AND [Key] = 'chapter')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'boligmappa', N'chapter', N'Chapter', N'Chapter', N'Chapter', N'Chapter')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'boligmappa' AND [Key] = 'room')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'boligmappa', N'room', N'Room', N'Room', N'Room', N'Room')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'boligmappa' AND [Key] = 'showInHousingFolder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'boligmappa', N'showInHousingFolder', N'Show in housing folder', N'Show in housing folder', N'Show in housing folder', N'Show in housing folder')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'boligmappa' AND [Key] = 'fileAlreadyExists')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'boligmappa', N'fileAlreadyExists', N'File already exists in boligmappa', N'File already exists in boligmappa', N'File already exists in boligmappa', N'File already exists in boligmappa')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'rentalType' AND [Key] = 'recurringPayment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'rentalType', N'recurringPayment', N'Recurring payment', N'Recurring payment', N'Recurring payment', N'Recurring payment')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'rentalType' AND [Key] = 'preparation')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'rentalType', N'preparation', N'Preparation', N'Preparation', N'Preparation', N'Preparation')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'rentalType' AND [Key] = 'shipping')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'rentalType', N'shipping', N'Shipping', N'Shipping', N'Shipping', N'Shipping')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'rentalType' AND [Key] = 'others')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'rentalType', N'others', N'Others', N'Others', N'Others', N'Others')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'boligmappa' AND [Key] = 'searchProperty')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'boligmappa', N'searchProperty', N'Search property', N'Search property', N'Search property', N'Search property')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'boligmappa' AND [Key] = 'street')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'boligmappa', N'street', N'Street', N'Street', N'Street', N'Street')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'boligmappa' AND [Key] = 'address')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'boligmappa', N'address', N'Address', N'Address', N'Address', N'Address')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'boligmappa' AND [Key] = 'housingDirectoryNumber')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'boligmappa', N'housingDirectoryNumber', N'Housing directory number', N'Housing directory number', N'Housing directory number', N'Housing directory number')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'boligmappa' AND [Key] = 'usageUnit')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'boligmappa', N'usageUnit', N'Usage unit', N'Usage unit', N'Usage unit', N'Usage unit')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'boligmappa' AND [Key] = 'licenceHolder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'boligmappa', N'licenceHolder', N'Licence holder', N'Licence holder', N'Licence holder', N'Licence holder')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'boligmappa' AND [Key] = 'connect')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'boligmappa', N'connect', N'Connect', N'Connect', N'Connect', N'Connect')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'boligmappa' AND [Key] = 'connect')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'boligmappa', N'connect', N'Connect', N'Connect', N'Connect', N'Connect')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'boligmappa' AND [Key] = 'connectedSuccessfully')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'boligmappa', N'connectedSuccessfully', N'Connected successfully', N'Connected successfully', N'Connected successfully', N'Connected successfully')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'boligmappa' AND [Key] = 'connectionFailed')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'boligmappa', N'connectionFailed', N'Connection failed', N'Connection failed', N'Connection failed', N'Connection failed')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'updateCustomTile')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'settings', N'updateCustomTile', N'Update custom tile', N'Update custom tile', N'Update custom tile', N'Update custom tile')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'createCustomTile')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'settings', N'createCustomTile', N'Create custom tile', N'Create custom tile', N'Create custom tile', N'Create custom tile')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'contactPhone')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customer', N'contactPhone', N'Contact phone', N'Contact phone', N'Contact phone', N'Contact phone')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'excludedFromInvoiceOnly')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'excludedFromInvoiceOnly', N'Excluded from invoice only', N'Excluded from invoice only', N'Excluded from invoice only', N'Excluded from invoice only')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customTiles' AND [Key] = 'showInPWA')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customTiles', N'showInPWA', N'Show in PWA', N'Show in PWA', N'Show in PWA', N'Show in PWA')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customTiles' AND [Key] = 'showInMainMenu')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customTiles', N'showInMainMenu', N'Show in mainmenu', N'Show in mainmenu', N'Show in mainmenu', N'Show in mainmenu')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customTiles' AND [Key] = 'showInsideHseSubMenu')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customTiles', N'showInsideHseSubMenu', N'Show inside HSE menu', N'Show inside HSE menu', N'Show inside HSE menu', N'Show inside HSE menu')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'dashboardWidget' AND [Key] = 'manageChartBars')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'dashboardWidget', N'manageChartBars', N'Manage chart bars', N'Manage chart bars', N'Manage chart bars', N'Manage chart bars')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'excludedFromInvoice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'excludedFromInvoice', N'Excluded from invoice', N'Excluded from invoice', N'Excluded from invoice', N'Excluded from invoice')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'notExcludedFromInvoice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'notExcludedFromInvoice', N'Not excluded from invoice', N'Not excluded from invoice', N'Not excluded from invoice', N'Not excluded from invoice')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'drainfill' AND [Key] = 'drainProduct')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'drainfill', N'drainProduct', N'Drain product', N'Drain product', N'Drain product', N'Drain product')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'drainfill' AND [Key] = 'fillProduct')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'drainfill', N'fillProduct', N'Fill product', N'Fill product', N'Fill product', N'Fill product')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'drainfill' AND [Key] = 'drainFillType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'drainfill', N'drainFillType', N'Drain/Fill type', N'Drain/Fill type', N'Drain/Fill type', N'Drain/Fill type')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'timezone')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'timezone', N'Timezone', N'Timezone', N'Timezone', N'Timezone')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'isDeviation')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'isDeviation', N'Is deviation', N'Is deviation', N'Is deviation', N'Is deviation')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'hse' AND [Key] = 'updateEventType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'hse', N'updateEventType', N'Update event type', N'Update event type', N'Update event type', N'Update event type')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'hse' AND [Key] = 'createEventType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'hse', N'createEventType', N'Create event type', N'Create event type', N'Create event type', N'Create event type')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'vismaSign')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'layout', N'vismaSign', N'Visma Sign', N'Visma Sign', N'Visma Sign', N'Visma Sign')
    END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'setCurrentUserAsResponsible')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'setCurrentUserAsResponsible', N'Set logged in user as responsible', N'Set logged in user as responsible', N'Set logged in user as responsible', N'Set logged in user as responsible')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'signInSpecifiedOrder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'documents', N'signInSpecifiedOrder', N'Signature in specified order', N'Signature in specified order', N'Signature in specified order', N'Signature in specified order')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'signeeShouldReadDocument')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'documents', N'signeeShouldReadDocument', N'Signee should read document', N'Signee should read document', N'Signee should read document', N'Signee should read document')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'strongAuthentication')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'documents', N'strongAuthentication', N'Strong authentication', N'Strong authentication', N'Strong authentication', N'Strong authentication')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'withoutStrongAuthentication')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'documents', N'withoutStrongAuthentication', N'Without strong authentication', N'Without strong authentication', N'Without strong authentication', N'Without strong authentication')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'signatureType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'documents', N'signatureType', N'Signature type', N'Signature type', N'Signature type', N'Signature type')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'chooseCreditType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'chooseCreditType', N'Choose credit type', N'Choose credit type', N'Choose credit type', N'Choose credit type')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'fullCredit')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'fullCredit', N'Full credit', N'Full credit', N'Full credit', N'Full credit')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'fullCreditInfo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'fullCreditInfo', N'Credit all invoice items', N'Credit all invoice items', N'Credit all invoice items', N'Credit all invoice items')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'partialCredit')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'partialCredit', N'Partial Credit', N'Partial Credit', N'Partial Credit', N'Partial Credit')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'partialCreditInfo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'partialCreditInfo', N'Select and credit invoice items', N'Select and credit invoice items', N'Select and credit invoice items', N'Select and credit invoice items')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integrations' AND [Key] = 'businessId')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'integrations', N'businessId', N'Business Id', N'Business Id', N'Business Id', N'Business Id')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integrations' AND [Key] = 'requestAccess')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'integrations', N'requestAccess', N'Request access', N'Request access', N'Request access', N'Request access')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integrations' AND [Key] = 'isAuthorized')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'integrations', N'isAuthorized', N'Is authorized', N'Is authorized', N'Is authorized', N'Is authorized')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integrations' AND [Key] = 'requestedOn')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'integrations', N'requestedOn', N'Requested on', N'Requested on', N'Requested on', N'Requested on')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integrations' AND [Key] = 'authorizedOn')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'integrations', N'authorizedOn', N'Authorized on', N'Authorized on', N'Authorized on', N'Authorized on')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integrations' AND [Key] = 'canceledOn')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'integrations', N'canceledOn', N'Canceled on', N'Canceled on', N'Canceled on', N'Canceled on')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'hoursFilled')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'hoursFilled', N'Hours filled', N'Hours filled', N'Hours filled', N'Hours filled')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'smsToOrdersCustomerContact')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'smsToOrdersCustomerContact', N'Sms for order''s customer contact', N'Sms for order''s customer contact', N'Sms for order''s customer contact', N'Sms for order''s customer contact')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'dashboardWidget' AND [Key] = 'totalOfferValueCreatedThisMonth')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'dashboardWidget', N'totalOfferValueCreatedThisMonth', N'Total offer value created this month', N'Total offer value created this month', N'Total offer value created this month', N'Total offer value created this month')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'dashboardWidget' AND [Key] = 'totalOfferValueCreatedThisYear')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'dashboardWidget', N'totalOfferValueCreatedThisYear', N'Total offer value created this year', N'Total offer value created this year', N'Total offer value created this year', N'Total offer value created this year')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'products' AND [Key] = 'importAndAdjustStock')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'products', N'importAndAdjustStock', N'Import & adjust stock', N'Import & adjust stock', N'Import & adjust stock', N'Import & adjust stock')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'continue')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'continue', N'Continue', N'Continue', N'Continue', N'Continue')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'products' AND [Key] = 'notSyncedWith')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'products', N'notSyncedWith', N'Not synced with', N'Not synced with', N'Not synced with', N'Not synced with')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'lock')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'lock', N'Lock', N'Lock', N'Lock', N'Lock')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'manageAccess')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'documents', N'manageAccess', N'Manage access', N'Manage access', N'Manage access', N'Manage access')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'allowToReadOnly')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'documents', N'allowToReadOnly', N'Allow to read only', N'Allow to read only', N'Allow to read only', N'Allow to read only')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'allowToWrite')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'documents', N'allowToWrite', N'Allow to write', N'Allow to write', N'Allow to write', N'Allow to write')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'removeSharing')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'documents', N'removeSharing', N'Remove sharing', N'Remove sharing', N'Remove sharing', N'Remove sharing')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'people')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'people', N'People', N'People', N'People', N'People')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'groups')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'groups', N'Groups', N'Groups', N'Groups', N'Groups')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'links')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'links', N'Links', N'Links', N'Links', N'Links')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'peopleYouSpecifiedCanEdit')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'documents', N'peopleYouSpecifiedCanEdit', N'People you specified can edit', N'People you specified can edit', N'People you specified can edit', N'People you specified can edit')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'peopleYouSpecifiedCanView')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'documents', N'peopleYouSpecifiedCanView', N'People you specified can view', N'People you specified can view', N'People you specified can view', N'People you specified can view')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'peopleInOrganizationWithTheLinkCanEdit')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'documents', N'peopleInOrganizationWithTheLinkCanEdit', N'People in organization with the link can edit', N'People in organization with the link can edit', N'People in organization with the link can edit', N'People in organization with the link can edit')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'peopleInOrganizationWithTheLinkCaView')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'documents', N'peopleInOrganizationWithTheLinkCaView', N'People in organization with the link can view', N'People in organization with the link can view', N'People in organization with the link can view', N'People in organization with the link can view')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'orderlinesLockConfirmation')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'orderlinesLockConfirmation', N'Are you sure you want to lock the selected order lines? Once locked, they cannot be unlocked again.', N'Are you sure you want to lock the selected order lines? Once locked, they cannot be unlocked again.', N'Are you sure you want to lock the selected order lines? Once locked, they cannot be unlocked again.', N'Are you sure you want to lock the selected order lines? Once locked, they cannot be unlocked again.')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'checkIn')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'documents', N'checkIn', N'Check in', N'Check in', N'Check in', N'Check in')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'checkOut')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'documents', N'checkOut', N'Check out', N'Check out', N'Check out', N'Check out')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'customerUpdatedWouldYouLikeToUpdateSettingsAsWell')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'customerUpdatedWouldYouLikeToUpdateSettingsAsWell', N'Customer was changed, Would you like to update the settings (Earning/Discount) based on the newly selected customer?', N'Customer was changed, Would you like to update the settings (Earning/Discount) based on the newly selected customer?', N'Customer was changed, Would you like to update the settings (Earning/Discount) based on the newly selected customer?', N'Customer was changed, Would you like to update the settings (Earning/Discount) based on the newly selected customer?')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'areYouSureYouWantToRecalculateVat')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'areYouSureYouWantToRecalculateVat', N'Are you sure you want to re-calculate vat', N'Are you sure you want to re-calculate vat', N'Are you sure you want to re-calculate vat', N'Are you sure you want to re-calculate vat')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'recalculateVat')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'recalculateVat', N'Recalculate vat', N'Recalculate vat', N'Recalculate vat', N'Recalculate vat')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'folder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'documents', N'folder', N'Folder', N'Folder', N'Folder', N'Folder')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'link')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'documents', N'link', N'Link', N'Link', N'Link', N'Link')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'createLink')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'documents', N'createLink', N'Create link', N'Create link', N'Create link', N'Create link')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'totalSaleThisYear')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customer', N'totalSaleThisYear', N'Total sale this year', N'Total sale this year', N'Total sale this year', N'Total sale this year')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'totalSaleLastYear')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customer', N'totalSaleLastYear', N'Total sale last year', N'Total sale last year', N'Total sale last year', N'Total sale last year')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'doOutlookEventSync')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'admin', N'doOutlookEventSync', N'Do outlook event sync', N'Do outlook event sync', N'Do outlook event sync', N'Do outlook event sync')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'addNameEmailOrGroup')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'documents', N'addNameEmailOrGroup', N'Add a name, group or email', N'Add a name, group or email', N'Add a name, group or email', N'Add a name, group or email')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'addMessage')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'documents', N'addMessage', N'Add a message', N'Add a message', N'Add a message', N'Add a message')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'read')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'read', N'Read', N'Read', N'Read', N'Read')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'write')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'write', N'Write', N'Write', N'Write', N'Write')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'permissions' AND [Key] = 'viewOthers')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'permissions', N'viewOthers', N'Allow to view others', N'Allow to view others', N'Allow to view others', N'Allow to view others')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'permissions' AND [Key] = 'writeOthers')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'permissions', N'writeOthers', N'Allow to add/edit others', N'Allow to add/edit others', N'Allow to add/edit others', N'Allow to add/edit others')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'editLink')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'documents', N'editLink', N'Edit link', N'Edit link', N'Edit link', N'Edit link')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'renameFolder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'documents', N'renameFolder', N'Rename folder', N'Rename folder', N'Rename folder', N'Rename folder')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'sourceFolder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'documents', N'sourceFolder', N'Source folder', N'Source folder', N'Source folder', N'Source folder')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'targetFolder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'documents', N'targetFolder', N'Target folder', N'Target folder', N'Target folder', N'Target folder')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'selectTargetFolder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'documents', N'selectTargetFolder', N'Select target folder', N'Select target folder', N'Select target folder', N'Select target folder')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'selectSourceFolder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'documents', N'selectSourceFolder', N'Select source folder', N'Select source folder', N'Select source folder', N'Select source folder')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'failed')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'failed', N'Failed', N'Failed', N'Failed', N'Failed')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'partiallyCompleted')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'partiallyCompleted', N'Partially completed', N'Partially completed', N'Partially completed', N'Partially completed')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'bgJob' AND [Key] = 'bulkDocsMetaUpdate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'bgJob', N'bulkDocsMetaUpdate', N'Bulk documents meta update', N'Bulk documents meta update', N'Bulk documents meta update', N'Bulk documents meta update')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'bgJob' AND [Key] = 'bulkDocsHeaderFooterUpdate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'bgJob', N'bulkDocsHeaderFooterUpdate', N'Bulk documents header/footer update', N'Bulk documents header/footer update', N'Bulk documents header/footer update', N'Bulk documents header/footer update')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'bgJob' AND [Key] = 'syncSharepointFolderDocs')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'bgJob', N'syncSharepointFolderDocs', N'Sync sharepoint folders documents', N'Sync sharepoint folders documents', N'Sync sharepoint folders documents', N'Sync sharepoint folders documents')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'bgJob' AND [Key] = 'expenseReportShare')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'bgJob', N'expenseReportShare', N'Expense report share', N'Expense report share', N'Expense report share', N'Expense report share')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'schedule')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'schedule', N'Schedule', N'Schedule', N'Schedule', N'Schedule')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'tickets' AND [Key] = 'cc')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'tickets', N'cc', N'Cc', N'Cc', N'Cc', N'Cc')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'tickets' AND [Key] = 'bcc')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'tickets', N'bcc', N'Bcc', N'Bcc', N'Bcc', N'Bcc')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'totalCount')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'totalCount', N'Total count', N'Total count', N'Total count', N'Total count')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'adminComments')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'adminComments', N'Admin comments', N'Admin comments', N'Admin comments', N'Admin comments')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'template' AND [Key] = 'updateFirstPageTemplate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'template', N'updateFirstPageTemplate', N'Update first page template', N'Update first page template', N'Update first page template', N'Update first page template')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'template' AND [Key] = 'createFirstPageTemplate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'template', N'createFirstPageTemplate', N'Create first page template', N'Create first page template', N'Create first page template', N'Create first page template')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'template' AND [Key] = 'firstPageTemplate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'template', N'firstPageTemplate', N'First page template', N'First page template', N'First page template', N'First page template')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'bgJob' AND [Key] = 'reRun')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'bgJob', N'reRun', N'Re-run', N'Re-run', N'Re-run', N'Re-run')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'smtp2GoStatus' AND [Key] = 'delivered')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'smtp2GoStatus', N'delivered', N'Delivered', N'Delivered', N'Delivered', N'Delivered')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'smtp2GoStatus' AND [Key] = 'spam')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'smtp2GoStatus', N'spam', N'Spam', N'Spam', N'Spam', N'Spam')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'smtp2GoStatus' AND [Key] = 'bounced')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'smtp2GoStatus', N'bounced', N'Bounced', N'Bounced', N'Bounced', N'Bounced')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'smtp2GoStatus' AND [Key] = 'opened')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'smtp2GoStatus', N'opened', N'Opened', N'Opened', N'Opened', N'Opened')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'smtp2GoStatus' AND [Key] = 'processed')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'smtp2GoStatus', N'processed', N'Processed', N'Processed', N'Processed', N'Processed')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'smtp2GoStatus' AND [Key] = 'clicked')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'smtp2GoStatus', N'clicked', N'Clicked', N'Clicked', N'Clicked', N'Clicked')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'smtp2GoStatus' AND [Key] = 'rejected')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'smtp2GoStatus', N'rejected', N'Rejected', N'Rejected', N'Rejected', N'Rejected')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'reRunJobConfirmation')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'reRunJobConfirmation', N'Are you sure, you want to re-run this job?', N'Are you sure, you want to re-run this job?', N'Are you sure, you want to re-run this job?', N'Are you sure, you want to re-run this job?')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offer' AND [Key] = 'contactMeOfferResponse')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'offer', N'contactMeOfferResponse', N'Thank you! We will reach out to you soon.', N'Thank you! We will reach out to you soon.', N'Thank you! We will reach out to you soon.', N'Thank you! We will reach out to you soon.')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offer' AND [Key] = 'contactMe')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'offer', N'contactMe', N'Contact me', N'Kontakt meg', N'Contact me', N'Contact me')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offer' AND [Key] = 'sendingResponse')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'offer', N'sendingResponse', N'Sending response', N'Sending response', N'Sending response', N'Sending response')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'products' AND [Key] = 'additionalRateTaxes')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'products', N'additionalRateTaxes', N'Additional rate taxes', N'Tilleggsavgift', N'Additional rate taxes', N'Additional rate taxes')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'updateTaskType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'settings', N'updateTaskType', N'Update task type', N'Update task type', N'Update task type', N'Update task type')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'createTaskType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'settings', N'createTaskType', N'Create task type', N'Create task type', N'Create task type', N'Create task type')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'canDownloadAsOrderDetailReport')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'reports', N'canDownloadAsOrderDetailReport', N'Can download as order detail report', N'Can download as order detail report', N'Can download as order detail report', N'Can download as order detail report')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'detailReport')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'reports', N'detailReport', N'Detail report', N'Detail report', N'Detail report', N'Detail report')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'orderItemInvoicedFrom')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'orderItemInvoicedFrom', N'Order item invoiced from', N'Order item invoiced from', N'Order item invoiced from', N'Order item invoiced from')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'orderItemInvoicedTo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'orderItemInvoicedTo', N'Order item invoiced to', N'Order item invoiced to', N'Order item invoiced to', N'Order item invoiced to')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'trackingDeviceDetails')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'trackingDeviceDetails', N'Tracking device details', N'Tracking device details', N'Tracking device details', N'Tracking device details')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'trackingDeviceId')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'trackingDeviceId', N'Device Id', N'Device Id', N'Device Id', N'Device Id')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'trackingRefreshLocation')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'trackingRefreshLocation', N'Refresh location', N'Refresh location', N'Refresh location', N'Refresh location')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'trackingRingDevice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'trackingRingDevice', N'Ring device', N'Ring device', N'Ring device', N'Ring device')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'trackingRestart')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'trackingRestart', N'Restart', N'Restart', N'Restart', N'Restart')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'trackingPowerOff')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'trackingPowerOff', N'Power off', N'Power off', N'Power off', N'Power off')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'trackingGoToMarker')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'trackingGoToMarker', N'Go to marker', N'Go to marker', N'Go to marker', N'Go to marker')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'trackingSOSNumber')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'trackingSOSNumber', N'SOS number', N'SOS number', N'SOS number', N'SOS number')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'trackingDeviceOnline')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'trackingDeviceOnline', N'Online', N'Online', N'Online', N'Online')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'trackingDeviceOffline')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'trackingDeviceOffline', N'Offline', N'Offline', N'Offline', N'Offline')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'trackingLatitude')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'trackingLatitude', N'Latitude', N'Latitude', N'Latitude', N'Latitude')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'trackingLongitude')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'trackingLongitude', N'Longitude', N'Longitude', N'Longitude', N'Longitude')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'trackingBattery')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'trackingBattery', N'Battery', N'Battery', N'Battery', N'Battery')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'trackingAccuracy')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'trackingAccuracy', N'Accuracy', N'Accuracy', N'Accuracy', N'Accuracy')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'trackingTimestamp')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'trackingTimestamp', N'Timestamp', N'Timestamp', N'Timestamp', N'Timestamp')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'trackingSOS')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'trackingSOS', N'SOS', N'SOS', N'SOS', N'SOS')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'trackingDateTriggered')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'trackingDateTriggered', N'Date Triggered', N'Date Triggered', N'Date Triggered', N'Date Triggered')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'trackingDeviceStatus')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'trackingDeviceStatus', N'Device status', N'Device status', N'Device status', N'Device status')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'trackingServerStatus')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'trackingServerStatus', N'Server status', N'Server status', N'Server status', N'Server status')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'trackingDeviceType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'trackingDeviceType', N'Device type', N'Device type', N'Device type', N'Device type')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'updateOrderDateFromScheduledDates')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'updateOrderDateFromScheduledDates', N'Update order date from scheduled dates', N'Update order date from scheduled dates', N'Update order date from scheduled dates', N'Update order date from scheduled dates')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'trackerDashboard')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'trackerDashboard', N'Tracker Dashboard', N'Tracker Dashboard', N'Tracker Dashboard', N'Tracker Dashboard')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'trackingCloseSOS')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'trackingCloseSOS', N'Close SOS', N'Close SOS', N'Close SOS', N'Close SOS')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'trackingRefreshTrackers')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'trackingRefreshTrackers', N'Refresh trackers', N'Refresh trackers', N'Refresh trackers', N'Refresh trackers')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'copyOffers')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'copyOffers', N'Copy offer(s)', N'Copy offer(s)', N'Copy offer(s)', N'Copy offer(s)')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'trackingNearbyEmployees')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'trackingNearbyEmployees', N'Nearby employees', N'Nearby employees', N'Nearby employees', N'Nearby employees')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'trackingViewRecord')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'trackingViewRecord', N'View record', N'View record', N'View record', N'View record')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'trackingCloseSOS')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'trackingCloseSOS', N'Close SOS', N'Close SOS', N'Close SOS', N'Close SOS')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'trackingSendSMS')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'trackingSendSMS', N'Send SMS', N'Send SMS', N'Send SMS', N'Send SMS')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'trackingCall')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'trackingCall', N'Call', N'Call', N'Call', N'Call')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'task' AND [Key] = 'forInternalEquipment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'task', N'forInternalEquipment', N'Task for internal equipment', N'Task for internal equipment', N'Task for internal equipment', N'Task for internal equipment')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'checklist' AND [Key] = 'selectN_NoOfProducts')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'checklist', N'selectN_NoOfProducts', N'You can select upto {number} products!', N'You can select upto {number} products!', N'You can select upto {number} products!', N'You can select upto {number} products!')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'meetingType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'lead', N'meetingType', N'Meeting type', N'Meeting type', N'Meeting type', N'Meeting type')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'meetingStatus')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'lead', N'meetingStatus', N'Meeting status', N'Meeting status', N'Meeting status', N'Meeting status')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'havingWithPastIncompleteAppointment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'lead', N'havingWithPastIncompleteAppointment', N'Show with only past appointments', N'Vis kun tidligere avtaler', N'Show with only past appointments', N'Show with only past appointments')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'typeSomethingToSearch')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'common', N'typeSomethingToSearch', N'Type something to search', N'Skriv noe for å søke', N'Type something to search', N'Type something to search')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'appointment' AND [Key] = 'removeMeFromAppointment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'appointment', N'removeMeFromAppointment', N'Remove me from appointment', N'Remove me from appointment', N'Remove me from appointment', N'Remove me from appointment')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'updateOfferStatus')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'layout', N'updateOfferStatus', N'Update offer status', N'Update offer status', N'Update offer status', N'Update offer status')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'addOfferStatus')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'layout', N'addOfferStatus', N'Create offer status', N'Create offer status', N'Create offer status', N'Create offer status')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'timer' AND [Key] = 'deliveredMsg')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'timer', N'deliveredMsg', N'Delivered Successfully', N'Levering ok', N'Delivered Successfully', N'Delivered Successfully')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'appointment' AND [Key] = 'name')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'appointment', N'name', N'Name', N'Navn', N'Name', N'Name')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'rental' AND [Key] = 'noOfDaysVariesPerRow')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'rental', N'noOfDaysVariesPerRow', N'Number of days varies per row', N'Number of days varies per row', N'Number of days varies per row', N'Number of days varies per row')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'templatesCopyingMsg')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'documents', N'templatesCopyingMsg', N'Copy process started. Items will be reflected once it is completed', N'Copy process started. Items will be reflected once it is completed', N'Copy process started. Items will be reflected once it is completed', N'Copy process started. Items will be reflected once it is completed')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offerStatus' AND [Key] = 'draft')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'offerStatus', N'draft', N'Draft', N'Utkast', N'Draft', N'Draft')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offerStatus' AND [Key] = 'new')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'offerStatus', N'new', N'New', N'Ny', N'New', N'New')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offerStatus' AND [Key] = 'sent')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'offerStatus', N'sent', N'Sent', N'Sendt', N'Sent', N'Sent')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offerStatus' AND [Key] = 'accepted')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'offerStatus', N'accepted', N'Accepted', N'Akseptert', N'Accepted', N'Accepted')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offerStatus' AND [Key] = 'declined')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'offerStatus', N'declined', N'Declined', N'Avvist', N'Declined', N'Declined')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offerStatus' AND [Key] = 'contactMe')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'offerStatus', N'contactMe', N'Contact me', N'Kontakt meg', N'Contact me', N'Contact me')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'paidOn')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'invoice', N'paidOn', N'Paid on', N'Betalt på', N'Paid on', N'Paid on')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'isPaid')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'invoice', N'isPaid', N'Is paid', N'Er betalt', N'Is paid', N'Is paid')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offer' AND [Key] = 'copyToAnotherOffer')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'offer', N'copyToAnotherOffer', N'Copy to another offer', N'Copy to another offer', N'Copy to another offer', N'Copy to another offer')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offer' AND [Key] = 'moveToAnotherOffer')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'offer', N'moveToAnotherOffer', N'Move to another offer', N'Move to another offer', N'Move to another offer', N'Move to another offer')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offer' AND [Key] = 'selectOfferToMove')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'offer', N'selectOfferToMove', N'Select offer to move', N'Select offer to move', N'Select offer to move', N'Select offer to move')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offer' AND [Key] = 'selectOfferToCopy')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'offer', N'selectOfferToCopy', N'Select offer to copy', N'Select offer to copy', N'Select offer to copy', N'Select offer to copy')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'selectOffers')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'common', N'selectOffers', N'Select offers', N'Select offers', N'Select offers', N'Select offers')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orderStatus' AND [Key] = 'restrictInvoiceCreation')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'orderStatus', N'restrictInvoiceCreation', N'Restrict invoice creation', N'Restrict invoice creation', N'Restrict invoice creation', N'Restrict invoice creation')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'tripletex' AND [Key] = 'syncApprovedHoursToTripletex')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'tripletex', N'syncApprovedHoursToTripletex', N'Sync approved hours to tripletex', N'Sync approved hours to tripletex', N'Sync approved hours to tripletex', N'Sync approved hours to tripletex')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'warehouse' AND [Key] = 'createSupplierOrder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'warehouse', N'createSupplierOrder', N'Create supplier order', N'Create supplier order', N'Create supplier order', N'Create supplier order')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'warehouse' AND [Key] = 'nozone')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'warehouse', N'nozone', N'No zone', N'No zone', N'No zone', N'No zone')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'autoAddToOffer')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'common', N'autoAddToOffer', N'Auto add to offer', N'Auto add to offer', N'Auto add to offer', N'Auto add to offer')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'dashboard' AND [Key] = 'liveCurrencyExchangeRate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'dashboard', N'liveCurrencyExchangeRate', N'Live currency exch. rates', N'Live currency exch. rates', N'Live currency exch. rates', N'Live currency exch. rates')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'liveExchangeRate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'common', N'liveExchangeRate', N'Live exch. rates', N'Live exch. rates', N'Live exch. rates', N'Live exch. rates')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offer' AND [Key] = 'offerConfirmation')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'offer', N'offerConfirmation', N'Offer confirmation', N'Offer confirmation', N'Offer confirmation', N'Offer confirmation')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offer' AND [Key] = 'noOfOffers')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'offer', N'noOfOffers', N'No. of offers', N'No. of offers', N'No. of offers', N'No. of offers')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offer' AND [Key] = 'offerConfirmationWithZoneTotal')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'offer', N'offerConfirmationWithZoneTotal', N'Offer confirmation w/zone totals', N'Offer confirmation w/zone totals', N'Offer confirmation w/zone totals', N'Offer confirmation w/zone totals')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'orderConfirmationWithZoneTotal')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'order', N'orderConfirmationWithZoneTotal', N'Order confirmation w/zone totals', N'Order confirmation w/zone totals', N'Order confirmation w/zone totals', N'Order confirmation w/zone totals')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'project' AND [Key] = 'projectConfirmationWithZoneTotal')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'project', N'projectConfirmationWithZoneTotal', N'Project confirmation w/zone totals', N'Project confirmation w/zone totals', N'Project confirmation w/zone totals', N'Project confirmation w/zone totals')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'production' AND [Key] = 'moduleLayout')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'production', N'moduleLayout', N'Production module layout', N'Production module layout', N'Production module layout', N'Production module layout')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'production' AND [Key] = 'scan_element')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'production', N'scan_element', N'Skann element', N'Skann element', N'Skann element', N'Skann element')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'production' AND [Key] = 'logged_on_project')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'production', N'logged_on_project', N'Logged on project', N'Logget på prosjekt', N'Logget på prosjekt', N'Logget på prosjekt')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'production' AND [Key] = 'to_project_list')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'production', N'to_project_list', N'To project list', N'Til prosjektliste', N'Til prosjektliste', N'Til prosjektliste')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'production' AND [Key] = 'select_project')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'production', N'select_project', N'Select Project', N'Select Project', N'Select Project', N'Select Project')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'production' AND [Key] = 'production')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'production', N'production', N'Production', N'Produksjon', N'Produksjon', N'Produksjon')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ccsheet' AND [Key] = 'includeZeroStockProducts')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'ccsheet', N'includeZeroStockProducts', N'Include Stock Item products having default location with 0 stock quantity', N'Inkluder lagervarer med standard lokasjon og 0 i beholdning', N'Include Stock Item products having default location with 0 stock quantity', N'Include Stock Item products having default location with 0 stock quantity')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'totalSaleExclVat')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'invoice', N'totalSaleExclVat', N'Total sale excl. vat', N'Totalt salg ekskl. mva', N'Total sale excl. vat', N'Total sale excl. vat')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'production' AND [Key] = 'no_raw_materials')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'production', N'no_raw_materials', N'No raw materials', N'No raw materials', N'No raw materials', N'No raw materials')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'sms' AND [Key] = 'historyOfCustomerPhoneNumber')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'sms', N'historyOfCustomerPhoneNumber', N'History of customer phone number', N'History of customer phone number', N'History of customer phone number', N'History of customer phone number')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orderOverview' AND [Key] = 'asPerSettingAllNewLinesWillExcluded')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'orderOverview', N'asPerSettingAllNewLinesWillExcluded', N'As per the setting all new lines will be excluded!', N'As per the setting all new lines will be excluded!', N'As per the setting all new lines will be excluded!', N'As per the setting all new lines will be excluded!')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orderOverview' AND [Key] = 'asPerSettingSalesPriceAlwaysSameAsCostPrice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'orderOverview', N'asPerSettingSalesPriceAlwaysSameAsCostPrice', N'As per settings, the sales price is always the same as the cost price', N'As per settings, the sales price is always the same as the cost price', N'As per settings, the sales price is always the same as the cost price', N'As per settings, the sales price is always the same as the cost price')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orderOverview' AND [Key] = 'includeSelectedEndExcludeOthers')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'orderOverview', N'includeSelectedEndExcludeOthers', N'Include selected and exclude others', N'Include selected and exclude others', N'Include selected and exclude others', N'Include selected and exclude others')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orderOverview' AND [Key] = 'setCostPriceToSalesPriceAutomatically')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'orderOverview', N'setCostPriceToSalesPriceAutomatically', N'Set cost price to sales price automatically', N'Set cost price to sales price automatically', N'Set cost price to sales price automatically', N'Set cost price to sales price automatically')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orderOverview' AND [Key] = 'dontSetCostPriceToSalesPriceAutomatically')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'orderOverview', N'dontSetCostPriceToSalesPriceAutomatically', N'Don''t set cost price to sales price automatically', N'Don''t set cost price to sales price automatically', N'Don''t set cost price to sales price automatically', N'Don''t set cost price to sales price automatically')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'report' AND [Key] = 'locationsWithNoStock')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'report', N'locationsWithNoStock', N'Locations with no stock', N'Lokasjoner uten beholdning', N'Locations with no stock', N'Locations with no stock')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'havingSupplierInvoicesOnly')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'order', N'havingSupplierInvoicesOnly', N'Having supplier invoices only', N'Having supplier invoices only', N'Having supplier invoices only', N'Having supplier invoices only')
END;

-- made a mistake on case sensitivity
IF EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'deliveryterm')
BEGIN
    Delete from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'deliveryterm'
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'deliveryTerm')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'order', N'deliveryTerm', N'Delivery term', N'Leveringsbetingelser', N'Delivery term', N'Delivery term')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'simplifiedDescriptionAndTaskPerformed')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'order', N'simplifiedDescriptionAndTaskPerformed', N'Simplified description/task performed', N'Simplified description/task performed', N'Simplified description/task performed', N'Simplified description/task performed')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'viewMap')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'equipment', N'viewMap', N'View map', N'View map', N'View map', N'View map')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'accept')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'equipment', N'accept', N'Accept', N'Accept', N'Accept', N'Accept')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'letMeAttend')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'equipment', N'letMeAttend', N'Let me attend', N'Let me attend', N'Let me attend', N'Let me attend')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'assignto')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'equipment', N'assignto', N'Assign to', N'Assign to', N'Assign to', N'Assign to')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'assign')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'equipment', N'assign', N'Assign', N'Assign', N'Assign', N'Assign')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'productCost')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'order', N'productCost', N'Product cost', N'Product cost', N'Product cost', N'Product cost')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'hourCost')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'order', N'hourCost', N'Hour cost', N'Hour cost', N'Hour cost', N'Hour cost')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'whenInvoicingSetOrderStatusAsInvoiced')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'order', N'whenInvoicingSetOrderStatusAsInvoiced', N'Can set order to Invoiced', N'Can set order to Invoiced', N'Can set order to Invoiced', N'Can set order to Invoiced')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'withoutOrderOnly')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'inspection', N'withoutOrderOnly', N'Without order only', N'Without order only', N'Without order only', N'Without order only')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'relateToOrder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'inspection', N'relateToOrder', N'Relate to order', N'Relate to order', N'Relate to order', N'Relate to order')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'someInspectionsAlreadyRelatedToOrderWarning')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'inspection', N'someInspectionsAlreadyRelatedToOrderWarning', N'At least one inspection is already related to an order. It will be related to new order', N'Ordre er allerede valgt for minst en inspeksjon. Den vil bli flyttet til ny ordre.', N'At least one inspection is already related to an order. It will be related to new order', N'At least one inspection is already related to an order. It will be related to new order')
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'warehouseSettings')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'product', N'warehouseSettings', N'Warehouse settings', N'Warehouse settings', N'Warehouse settings', N'Warehouse settings')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'importDefaultLocations')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'product', N'importDefaultLocations', N'Import default locations', N'Import default locations', N'Import default locations', N'Import default locations')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'exportDefaultLocations')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'product', N'exportDefaultLocations', N'Export default locations', N'Export default locations', N'Export default locations', N'Export default locations')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'activeOnly')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'product', N'activeOnly', N'Active only', N'Active only', N'Active only', N'Active only')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'onlyProductsWithoutDefaultLocation')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'product', N'onlyProductsWithoutDefaultLocation', N'Only products without default location', N'Only products without default location', N'Only products without default location', N'Only products without default location')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'production' AND [Key] = 'previous')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'production', N'previous', N'Previous', N'Previous', N'Previous', N'Previous')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'production' AND [Key] = 'next')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'production', N'next', N'Next', N'Next', N'Next', N'Next')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'production' AND [Key] = 'complete')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'production', N'complete', N'Complete', N'Complete', N'Complete', N'Complete')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'production' AND [Key] = 'product_completed')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'production', N'product_completed', N'Product completed', N'Product completed', N'Product completed', N'Product completed')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'sameSerialNumberExisitsOnAnotherEquipment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'equipment', N'sameSerialNumberExisitsOnAnotherEquipment', N'Same serial number already exists on another', N'Same serial number already exists on another', N'Same serial number already exists on another', N'Same serial number already exists on another')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'usage')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'common', N'usage', N'Usage', N'Usage', N'Usage', N'Usage')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'production' AND [Key] = 'elements')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'production', N'elements', N'Elements', N'Elements', N'Elements', N'Elements')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'production' AND [Key] = 'used')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'production', N'used', N'Used', N'Brukt', N'Brukt', N'Brukt')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'partialCreditOrders')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'invoice', N'partialCreditOrders', N'Partial credit orders', N'Partial credit orders', N'Partial credit orders', N'Partial credit orders')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'partialCreditOrdersCount')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'invoice', N'partialCreditOrdersCount', N'No. of partial credit orders', N'No. of partial credit orders', N'No. of partial credit orders', N'No. of partial credit orders')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'parentInvoice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'invoice', N'parentInvoice', N'Parent invoice', N'Parent invoice', N'Parent invoice', N'Parent invoice')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'notification' AND [Key] = 'atOrderCreation')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'notification', N'atOrderCreation', N'At order creation', N'At order creation', N'At order creation', N'At order creation')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'userViewing')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'equipment', N'userViewing', N'{number} users viewing this page', N'{number} users viewing this page', N'{number} users viewing this page', N'{number} users viewing this page')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'saleOrderChangeConfirm')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'productionOrder', N'saleOrderChangeConfirm', N'Would you like to get the products to produce from selected order?', N'Vil du hente produksjonsvarer fra valgt salgsordre?', N'Would you like to get the products to produce from selected order?', N'Would you like to get the products to produce from selected order?')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'mailTemplate' AND [Key] = 'updateSmsTemplate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'mailTemplate', N'updateSmsTemplate', N'Update sms template', N'Update sms template', N'Update sms template', N'Update sms template')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'mailTemplate' AND [Key] = 'addSmsTemplate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'mailTemplate', N'addSmsTemplate', N'Add sms template', N'Add sms template', N'Add sms template', N'Add sms template')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'orderAlreadyAssigned')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'equipment', N'orderAlreadyAssigned', N'The order you are currently viewing was already assigned to another user', N'The order you are currently viewing was already assigned to another user', N'The order you are currently viewing was already assigned to another user', N'The order you are currently viewing was already assigned to another user')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'noPhoneNumber')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'common', N'noPhoneNumber', N'No phone number', N'No phone number', N'No phone number', N'No phone number')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'importExcel')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'product', N'importExcel', N'Import excel', N'Import excel', N'Import excel', N'Import excel')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'importText')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'product', N'importText', N'Import text', N'Import text', N'Import text', N'Import text')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'pasteDataHere')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'product', N'pasteDataHere', N'Paste data here', N'Paste data here', N'Paste data here', N'Paste data here')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'notification' AND [Key] = 'sendAtSpecificTime')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'notification', N'sendAtSpecificTime', N'Send at specific time', N'Send at specific time', N'Send at specific time', N'Send at specific time')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'notification' AND [Key] = 'sendAfterHours')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'notification', N'sendAfterHours', N'Send after hours', N'Send after hours', N'Send after hours', N'Send after hours')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'totalSale')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'order', N'totalSale', N'Total sale', N'Total sale', N'Total sale', N'Total sale')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'calendar' AND [Key] = 'missingEvents')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'calendar', N'missingEvents', N'Missing events ?', N'Missing events ?', N'Missing events ?', N'Missing events ?')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'calendar' AND [Key] = 'syncThem')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'calendar', N'syncThem', N'sync them', N'sync them', N'sync them', N'sync them')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'calendar' AND [Key] = 'syncStartedMsg')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'calendar', N'syncStartedMsg', N'Sync started in background...', N'Sync started in background...', N'Sync started in background...', N'Sync started in background...')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'fieldCustomization')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'common', N'fieldCustomization', N'Field customization', N'Field customization', N'Field customization', N'Field customization')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'isVisible')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'common', N'isVisible', N'Is visible', N'Is visible', N'Is visible', N'Is visible')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'oneTimeFees')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'equipment', N'oneTimeFees', N'One time fees', N'Engangspriser', N'One time fees', N'One time fees')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'rentalPrices')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'equipment', N'rentalPrices', N'Rental prices', N'Utleiepriser', N'Rental prices', N'Rental prices')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'syncdevice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'equipment', N'syncdevice', N'Sync device', N'Sync device', N'Sync device', N'Sync device')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'permissions' AND [Key] = 'deleteOthersOrders')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'permissions', N'deleteOthersOrders', N'Delete other''s orders', N'Delete other''s orders', N'Delete other''s orders', N'Delete other''s orders')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'permissions' AND [Key] = 'deleteOwn')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'permissions', N'deleteOwn', N'Delete own', N'Delete own', N'Delete own', N'Delete own')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'permissions' AND [Key] = 'deleteOthers')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'permissions', N'deleteOthers', N'Delete others', N'Delete others', N'Delete others', N'Delete others')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'permissions' AND [Key] = 'editOthers')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'permissions', N'editOthers', N'Edit others', N'Edit others', N'Edit others', N'Edit others')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'costOfUnImportedSupplierInvoices')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'reports', N'costOfUnImportedSupplierInvoices', N'Cost of unimported supp.Inv', N'Cost of unimported supp.Inv', N'Cost of unimported supp.Inv', N'Cost of unimported supp.Inv')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'notification' AND [Key] = 'sentOrScheduledSmsHistory')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'notification', N'sentOrScheduledSmsHistory', N'sent or scheduled sms history', N'sent or scheduled sms history', N'sent or scheduled sms history', N'sent or scheduled sms history')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'notification' AND [Key] = 'scheduled')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'notification', N'scheduled', N'Scheduled', N'Scheduled', N'Scheduled', N'Scheduled')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'notification' AND [Key] = 'sentOrScheduledMailHistory')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'notification', N'sentOrScheduledMailHistory', N'sent or scheduled mail history', N'sent or scheduled mail history', N'sent or scheduled mail history', N'sent or scheduled mail history')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'repairedApprovedWithRemarks')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'common', N'repairedApprovedWithRemarks', N'Repaired with remarks', N'Godkjent med unntak', N'Repaired with remarks', N'Repaired with remarks')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'inspectionStatus')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inspection', N'inspectionStatus', N'Inspection status', N'Inspection status', N'Inspection status', N'Inspection status')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'inspectionDue')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inspection', N'inspectionDue', N'Valid until', N'Kontrollfrist', N'Valid until', N'Valid until')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'replaceBarcodeConfirm')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'replaceBarcodeConfirm', N'Would you like to replace the code?', N'Vil du erstatte QRkode?', N'Would you like to replace the code?', N'Would you like to replace the code?')
END;

----------------------------

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'standard')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'standard', N'Standard', N'Standard', N'Standard', N'Standard')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'user' AND [Key] = 'departmentForprojectLeader')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'user', N'departmentForprojectLeader', N'Department for project leader', N'Avdeling til prosjekt leder', N'Department for project leader', N'Department for project leader')
END;

---------------------------

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'customerPortal')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'customerPortal', N'Customer portal', N'Customer portal', N'Customer portal', N'Customer portal')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'public')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'public', N'Public', N'Public', N'Public', N'Public')
END;

------------------------------------------

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'appointment' AND [Key] = 'allDay')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'appointment', N'allDay', N'All day', N'All day', N'All day', N'All day')
END;

--------------------------------------------------

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'autoApproveHoursAddBilling')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'admin', N'autoApproveHoursAddBilling', N'Auto approve hours and add to billing', N'Automatisk godkjenn leverte timer og legg til grunnlaget', N'Auto approve hours and add to billing', N'Auto approve hours and add to billing')
END;

-----------------------------

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'report' AND [Key] = 'groupByDepartment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'report', N'groupByDepartment', N'Group by department', N'Group by department', N'Group by department', N'Group by department')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'report' AND [Key] = 'splitByInvoice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'report', N'splitByInvoice', N'Split by invoice', N'Split by invoice', N'Split by invoice', N'Split by invoice')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'company')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'company', N'Company', N'Company', N'Company', N'Company')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'certificateCategory')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'certificateCategory', N'Certificate category', N'Certificate category', N'Certificate category', N'Certificate category')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'certificateNr')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'certificateNr', N'Certificate Nr.', N'Certificate Nr.', N'Certificate Nr.', N'Certificate Nr.')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'companyNr')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'companyNr', N'Company Nr.', N'Company Nr.', N'Company Nr.', N'Company Nr.')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'companyAddress')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'companyAddress', N'Company address', N'Company address', N'Company address', N'Company address')
END;

-----------------------------


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'dontOpenInEdge')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'dontOpenInEdge', N'Don''t open in Edge', N'Don''t open in Edge', N'Don''t open in Edge', N'Don''t open in Edge')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'showReportForTripletex')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'reports', N'showReportForTripletex', N'Show report for tripletex', N'Show report for tripletex', N'Show report for tripletex', N'Show report for tripletex')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'taskDueDate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'taskDueDate', N'Task''s due date', N'Task''s due date', N'Task''s due date', N'Task''s due date')
END;

----------------------------

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'calendar' AND [Key] = 'syncToOutlook')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'calendar', N'syncToOutlook', N'Sync to outlook', N'Sync to outlook', N'Sync to outlook', N'Sync to outlook')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integrations' AND [Key] = 'bankAccountCode')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'integrations', N'bankAccountCode', N'Bank account code', N'Bank account code', N'Bank account code', N'Bank account code')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'orderResponsible')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'orderResponsible', N'Order responsible', N'Order responsible', N'Order responsible', N'Order responsible')
END;

---------------------------------

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'lastSmsSent')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'lastSmsSent', N'Last sms sent', N'Last sms sent', N'Last sms sent', N'Last sms sent')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'lastMailSent')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'lastMailSent', N'Last mail sent', N'Last mail sent', N'Last mail sent', N'Last mail sent')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'answered')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'answered', N'Answered', N'Besvart', N'Answered', N'Answered')
END;

--------------------
---------------------------------

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'eventSeverity' AND [Key] = 'low')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'eventSeverity', N'low', N'Low', N'Low', N'Low', N'Low')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'eventSeverity' AND [Key] = 'medium')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'eventSeverity', N'medium', N'Medium', N'Medium', N'Medium', N'Medium')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'eventSeverity' AND [Key] = 'high')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'eventSeverity', N'high', N'High', N'High', N'High', N'High')
END;

--------------------------------

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'yearlyInspection')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inspection', N'yearlyInspection', N'Yearly inspections', N'Årskontroll', N'Yearly inspections', N'Yearly inspections')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'dailyInspection')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inspection', N'dailyInspection', N'Daily inspections', N'Brukskontroll', N'Daily inspections', N'Daily inspections')
END;

-------------------------------

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'event' AND [Key] = 'orderEventDeletedFromOutlookWarning')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'event', N'orderEventDeletedFromOutlookWarning', N'Appointment in calendar has been deleted. Cannot sync this event to calendar', N'Appointment in calendar has been deleted. Cannot sync this event to calendar', N'Appointment in calendar has been deleted. Cannot sync this event to calendar', N'Appointment in calendar has been deleted. Cannot sync this event to calendar')
END;

----------------------------

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'notification' AND [Key] = 'keepNotificationAtCreationEnabledByDefault')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'notification', N'keepNotificationAtCreationEnabledByDefault', N'Keep "Notification at creation" enabled by default', N'Keep "Notification at creation" enabled by default', N'Keep "Notification at creation" enabled by default', N'Keep "Notification at creation" enabled by default')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'notification' AND [Key] = 'keepNotificationAtDeadlineEnabledByDefault')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'notification', N'keepNotificationAtDeadlineEnabledByDefault', N'Keep "Notification at deadline" enabled by default', N'Keep "Notification at deadline" enabled by default', N'Keep "Notification at deadline" enabled by default', N'Keep "Notification at deadline" enabled by default')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'taskConfigurartion')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'layout', N'taskConfigurartion', N'Task configurartion', N'Task configurartion', N'Task configurartion', N'Task configurartion')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'notification' AND [Key] = 'notificationAtCreation')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'notification', N'notificationAtCreation', N'Notification at creation', N'Notification at creation', N'Notification at creation', N'Notification at creation')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'notification' AND [Key] = 'notificationAtDeadline')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'notification', N'notificationAtDeadline', N'Notification at deadline', N'Notification at deadline', N'Notification at deadline', N'Notification at deadline')
END;

---------------

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'event' AND [Key] = 'orderEventDeletedFromOutlookWarning')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'event', N'orderEventDeletedFromOutlookWarning', N'Appointment in calendar has been deleted. Cannot sync this event to calendar', N'Appointment in calendar has been deleted. Cannot sync this event to calendar', N'Appointment in calendar has been deleted. Cannot sync this event to calendar', N'Appointment in calendar has been deleted. Cannot sync this event to calendar')
END;

----------------------------

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'calendar' AND [Key] = 'showAllMyOrders')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'calendar', N'showAllMyOrders', N'Show all my orders', N'Show all my orders', N'Daily inspections', N'Daily inspections')
END;

---------------
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'airVolumeSupply')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'airVolumeSupply', N'Luftmengde tilluft', N'Luftmengde tilluft', N'Luftmengde tilluft', N'Luftmengde tilluft')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'airVolumeDeduction')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'airVolumeDeduction', N'Luftmengde avtrekk', N'Luftmengde avtrekk', N'Luftmengde avtrekk', N'Luftmengde avtrekk')
END;

----------------------
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'calendar' AND [Key] = 'showAllMyOrders')
    BEGIN
        INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'calendar', N'showAllMyOrders', N'Show all my orders', N'Show all my orders', N'Daily inspections', N'Daily inspections')
    END
ELSE 
    BEGIN
        Update [dbo].[Translation] SET [No_Value] = 'Vis alle mine ordre' where [SectionKey] = 'calendar' AND [Key] = 'showAllMyOrders'
    END;

---------------
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'saveSelectedImages')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'documents', N'saveSelectedImages', N'Save all selected images', N'Save all selected images', N'Save all selected images', N'Save all selected images')
END;
 
 -----------
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'isRequired')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'isRequired', N'Is required', N'Is required', N'Is required', N'Is required')
END;
------------------------------
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'akontoInclVat')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'akontoInclVat', N'Akonto incl. VAT', N'Akonto m/mva', N'Akonto incl. VAT', N'Akonto incl. VAT')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'subModule' AND [Key] = 'checklists')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'subModule', N'checklists', N'Checklists', N'Sjekklister', N'Checklists', N'Checklists')
END;
------------------------------
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'costAccount2')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'costAccount2', N'Cost account 2', N'Cost account 2', N'Cost account 2', N'Cost account 2')
END;

-------------------------

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'searchByNameOrPhone')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'searchByNameOrPhone', N'Search by name or phone', N'Søk på navn eller tlf', N'Search by name or phone', N'Search by name or phone')
END;

----------


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'selectCustomerOrSupplier')
    BEGIN
        INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customer', N'selectCustomerOrSupplier', N'Please select Customer and/or Supplier', N'Please select Customer and/or Supplier', N'Please select Customer and/or Supplier', N'Please select Customer and/or Supplier')
    END
ELSE 
    BEGIN
        Update [dbo].[Translation] SET [No_Value] = 'Vennligst velg Kunde og/eller Leverandør', [En_Value] = 'Please select Customer and/or Supplier', [Po_Value] = 'Please select Customer and/or Supplier', [Sw_Value] = 'Please select Customer and/or Supplier' where [SectionKey] = 'customer' AND [Key] = 'selectCustomerOrSupplier'
    END;

---------------


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'locationMissingWarehouseSettings')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'locationMissingWarehouseSettings', N'One of the default warehouse doesn''t have location', N'One of the default warehouse doesn''t have location', N'One of the default warehouse doesn''t have location', N'One of the default warehouse doesn''t have location')
END;

------------------------

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'minimumHoursToNotify')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'settings', N'minimumHoursToNotify', N'Minimum hours to notify', N'Minimum hours to notify', N'Minimum hours to notify', N'Minimum hours to notify')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'minimumHoursToBreak')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'settings', N'minimumHoursToBreak', N'Minimum hours for break', N'Mimimumstid (t) for pause', N'Minimum hours for break', N'Minimum hours for break')
END;


--------------

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'unAssigned')
BEGIN
	INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'unAssigned', N'Un assigned', N'Un assigned', N'Un assigned', N'Un assigned')
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'all')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'all', N'All', N'All', N'All', N'All')
END;

-----------------------

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inputType' AND [Key] = 'text')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inputType', N'text', N'Text', N'Text', N'Text', N'Text')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inputType' AND [Key] = 'number')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inputType', N'number', N'Number', N'Number', N'Number', N'Number')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inputType' AND [Key] = 'select')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inputType', N'select', N'Select', N'Select', N'Select', N'Select')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inputType' AND [Key] = 'inputType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inputType', N'inputType', N'Input type', N'Input type', N'Input type', N'Input type')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'min')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'min', N'Min', N'Min', N'Min', N'Min')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'max')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'max', N'Max', N'Max', N'Max', N'Max')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'isVisibleInPWA')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'isVisibleInPWA', N'Is visible in PWA', N'Is visible in PWA', N'Is visible in PWA', N'Is visible in PWA')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'panels')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'panels', N'Panel(s)', N'Panel(s)', N'Panel(s)', N'Panel(s)')
END;
--------------


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'unAssigned')
BEGIN
	INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'unAssigned', N'Un assigned', N'Un assigned', N'Un assigned', N'Un assigned')
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'all')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'all', N'All', N'All', N'All', N'All')
END;

-----------------------

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'missingDefaultChecklistInEquipmentWarning')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'missingDefaultChecklistInEquipmentWarning', N'of the selected equipment do not have default checklist set. Inspections will not be created for those. Would you like to continue?', N'av valgte anlegg/utstyr mangler standard sjekkliste. Inspeksjoner vil ikke bli opprettet for disse. Vil du fortsette?', N'of the selected equipment do not have default checklist set. Inspections will not be created for those. Would you like to continue?', N'of the selected equipment do not have default checklist set. Inspections will not be created for those. Would you like to continue?')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'ordersAndInspections')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'layout', N'ordersAndInspections', N'Orders and inspections', N'Ordre og inspeksjoner', N'Orders and inspections', N'Orders and inspections')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'missingDefaultChecklist')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'missingDefaultChecklist', N'Missing default checklist', N'Std. sjekkliste ikke valgt', N'Missing default checklist', N'Missing default checklist')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'sameEquipmentDetailExists')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'sameEquipmentDetailExists', N'Same equipment detail already exists!', N'Same equipment detail already exists!', N'Same equipment detail already exists!', N'Same equipment detail already exists!')
END;

---------------

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'syncToCordel')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'syncToCordel', N'Sync to cordel', N'Sync to cordel', N'Sync to cordel', N'Sync to cordel')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'syncUntill')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'syncUntill', N'Sync untill', N'Sync untill', N'Sync untill', N'Sync untill')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'syncStartedWillInformThroughNotification')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'syncStartedWillInformThroughNotification', N'Syncing has started. Once its completed, you will be informed through a notification.', N'Syncing has started. Once its completed, you will be informed through a notification.', N'Syncing has started. Once its completed, you will be informed through a notification.', N'Syncing has started. Once its completed, you will be informed through a notification.')
END;

---------------

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'permissions' AND [Key] = 'productPrices')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'permissions', N'productPrices', N'Product prices', N'Product prices', N'Product prices', N'Product prices')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'permissions' AND [Key] = 'canSeeCostPrice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'permissions', N'canSeeCostPrice', N'Can see cost/db/dg', N'Kan se kostnader', N'Can see cost/db/dg', N'Can see cost/db/dg')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'permissions' AND [Key] = 'canSeeSalePrice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'permissions', N'canSeeSalePrice', N'Can see sales prices', N'Kan se salgspriser', N'Can see sales prices', N'Can see sales prices')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'valueMustBeInRange')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'valueMustBeInRange', N'Value must be between {min} and {max}', N'Verdien må være mellom {min} og {max}', N'Value must be between {min} and {max}', N'Value must be between {min} and {max}')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'valueMustBeInRange')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'valueMustBeInRange', N'Value must be between {min} and {max}', N'Verdien må være mellom {min} og {max}', N'Value must be between {min} and {max}', N'Value must be between {min} and {max}')
END;
---------------


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'workflowChangedConfimation')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'workflowChangedConfimation', N'Would you like to change the workflow?', N'Vil du endre arbeidsflyt for produktet?', N'Would you like to change the workflow?', N'Would you like to change the workflow?')
END;

--------------------


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'customField')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customer', N'customField', N'Custom field', N'Tilpasset felt', N'Custom field', N'Custom field')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'updateCustomField')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customer', N'updateCustomField', N'Update custom field', N'Oppdater tilpasset felt', N'Update custom field', N'Update custom field')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'addCustomField')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customer', N'addCustomField', N'Add custom field', N'Legg til tilpasset felt', N'Add custom field', N'Add custom field')
END;

-------------
---------------


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'workflowChangedConfimation')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'workflowChangedConfimation', N'Would you like to change the workflow?', N'Vil du endre arbeidsflyt for produktet?', N'Would you like to change the workflow?', N'Would you like to change the workflow?')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orderOverview' AND [Key] = 'closedOrder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'orderOverview', N'closedOrder', N'Order is closed', N'Ordre er avsluttet', N'Order is closed', N'Order is closed')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'newInspection')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inspection', N'newInspection', N'New inspection', N'New inspection', N'New inspection', N'New inspection')
END;
-------------

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'autoSetWhenDueDateIsPassed')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'autoSetWhenDueDateIsPassed', N'Auto set when due date is in past', N'Auto set when due date is in past', N'Auto set when due date is in past', N'Auto set when due date is in past')
END;
-----------

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'unInvoicedRowExistsWarningMsg')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'unInvoicedRowExistsWarningMsg', N'Uninvoiced amounts!', N'Ufakturerte beløp!', N'Uninvoiced amounts!', N'Uninvoiced amounts!')
END;

--

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'newInspection')
    BEGIN
        INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inspection', N'newInspection', N'New inspection', N'Ny inspeksjon', N'New inspection', N'New inspection')
    END
ELSE 
    BEGIN
        Update [dbo].[Translation] SET [No_Value] = 'Ny inspeksjon' where [SectionKey] = 'inspection' AND [Key] = 'newInspection'
    END;
-----------
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offer' AND [Key] = 'duedate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'offer', N'duedate', N'Due date', N'Due date', N'Due date', N'Due date')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'createOneOrderPerCustomer')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'createOneOrderPerCustomer', N'Create one order per customer', N'Opprett 1 ordre per kunde', N'Create one order per customer', N'Create one order per customer')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'createOneOrderPerCustomerInfo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'createOneOrderPerCustomerInfo', N'If checked, then multiple equipment will be related to one order for each customer. If unchecked then system will create one order for each equipment', N'Kryss av for å opprette en ordre per kunde og relatere flere utstyr til samme ordre. Fjern avkrysning for å oprette en ordre per utstyr.', N'If checked, then multiple equipment will be related to one order for each customer. If unchecked then system will create one order for each equipment', N'If checked, then multiple equipment will be related to one order for each customer. If unchecked then system will create one order for each equipment')
END;

--

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offer' AND [Key] = 'dateAccepted')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'offer', N'dateAccepted', N'Date accepted', N'Dato akseptert', N'Date accepted', N'Date accepted')
END;

--- 


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'due')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'due', N'Due', N'due', N'Due', N'Due')
END;
 -----------------
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'allowToSetOwnControlNumber')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'admin', N'allowToSetOwnControlNumber', N'Allow own controll number for inspections', N'Tillatt eget kontrollnummer ved inspeksjoner', N'Allow own controll number for inspections', N'Allow own controll number for inspections')
END;


 
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'generate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'generate', N'Generate', N'Generate', N'Generate', N'Generate')
END;


 IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'equipmentarea')
    BEGIN
        INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'equipmentarea', N'Equipment area', N'Equipment area', N'Equipment area', N'Equipment area')
    END
ELSE
    BEGIN
        Update [dbo].[Translation] SET [No_Value] = 'Utstyrsområde' where [SectionKey] = 'equipment' AND [Key] = 'equipmentarea'
    END;
-------------


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'createEquipmentArea')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'createEquipmentArea', N'Create equipment area', N'Create equipment area', N'Create equipment area', N'Create equipment area')
END;
 
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'updateEquipmentArea')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'updateEquipmentArea', N'Update equipment area', N'Update equipment area', N'Update equipment area', N'Update equipment area')
END;

 
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'hse' AND [Key] = 'createFieldofExpertise')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'hse', N'createFieldofExpertise', N'Create field of expertise', N'Create field of expertise', N'Create field of expertise', N'Create field of expertise')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'createEquipmentArea')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'createEquipmentArea', N'Create equipment area', N'Create equipment area', N'Create equipment area', N'Create equipment area')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'hse' AND [Key] = 'updateFieldofExpertise')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'hse', N'updateFieldofExpertise', N'Update field of expertise', N'Update field of expertise', N'Update field of expertise', N'Update field of expertise')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'allowToSetOwnControlNumber')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'admin', N'allowToSetOwnControlNumber', N'Allow own controll number for inspections', N'Tillatt eget kontrollnummer ved inspeksjoner', N'Allow own controll number for inspections', N'Allow own controll number for inspections')
END;


 
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'generate')
    BEGIN
        INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'generate', N'Generate', N'Generate', N'Generate', N'Generate')
    END
ELSE
    BEGIN
        Update [dbo].[Translation] SET [No_Value] = 'Generer' where [SectionKey] = 'common' AND [Key] = 'generate'
    END;;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'controlNumberExistsWarning')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inspection', N'controlNumberExistsWarning', N'Controlnumber has been used. Please change it.', N'Kontrollnummer er allerede i bruk.', N'Controlnumber has been used. Please change it.', N'Controlnumber has been used. Please change it.')
END;

--------------------------------


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'hideResponsibleSignatureFromInspection')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'settings', N'hideResponsibleSignatureFromInspection', N'Hide responsible signature on inspection form', N'Ikke vis signaturen i inspeksjonsvindu', N'Hide responsible signature on inspection form', N'Hide responsible signature on inspection form')
END;
-----------------

 
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'notification' AND [Key] = 'atOrderDateOrTimeChange')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'notification', N'atOrderDateOrTimeChange', N'Order date/time change', N'Order date/time change', N'Order date/time change', N'Order date/time change')
END;
--------------------------------


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'hideResponsibleSignatureFromInspection')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'settings', N'hideResponsibleSignatureFromInspection', N'Hide responsible signature on inspection form', N'Ikke vis signaturen i inspeksjonsvindu', N'Hide responsible signature on inspection form', N'Hide responsible signature on inspection form')
END;
--------------------

 
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'showPromptEquipmentSelectionWhenOrderCreate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'showPromptEquipmentSelectionWhenOrderCreate', N'Prompt equipment when creating', N'Prompt equipment when creating', N'Prompt equipment when creating', N'Prompt equipment when creating')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'createOrderWithoutEquipments')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'createOrderWithoutEquipments', N'Create order w/o equipments', N'Create order w/o equipments', N'Create order w/o equipments', N'Create order w/o equipments')
END;

----------------------

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'shipmentTag')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'shipmentTag', N'Shipment Tag', N'Godsmerking', N'Godsmärke', N'Shipment Tag')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'shipmentTerms')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'shipmentTerms', N'Shipment Terms', N'Lev. betingelser', N'Leveransvillkor', N'Shipment Terms')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'shipmentMethod')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'shipmentMethod', N'Shipment Method', N'Levereringsform', N'Leveranssätt', N'Shipment Method')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'shipToAddress')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'shipToAddress', N'Ship-to Address', N'Leveringsadresse', N'Leveransadress', N'Ship-to Address')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'billToAddress')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'billToAddress', N'Bill-to Address', N'Fakturaadresse', N'Fakturaadress', N'Bill-to Address')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'powermecFooterWebsiteInfo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'powermecFooterWebsiteInfo', N'Please visit our website www.powermec.no, for our General purchasing conditions.', N'Vennligst besøk våre nettsider, www.powermec.no, for våre generelle innkjøpsbetingelser.', N'Besök våran hemsida www.powermec.no, för våra allmänna köpvillkor.', N'Please visit our website www.powermec.no, for our General purchasing conditions.')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'powermecShippingInfo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'powermecShippingInfo', N'Shipping and/or packaging cost may apply. Shipping Date implies delivery from us.', N'Frakt- og/eller emballasjekostnader kan påløpe. Leveringsdatoen refererer til levering fra oss.', N'Frakt- och/eller emballagekostnad kan tillkomma. Leveransdatumet avser leverans från oss.', N'Shipping and/or packaging cost may apply. Shipping Date implies delivery from us.')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'gross')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'gross', N'Gross', N'Å betale', N'Brutto', N'Gross')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'currencyCode')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'currencyCode', N'Currency Code', N'Valutakode', N'Valutakod', N'Currency Code')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'net')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'net', N'Net', N'Ex mva', N'Netto', N'Net')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'productItemRefNo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'productItemRefNo', N'Product No / Item.Ref.No', N'Produktnr / Art.Ref.Nr', N'Produktnr / Art.Ref.Nr', N'Product No / Item.Ref.No')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'shipDate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'shipDate', N'Ship.Date', N'Lev.dato', N'Lev.datum', N'Ship.Date')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'daysNet')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'daysNet', N'days net', N'dagar netto', N'dagar netto', N'days net')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'deliveryNote')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'deliveryNote', N'Delivery note', N'Pakkseddel', N'Packsedel', N'Delivery note')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'shipping')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'shipping', N'Shipping', N'Leveranse', N'Leverans', N'Shipping')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'powermecShipingslipInfo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'powermecShipingslipInfo', N'Shipping and/or packaging costs may apply.', N'Leveringsdatoen refererer til levering fra oss.', N'Eventuell frakt- och/eller emballagekostnad kan tillkomma.', N'Shipping and/or packaging costs may apply.')
END;


---------------


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offerReport' AND [Key] = 'companyRegVatNo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'offerReport', N'companyRegVatNo', N'Company reg. No./ VAT No.', N'Organisasjonsnr./MVA-nr.', N'Company reg. No./ VAT No.', N'Company reg. No./ VAT No.')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offerReport' AND [Key] = 'deliveryNo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'offerReport', N'deliveryNo', N'Delivery No.', N'Leveringsnr.', N'Delivery No.', N'Delivery No.')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offerReport' AND [Key] = 'shippingDate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'offerReport', N'shippingDate', N'Shipping date', N'Forsendelsesdato.', N'Shipping date', N'Shipping date')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offerReport' AND [Key] = 'shippingDate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'offerReport', N'shippingDate', N'Shipping date', N'Forsendelsesdato.', N'Shipping date', N'Shipping date')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offerReport' AND [Key] = 'item')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'offerReport', N'item', N'Item', N'Vare', N'Item', N'Item')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offerReport' AND [Key] = 'lotSerialNo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'offerReport', N'lotSerialNo', N'Lot/Serial number', N'Serienummer', N'Lot/Serial number', N'Lot/Serial number')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offerReport' AND [Key] = 'delivered')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'offerReport', N'delivered', N'Delivered', N'Levert', N'Delivered', N'Delivered')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offerReport' AND [Key] = 'saleOrder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'offerReport', N'saleOrder', N'Sale Order', N'Salgsordre', N'Sale Order', N'Sale Order')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offerReport' AND [Key] = 'qtyShort')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'offerReport', N'qtyShort', N'Qty.', N'ANT.', N'Qty.', N'Qty.')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offerReport' AND [Key] = 'discountShort')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'offerReport', N'discountShort', N'Disc.', N'Rab.', N'Disc.', N'Disc.')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offerReport' AND [Key] = 'quotationValidUntil')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'offerReport', N'quotationValidUntil', N'Quotation Valid Until', N'Tilbud gyldig til', N'Quotation Valid Until', N'Quotation Valid Until')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offerReport' AND [Key] = 'paymentDetails')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'offerReport', N'paymentDetails', N'Payment details', N'Betalingsinformasjon', N'Payment details', N'Payment details')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offerReport' AND [Key] = 'taxes')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'offerReport', N'taxes', N'Taxes', N'MVA', N'Taxes', N'Taxes')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offerReport' AND [Key] = 'paymentFollowingMessage')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'offerReport', N'paymentFollowingMessage', N'Please use the following communication for your payment', N'Vennligst bruk følgende metode ved betaling', N'Please use the following communication for your payment', N'Please use the following communication for your payment')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoicePdf' AND [Key] = 'page')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoicePdf', N'page', N'Page', N'Side', N'Page', N'Page')
END;
--------------

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integration' AND [Key] = 'vismaNr')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'integration', N'vismaNr', N'Visma Nr.', N'Visma Nr.', N'Visma Nr.', N'Visma Nr.')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'inspectionDateShort')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inspection', N'inspectionDateShort', N'CD', N'KD', N'CD', N'CD')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'inspectionDueDateShort')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inspection', N'inspectionDueDateShort', N'D', N'F', N'D', N'D')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'intNr')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'intNr', N'Int.nr.', N'Int.nr.', N'Int.nr.', N'Int.nr.')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'snShort')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'snShort', N'SN', N'SN', N'SN', N'SN')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoicePdf' AND [Key] = 'page')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoicePdf', N'page', N'Page', N'Side', N'Page', N'Page')
END;
--------------

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integration' AND [Key] = 'vismaNr')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'integration', N'vismaNr', N'Visma Nr.', N'Visma Nr.', N'Visma Nr.', N'Visma Nr.')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'contact' AND [Key] = 'syncStatus')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'contact', N'syncStatus', N'Sync status', N'Sync status', N'Sync status', N'Sync status')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'contact' AND [Key] = 'approved')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'contact', N'approved', N'Approved', N'Approved', N'Approved', N'Approved')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'contact' AND [Key] = 'noState')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'contact', N'noState', N'No state', N'No state', N'No state', N'No state')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'contact' AND [Key] = 'denied')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'contact', N'denied', N'Denied', N'Denied', N'Denied', N'Denied')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'contact' AND [Key] = 'failed')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'contact', N'failed', N'Failed', N'Failed', N'Failed', N'Failed')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'contact' AND [Key] = 'approve')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'contact', N'approve', N'Approve', N'Approve', N'Approve', N'Approve')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'contact' AND [Key] = 'deny')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'contact', N'deny', N'Deny', N'Deny', N'Deny', N'Deny')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'contact' AND [Key] = 'canApprove')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'contact', N'canApprove', N'Can approve or deny', N'Can approve or deny', N'Can approve or deny', N'Can approve or deny')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'contact' AND [Key] = 'contactSyncingStarted')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'contact', N'contactSyncingStarted', N'Contact syncing started', N'Contact syncing started', N'Contact syncing started', N'Contact syncing started')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'viewDetail')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'viewDetail', N'View detail', N'View detail', N'View detail', N'View detail')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'mailHistory')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'mailHistory', N'Mail history', N'Mail history', N'Mail history', N'Mail history')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'weeks')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'weeks', N'Weeks', N'Weeks', N'Weeks', N'Weeks')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'days')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'days', N'Days', N'Days', N'Days', N'Days')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'itemNumber')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'itemNumber', N'Item no', N'Varenr', N'Item no', N'Item no')
END;



IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orderReport' AND [Key] = 'sumVat')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'orderReport', N'sumVat', N'Sum VAT', N'Sum MVA', N'Sum VAT', N'Sum VAT')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'orderConfirmationNumber')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'orderConfirmationNumber', N'Order confirmation number', N'Ordrebekreftelsenr.', N'Order confirmation number', N'Order confirmation number')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offerReport' AND [Key] = 'purchaseOrderNumber')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'offerReport', N'purchaseOrderNumber', N'Purchase Order Number', N'Bestillingsnummer', N'Purchase Order Number', N'Purchase Order Number')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'dontSyncToErp')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customer', N'dontSyncToErp', N'Dont sync to Erp', N'Dont sync to Erp', N'Dont sync to Erp', N'Dont sync to Erp')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'mailHistory')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'mailHistory', N'Mail history', N'Mail history', N'Mail history', N'Mail history')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'inspectionDateShort')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inspection', N'inspectionDateShort', N'CD', N'KD', N'CD', N'CD')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'inspectionDueDateShort')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inspection', N'inspectionDueDateShort', N'D', N'F', N'D', N'D')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'intNr')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'intNr', N'Int.nr.', N'Int.nr.', N'Int.nr.', N'Int.nr.')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'snShort')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'snShort', N'SN', N'SN', N'SN', N'SN')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orderReport' AND [Key] = 'quoteNo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'orderReport', N'quoteNo', N'Quote No.', N'Tilbudsnr.', N'Quote No.', N'Quote No.')
END;

----------------

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'translations')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'translations', N'Translations', N'Translations', N'Translations', N'Translations')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'isoName')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'isoName', N'ISO Name', N'ISO Name', N'ISO Name', N'ISO Name')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'orderLineDescription')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'orderLineDescription', N'Orderline description', N'Orderline description', N'Orderline description', N'Orderline description')

END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'camera')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'documents', N'camera', N'Camera', N'Camera', N'Camera', N'Camera')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'orderLineDescription')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'orderLineDescription', N'Orderline description', N'Orderline description', N'Orderline description', N'Orderline description')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'editName')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'editName', N'Edit name', N'Edit name', N'Edit name', N'Edit name')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'saveAsNew')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'saveAsNew', N'Save as new', N'Save as new', N'Save as new', N'Save as new')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'translations')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'translations', N'Translations', N'Translations', N'Translations', N'Translations')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'isoName')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'isoName', N'ISO Name', N'ISO Name', N'ISO Name', N'ISO Name')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'inspectionDueDate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'inspection', N'inspectionDueDate', N'Inspection due date', N'Inspection due date', N'Inspection due date', N'Inspection due date')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'equipmentSerialNumber')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'equipment', N'equipmentSerialNumber', N'Equipment serial number', N'Equipment serial number', N'Equipment serial number', N'Equipment serial number')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'equipmentFabricateModel')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'equipment', N'equipmentFabricateModel', N'Equipment Fabricate Model', N'Equipment Fabricate Model', N'Equipment Fabricate Model', N'Equipment Fabricate Model')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'lastControlDate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'inspection', N'lastControlDate', N'Last control date', N'Last control date', N'Last control date', N'Last control date')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'setCostAsZero')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'setCostAsZero', N'Set cost to 0', N'Set kostpris til 0', N'Set cost to 0', N'Set cost to 0')
END;
---------------

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'translations')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'translations', N'Translations', N'Translations', N'Translations', N'Translations')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'isoName')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'isoName', N'ISO Name', N'ISO Name', N'ISO Name', N'ISO Name')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'reportPrepareAndSendMailRequestInitiated')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'reports', N'reportPrepareAndSendMailRequestInitiated', N'Your request initiated, Mail will be sent once report preparation is done', N'Your request initiated, Mail will be sent once report preparation is done', N'Your request initiated, Mail will be sent once report preparation is done', N'Your request initiated, Mail will be sent once report preparation is done')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoicePdf' AND [Key] = 'customer')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoicePdf', N'customer', N'Customer', N'Kunde', N'Customer', N'Customer')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'setCostAsZero')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'setCostAsZero', N'Set cost to 0', N'Set kostpris til 0', N'Set cost to 0', N'Set cost to 0')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'setCostAsZero')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'setCostAsZero', N'Set cost to 0', N'Set kostpris til 0', N'Set cost to 0', N'Set cost to 0')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoicePdf' AND [Key] = 'customer')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoicePdf', N'customer', N'Customer', N'Kunde', N'Customer', N'Customer')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'checklist' AND [Key] = 'editOverview')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'checklist', N'editOverview', N'Edit overview', N'Edit overview', N'Edit overview', N'Edit overview')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'permissions' AND [Key] = 'deleteCompleted')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'permissions', N'deleteCompleted', N'Delete completed', N'Delete completed', N'Delete completed', N'Delete completed')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'permissions' AND [Key] = 'deleteApproved')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'permissions', N'deleteApproved', N'Delete approved', N'Delete approved', N'Delete approved', N'Delete approved')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'expenses' AND [Key] = 'booked')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'expenses', N'booked', N'Booked', N'Booked', N'Booked', N'Booked')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'dashboard' AND [Key] = 'costAndSale')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'dashboard', N'costAndSale', N'Cost and sale', N'Cost and sale', N'Cost and sale', N'Cost and sale')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'rentalReport' AND [Key] = 'rental')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'rentalReport', N'rental', N'Rental', N'Leie', N'Rental', N'Rental')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'rentalReport' AND [Key] = 'purchase')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'rentalReport', N'purchase', N'Purchase', N'Kjøp', N'Purchase', N'Purchase')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'rentalReport' AND [Key] = 'totalPurchaseCost')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'rentalReport', N'totalPurchaseCost', N'Total purchase price', N'Total kjøpskostnad', N'Total purchase price', N'Total purchase price')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'rentalReport' AND [Key] = 'totalRentalCostPerDay')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'rentalReport', N'totalRentalCostPerDay', N'Rental price per day', N'Total leiekostnad pr døgn', N'Rental price per day', N'Rental price per day')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'showOnlyRowsWithVat0')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'reports', N'showOnlyRowsWithVat0', N'Show 0 VAT rows only', N'Vis kun linjer med 0% i mva', N'Show 0 VAT rows only', N'Show 0 VAT rows only')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'replaceMainSupplierWithNewAndDeactivateExisting')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'replaceMainSupplierWithNewAndDeactivateExisting', N'Replace the main supplier with new and deactivate existing', N'Replace the main supplier with new and deactivate existing', N'Replace the main supplier with new and deactivate existing', N'Replace the main supplier with new and deactivate existing')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'replaceMainSupplierWithNewAndDeactivateExistingInfo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'replaceMainSupplierWithNewAndDeactivateExistingInfo', N'If checked, then the old supplier will be deactivated. If unchecked, then the old supplier will be set as secondary and will still be active. Only applicable if old supplier is not the same as imported.', N'If checked, then the old supplier will be deactivated. If unchecked, then the old supplier will be set as secondary and will still be active. Only applicable if old supplier is not the same as imported.', N'If checked, then the old supplier will be deactivated. If unchecked, then the old supplier will be set as secondary and will still be active. Only applicable if old supplier is not the same as imported.', N'If checked, then the old supplier will be deactivated. If unchecked, then the old supplier will be set as secondary and will still be active. Only applicable if old supplier is not the same as imported.')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'checklist' AND [Key] = 'editOverview')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'checklist', N'editOverview', N'Edit overview', N'Edit overview', N'Edit overview', N'Edit overview')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'filtersApplied')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'common', N'filtersApplied', N'Filters applied', N'Filtrert', N'Filters applied', N'Filters applied')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'lastInspectionReport')
    BEGIN
        INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'inspection', N'lastInspectionReport', N'Last inspeciton report', N'Siste kontrollrapport', N'Last inspeciton report', N'Last inspeciton report')
    END
ELSE 
    BEGIN
        Update [dbo].[Translation] SET [No_Value] = 'Siste kontrollrapport' where [SectionKey] = 'inspection' AND [Key] = 'lastInspectionReport'
    END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'makePublicLastInspectionReport')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'inspection', N'makePublicLastInspectionReport', N'Make public last inspection report', N'Inspeksjonsrapporter er tilgjengelige for nedlasting for alle', N'Make public last inspection report', N'Make public last inspection report')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'dashboard' AND [Key] = 'costAndSale')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'dashboard', N'costAndSale', N'Cost and sale', N'Cost and sale', N'Cost and sale', N'Cost and sale')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'replaceMainSupplierWithNewAndDeactivateExisting')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'replaceMainSupplierWithNewAndDeactivateExisting', N'Replace the main supplier with new and deactivate existing', N'Replace the main supplier with new and deactivate existing', N'Replace the main supplier with new and deactivate existing', N'Replace the main supplier with new and deactivate existing')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'replaceMainSupplierWithNewAndDeactivateExistingInfo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'replaceMainSupplierWithNewAndDeactivateExistingInfo', N'If checked, then the old supplier will be deactivated. If unchecked, then the old supplier will be set as secondary and will still be active. Only applicable if old supplier is not the same as imported.', N'If checked, then the old supplier will be deactivated. If unchecked, then the old supplier will be set as secondary and will still be active. Only applicable if old supplier is not the same as imported.', N'If checked, then the old supplier will be deactivated. If unchecked, then the old supplier will be set as secondary and will still be active. Only applicable if old supplier is not the same as imported.', N'If checked, then the old supplier will be deactivated. If unchecked, then the old supplier will be set as secondary and will still be active. Only applicable if old supplier is not the same as imported.')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'refresh')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'refresh', N'Refresh', N'Refresh', N'Refresh', N'Refresh')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'error')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'error', N'Error', N'Error', N'Error', N'Error')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'invoiceFailedDuringSyncErrorMessage')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'invoiceFailedDuringSyncErrorMessage', N'Invoicing failed during synchronization to "{erpName}" with the message: \n {errorMessage} \n \n The invoice draft has been saved. Please correct the error and try invoicing again.', N'Fakturering feilet under synkronisering til "{erpName}" med melding: \n {errorMessage} \n \n Fakturautkast er blitt lagret. Venligst rett opp feilen og forsøk å fakturere igjen.', N'Invoicing failed during synchronization to "{erpName}" with the message: \n {errorMessage} \n \n The invoice draft has been saved. Please correct the error and try invoicing again.', N'Invoicing failed during synchronization to "{erpName}" with the message: \n {errorMessage} \n \n The invoice draft has been saved. Please correct the error and try invoicing again.')
END
ELSE
BEGIN
	UPDATE [Translation] Set 
		[En_Value] = 'Invoicing failed during synchronization to "{erpName}" with the message: \n {errorMessage} \n \n The invoice draft has been saved. Please correct the error and try invoicing again.',
		[No_Value] = 'Fakturering feilet under synkronisering til "{erpName}" med melding: \n {errorMessage} \n \n Fakturautkast er blitt lagret. Venligst rett opp feilen og forsøk å fakturere igjen.',
		[Po_Value] = 'Invoicing failed during synchronization to "{erpName}" with the message: \n {errorMessage} \n \n The invoice draft has been saved. Please correct the error and try invoicing again.',
		[Sw_Value] = 'Invoicing failed during synchronization to "{erpName}" with the message: \n {errorMessage} \n \n The invoice draft has been saved. Please correct the error and try invoicing again.'
	where [SectionKey] = 'invoice' AND [Key] = 'invoiceFailedDuringSyncErrorMessage'
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'withKindRegards')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'common', N'withKindRegards', N'With kind regards', N'Med vennlig hilsen', N'With kind regards', N'With kind regards')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'whOrder' AND [Key] = 'assignmentOrOrderNr')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'whOrder', N'assignmentOrOrderNr', N'Assignment/Order No.', N'Oppgave/Ordre Nr.', N'Assignment/Order No.', N'Assignment/Order No.')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'whOrder' AND [Key] = 'customerNumberAndName')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'whOrder', N'customerNumberAndName', N'Customer No./Name', N'KundeNr/Navn', N'Customer No./Name', N'Customer No./Name')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'whOrder' AND [Key] = 'deliveryAndInvoiceMarked')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'whOrder', N'deliveryAndInvoiceMarked', N'The delivery and the invoice marked', N'Leveringen og fakturaen merket', N'The delivery and the invoice marked', N'The delivery and the invoice marked')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'whOrder' AND [Key] = 'businessRegistered')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'whOrder', N'businessRegistered', N'Foretaksregisteret', N'Foretaksregisteret', N'Foretaksregisteret', N'Foretaksregisteret')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'whOrder' AND [Key] = 'supplierContact')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'whOrder', N'supplierContact', N'Suppl. Contact', N'Lev.kontakt', N'Suppl. Contact', N'Suppl. Contact')
END;
---------------------

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'next30Day')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'equipment', N'next30Day', N'Next 30 days', N'Next 30 days', N'Next 30 days', N'Next 30 days')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'next60Day')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'equipment', N'next60Day', N'Next 60 days', N'Next 60 days', N'Next 60 days', N'Next 60 days')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'labelFor')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'labelFor', N'Label for', N'Label for', N'Label for', N'Label for')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'checklist' AND [Key] = 'checkpointFormulaDescription')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'checklist', N'checkpointFormulaDescription', N'Checkpoints formula description', N'Checkpoints formula description', N'Checkpoints formula description', N'Checkpoints formula description')
END;
-----------


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'ccSheetHistory')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'ccSheetHistory', N'CCSheet history', N'Varetelling historikk', N'CCSheet history', N'CCSheet history')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ccsheet' AND [Key] = 'countedOn')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ccsheet', N'countedOn', N'Counted on', N'Counted on', N'Counted on', N'Counted on')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ccsheet' AND [Key] = 'countedBy')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ccsheet', N'countedBy', N'Counted by', N'Counted by', N'Counted by', N'Counted by')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'relateOrAddNewEquipment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'relateOrAddNewEquipment', N'Relate or add new equipment', N'Legg til eller opprett utstyr', N'Relate or add new equipment', N'Relate or add new equipment')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'notFoundCreateNew')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'notFoundCreateNew', N'Not found. Create new', N'Ikke funnet. Legg til ny', N'Not found. Create new', N'Not found. Create new')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'earningPercentage')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'earningPercentage', N'Earning %', N'Earning %', N'Earning %', N'Earning %')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'earning')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'earning', N'Earning', N'DB', N'Earning', N'Earning')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'showReportForPoweroffice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'reports', N'showReportForPoweroffice', N'Show report for Poweroffice', N'Show report for Poweroffice', N'Show report for Poweroffice', N'Show report for Poweroffice')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'lockForEditing')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'lockForEditing', N'Lock for editing', N'lås for redigering', N'Lock for editing', N'Lock for editing')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'noFilters')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'noFilters', N'No filters', N'Ufiltrert', N'No filters', N'No filters')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'relatedEquipmentDeactivateWarningMsg')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customer', N'relatedEquipmentDeactivateWarningMsg', N'Related equipment will be deactivated as well. Would you like to continue?', N'Relatert utstyr vil også bli deaktivert. Vil du fortsette?', N'Related equipment will be deactivated as well. Would you like to continue?', N'Related equipment will be deactivated as well. Would you like to continue?')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'equipmentDeleteWarningMsg')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'equipmentDeleteWarningMsg', N'Equipment will be deleted with all the history. Do you want to proceed?', N'Utstyr blir slettet. Vil du fortsette?', N'Equipment will be deleted with all the history. Do you want to proceed?', N'Equipment will be deleted with all the history. Do you want to proceed?')
END;
----------------

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'permissions' AND [Key] = 'canCreateForSuppliers')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'permissions', N'canCreateForSuppliers', N'Can create for suppliers', N'Can create for suppliers', N'Can create for suppliers', N'Can create for suppliers')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'newCorrectedInspection')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inspection', N'newCorrectedInspection', N'Correct Insp. and dates', N'Korriger datoer', N'Correct Insp. and dates', N'Correct Insp. and dates')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'newInspectionDate')
    BEGIN
        INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inspection', N'newInspectionDate', N'New inspection date', N'Ny kontrolldato', N'New inspection date', N'New inspection date')
    END
ELSE 
    BEGIN
        Update [dbo].[Translation] SET [No_Value] = 'Ny kontrolldato' where [SectionKey] = 'inspection' AND [Key] = 'newInspectionDate'
    END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'newInspectionDue')
    BEGIN
        INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inspection', N'newInspectionDue', N'New inspection due', N'Ny frist', N'New inspection due', N'New inspection due')
    END
ELSE 
    BEGIN
        Update [dbo].[Translation] SET [No_Value] = 'Ny frist' where [SectionKey] = 'inspection' AND [Key] = 'newInspectionDue'
    END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'sourceForChange')
    BEGIN
        INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inspection', N'sourceForChange', N'Source for change', N'Kontrollert av eller dokumentasjon fra', N'Source for change', N'Source for change')
    END
ELSE 
    BEGIN
        Update [dbo].[Translation] SET [No_Value] = 'Kontrollert av eller dokumentasjon fra' where [SectionKey] = 'inspection' AND [Key] = 'sourceForChange'
    END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'reasonForChange')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inspection', N'reasonForChange', N'Reason for change', N'Beskriv grunn til endring', N'Reason for change', N'Reason for change')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'lockForEditing')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'lockForEditing', N'Lock for editing', N'lås for redigering', N'Lock for editing', N'Lock for editing')
END;
----------------

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'permissions' AND [Key] = 'canCreateForSuppliers')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'permissions', N'canCreateForSuppliers', N'Can create for suppliers', N'Can create for suppliers', N'Can create for suppliers', N'Can create for suppliers')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'correction')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inspection', N'correction', N'Correction', N'Korrigert', N'Correction', N'Correction')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'newControl')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inspection', N'newControl', N'New inspection', N'Ny kontroll', N'New inspection', N'New inspection')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'whOrder' AND [Key] = 'powermecSupplierOrderNote')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'whOrder', N'powermecSupplierOrderNote', N'If there is any additional charges, please note it on the confirmation.', N'If there is any additional charges, please note it on the confirmation.', N'If there is any additional charges, please note it on the confirmation.', N'If there is any additional charges, please note it on the confirmation.')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'whOrder' AND [Key] = 'regDate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'whOrder', N'regDate', N'Reg. date', N'Reg. dato', N'Reg. date', N'Reg. date')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'whOrder' AND [Key] = 'shipmentMethod')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'whOrder', N'shipmentMethod', N'Shipment Method', N'Levereringsform', N'Shipment Method', N'Shipment Method')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'whOrder' AND [Key] = 'plannedReceiptDate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'whOrder', N'plannedReceiptDate', N'Planned Receipt Date', N'Planlagt mottaksdato', N'Planned Receipt Date', N'Planned Receipt Date')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'sendCreditNote')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'sendCreditNote', N'Send credit note', N'Send credit note', N'Send credit note', N'Send credit note')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'showOnlyRowsWithVat0')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'reports', N'showOnlyRowsWithVat0', N'Show 0 VAT rows only', N'Vis kun linjer med 0% i mva', N'Show 0 VAT rows only', N'Show 0 VAT rows only')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'tripletex' AND [Key] = 'dontSetEanOnProduct')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'tripletex', N'dontSetEanOnProduct', N'Dont set ean on product', N'Dont set ean on product', N'Dont set ean on product', N'Dont set ean on product')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'appointmentGeneralSettings')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'settings', N'appointmentGeneralSettings', N'Appointment general settings', N'Appointment general settings', N'Appointment general settings', N'Appointment general settings')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'choosePlaceHoldersForAppointmentName')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'settings', N'choosePlaceHoldersForAppointmentName', N'Choose placeholders for appointment name', N'Choose placeholders for appointment name', N'Choose placeholders for appointment name', N'Choose placeholders for appointment name')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'whOrder' AND [Key] = 'hidePrices')
    BEGIN
        INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'whOrder', N'hidePrices', N'Hide prices', N'Skjul priser', N'Hide prices', N'Hide prices')
    END
ELSE 
    BEGIN
        Update [dbo].[Translation] SET [No_Value] = 'Skjul priser' where [SectionKey] = 'whOrder' AND [Key] = 'hidePrices'
    END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'whOrder' AND [Key] = 'asPriceEnquiry')
    BEGIN
        INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'whOrder', N'asPriceEnquiry', N'As price inquiry', N'Som pris forespørsel', N'As price inquiry', N'As price inquiry')
    END
ELSE 
    BEGIN
        Update [dbo].[Translation] SET [No_Value] = 'Som pris forespørsel' where [SectionKey] = 'whOrder' AND [Key] = 'asPriceEnquiry'
    END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'warehouse' AND [Key] = 'downloadOrder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'warehouse', N'downloadOrder', N'Download order', N'Last ned ordre', N'Download order', N'Download order')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'employee' AND [Key] = 'o365')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'employee', N'o365', N'O365', N'O365', N'O365', N'O365')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'employee' AND [Key] = 'sendMailWithO365')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'employee', N'sendMailWithO365', N'Enable mail sending with O365', N'Enable mail sending with O365', N'Enable mail sending with O365', N'Enable mail sending with O365')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'proformaInvoicePdfInfo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'proformaInvoicePdfInfo', N'To print some of the products select them in the orderoverview. Otherwise all will be printed.', N'Du kan begrense hva som er med i rapporten ved å velge produkter i grunnlaget.', N'To print some of the products select them in the orderoverview. Otherwise all will be printed.', N'To print some of the products select them in the orderoverview. Otherwise all will be printed.')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integration' AND [Key] = 'syncCostAccountOnInvoice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'integration', N'syncCostAccountOnInvoice', N'Sync cost account on Invoice', N'Sync cost account on Invoice', N'Sync cost account on Invoice', N'Sync cost account on Invoice')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'includeProjectNumber')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'reports', N'includeProjectNumber', N'Include project number', N'Include project number', N'Include project number', N'Include project number')
END;

-------------

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'exVat')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'reports', N'exVat', N'exVat', N'eksMva', N'exVat', N'exVat')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'mapNavigationConfiguration')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'settings', N'mapNavigationConfiguration', N'Map navigation configuration', N'Map navigation configuration', N'Map navigation configuration', N'Map navigation configuration')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'automaticDeviceBasedMapNaigation')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'settings', N'automaticDeviceBasedMapNaigation', N'Open native map (Based on device)', N'Open native map (Based on device)', N'Open native map (Based on device)', N'Open native map (Based on device)')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'alwaysGoogleMap')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'settings', N'alwaysGoogleMap', N'Always google map', N'Always google map', N'Always google map', N'Always google map')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'approvedWithRemarks')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'approvedWithRemarks', N'Approved with remarks', N'Approved with remarks', N'Approved with remarks', N'Approved with remarks')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'approvedWithRemarksAbbr')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inspection', N'approvedWithRemarksAbbr', N'AwR', N'AwR', N'AwR', N'AwR')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'checklist' AND [Key] = 'isLabelEditable')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'checklist', N'isLabelEditable', N'Is label editable?', N'Is label editable?', N'Is label editable?', N'Is label editable?')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'checklist' AND [Key] = 'showAsTextField')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'checklist', N'showAsTextField', N'Show as Text field?', N'Show as Text field?', N'Show as Text field?', N'Show as Text field?')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'checklist' AND [Key] = 'isMainlabelEditable')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'checklist', N'isMainlabelEditable', N'Is main label editable?', N'Is main label editable?', N'Is main label editable?', N'Is main label editable?')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'noEquipmentFoundCreateNew')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'noEquipmentFoundCreateNew', N'No equipment found. Click to create new equipment', N'No equipment found. Click to create new equipment', N'Ingenting funnet. Klikk for å opprette nytt', N'No equipment found. Click to create new equipment')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'setWhenPartiallyPicked')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'setWhenPartiallyPicked', N'Use when partially picked', N'Bruk når delvis fakturert', N'Use when partially picked', N'Use when partially picked')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'setWhenPartiallyPickedMessage')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'setWhenPartiallyPickedMessage', N'If selected the order status will be used when order is partially invoiced. I.e. when some products are left to invoice.', N'Når en ordre er delvis fakturert vil denne statusen bli satt automatisk.', N'If selected the order status will be used when order is partially invoiced. I.e. when some products are left to invoice.', N'If selected the order status will be used when order is partially invoiced. I.e. when some products are left to invoice.')


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'mapNavigationConfiguration')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'settings', N'mapNavigationConfiguration', N'Map navigation configuration', N'Map navigation configuration', N'Map navigation configuration', N'Map navigation configuration')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'automaticDeviceBasedMapNaigation')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'settings', N'automaticDeviceBasedMapNaigation', N'Open native map (Based on device)', N'Open native map (Based on device)', N'Open native map (Based on device)', N'Open native map (Based on device)')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'alwaysGoogleMap')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'settings', N'alwaysGoogleMap', N'Always google map', N'Always google map', N'Always google map', N'Always google map')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'employee' AND [Key] = 'o365')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'employee', N'o365', N'O365', N'O365', N'O365', N'O365')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'employee' AND [Key] = 'sendMailWithO365')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'employee', N'sendMailWithO365', N'Enable mail sending with O365', N'Enable mail sending with O365', N'Enable mail sending with O365', N'Enable mail sending with O365')
END;
