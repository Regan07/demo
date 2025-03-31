
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'materialSettings')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'layout', N'materialSettings', N'Material settings', N'Materiale', N'Material settings', N'Material settings')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'materialSetting' AND [Key] = 'materials')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'materialSetting', N'materials', N'Materials', N'Materiale', N'Materials', N'Materials')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'materialSetting' AND [Key] = 'newHose')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'materialSetting', N'newHose', N'New hose', N'Ny slange', N'New hose', N'New hose')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'materialSetting' AND [Key] = 'addNewHose')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'materialSetting', N'addNewHose', N'Add new hose', N'Add new hose', N'Add new hose', N'Add new hose')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'materialSetting' AND [Key] = 'addMaterial')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'materialSetting', N'addMaterial', N'Add material', N'Add material', N'Add material', N'Add material')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'materialSetting' AND [Key] = 'updateMaterial')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'materialSetting', N'updateMaterial', N'Update material', N'Update material', N'Update material', N'Update material')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'materialSetting' AND [Key] = 'selectMaterial')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'materialSetting', N'selectMaterial', N'Select material', N'Select material', N'Select material', N'Select material')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'materialSetting' AND [Key] = 'selectHose')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'materialSetting', N'selectHose', N'Select hose', N'Select hose', N'Select hose', N'Select hose')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'materialSetting' AND [Key] = 'sleeve1')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'materialSetting', N'sleeve1', N'Sleeve1', N'Sleeve1', N'Sleeve1', N'Sleeve1')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'materialSetting' AND [Key] = 'sleeve2')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'materialSetting', N'sleeve2', N'Sleeve2', N'Sleeve2', N'Sleeve2', N'Sleeve2')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'materialSetting' AND [Key] = 'coupling1')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'materialSetting', N'coupling1', N'Coupling1', N'Coupling1', N'Coupling1', N'Coupling1')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'materialSetting' AND [Key] = 'coupling2')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'materialSetting', N'coupling2', N'Coupling2', N'Coupling2', N'Coupling2', N'Coupling2')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'materialSetting' AND [Key] = 'work')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'materialSetting', N'work', N'Work', N'Work', N'Work', N'Work')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'materialSetting' AND [Key] = 'commonLabel')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'materialSetting', N'commonLabel', N'Common label', N'Common label', N'Common label', N'Common label')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'materialSetting' AND [Key] = 'hoseLabel')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'materialSetting', N'hoseLabel', N'Hose label', N'Hose label', N'Hose label', N'Hose label')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'materialSetting' AND [Key] = 'dim')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'materialSetting', N'dim', N'Dim', N'Dim', N'Dim', N'Dim')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'materialSetting' AND [Key] = 'carbonSleeve')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'materialSetting', N'carbonSleeve', N'Carbon sleeve', N'Carbon sleeve', N'Carbon sleeve', N'Carbon sleeve')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'materialSetting' AND [Key] = 'stainlessSleeve')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'materialSetting', N'stainlessSleeve', N'Stainless sleeve', N'Stainless sleeve', N'Stainless sleeve', N'Stainless sleeve')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'code')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'code', N'Code', N'Code', N'Code', N'Code')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'homepage')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customer', N'homepage', N'Homepage', N'Hjemmeside', N'Homepage', N'Homepage')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'deviations' AND [Key] = 'location')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'deviations', N'location', N'Location', N'Lokasjon', N'Location', N'Location')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'industry')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customer', N'industry', N'Industry', N'Bransje', N'Industry', N'Industry')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'shipment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customer', N'shipment', N'Shipment', N'Transportør', N'Shipment', N'Shipment')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'state')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customer', N'state', N'State', N'Tilstand', N'State', N'State')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'paymentmethod1')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customer', N'paymentmethod1', N'Payment Method1', N'Betalingsmetode1', N'Payment Method1', N'Payment Method1')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'deliveryTerm')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'deliveryTerm', N'Delivery terms', N'Leveringsbetingelser', N'Delivery terms', N'Delivery terms')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'priceList')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customer', N'priceList', N'Price list', N'Prisliste', N'Price list', N'Price list')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'validUntil')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customer', N'validUntil', N'Valid until', N'Gyldig til', N'Valid until', N'Valid until')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'netprice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'netprice', N'Net Price', N'Nettopris', N'Net Price', N'Net Price')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'addons')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customer', N'addons', N'Addons', N'Tillegg', N'Addons', N'Addons')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'noProductGroupsFound')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customer', N'noProductGroupsFound', N'No product groups found!', N'Ingen produktgrupper funnet!', N'No product groups found!', N'No product groups found!')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'receiveCertificate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customer', N'receiveCertificate', N'Receive Certificate', N'Motta sertifikat', N'Receive Certificate', N'Receive Certificate')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'postbox')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customer', N'postbox', N'Post box', N'Postboks', N'Post box', N'Post box')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'latitude')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customer', N'latitude', N'Latitude', N'Breddegrad', N'Latitude', N'Latitude')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'longitude')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customer', N'longitude', N'Longitude', N'Lengdegrad', N'Longitude', N'Longitude')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'leadTime')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'leadTime', N'Lead time (days)', N'Lev. tid (dager)', N'Lead time (days)', N'Lead time (days)')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'hoseConfig')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'hoseConfig', N'Hose', N'Hose', N'Hose', N'Hose')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'typeForCode')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'typeForCode', N'Code for type', N'Code for type', N'Code for type', N'Code for type')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'sleeve')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'sleeve', N'Sleeve', N'Sleeve', N'Sleeve', N'Sleeve')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'coupling')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'coupling', N'Coupling', N'Coupling', N'Coupling', N'Coupling')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'hose')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'hose', N'Hose', N'Hose', N'Hose', N'Hose')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orders' AND [Key] = 'dataSheet')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'orders', N'dataSheet', N'Datasheet', N'Datablad', N'Datasheet', N'Datasheet')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'certificateReq')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'certificateReq', N'Certificate required', N'Kreves sertifikat', N'Certificate required', N'Certificate required')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'certificate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'certificate', N'Certificate', N'Sertifikat', N'Certificate', N'Certificate')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'certificate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'certificate', N'Certificate', N'Sertifikat', N'Certificate', N'Certificate')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'certificate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'certificate', N'Certificate', N'Sertifikat', N'Certificate', N'Certificate')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'supplier')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'supplier', N'Supplier', N'Leverandør', N'Supplier', N'Supplier')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'article')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'article', N'Article', N'Artikkel', N'Article', N'Article')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'tickets' AND [Key] = 'actions')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'tickets', N'actions', N'Actions', N'Handlinger', N'Actions', N'Actions')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orders' AND [Key] = 'addNewProduct')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'orders', N'addNewProduct', N'Add New Product', N'Legg til vare', N'Add New Product', N'Add New Product')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orders' AND [Key] = 'certificateInfo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'orders', N'certificateInfo', N'Certificate info', N'Certificate info', N'Certificate info', N'Certificate info')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orders' AND [Key] = 'certificateGeneratedBy')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'orders', N'certificateGeneratedBy', N'Sertifikat utstedt av', N'Sertifikat utstedt av', N'Sertifikat utstedt av', N'Sertifikat utstedt av')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orders' AND [Key] = 'certificateNo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'orders', N'certificateNo', N'Sertifikatnr', N'Sertifikatnr', N'Sertifikatnr', N'Sertifikatnr')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'certificate' AND [Key] = 'reCreate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'certificate', N'reCreate', N'Recreate', N'Generer på nytt', N'Recreate', N'Recreate')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'emailNote')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'emailNote', N'Please use comma(,) to add multiple email ids', N'Bruk komma (,) for å legge til flere e-post-ID-er', N'Please use comma(,) to add multiple email ids', N'Please use comma(,) to add multiple email ids')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'material' AND [Key] = 'carbonsteel')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'material', N'carbonsteel', N'Carbon steel', N'Carbon steel', N'Carbon steel', N'Carbon steel')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'material' AND [Key] = 'stainlesssteel')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'material', N'stainlesssteel', N'Stainless steel', N'Stainless steel', N'Stainless steel', N'Stainless steel')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'hoseLength')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'hoseLength', N'Length (mm)', N'Lengde (mm)', N'Length (mm)', N'Length (mm)')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orders' AND [Key] = 'printLabels')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'orders', N'printLabels', N'Print labels', N'Etiketter', N'Print labels', N'Print labels')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orders' AND [Key] = 'printLabels')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'orders', N'printLabels', N'Print labels', N'Etiketter', N'Print labels', N'Print labels')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orders' AND [Key] = 'stockAvailable')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'orders', N'stockAvailable', N'Stock available', N'På lager', N'Stock available', N'Stock available')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orders' AND [Key] = 'inBacklog')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'orders', N'inBacklog', N'In backlog', N'I backlog', N'In backlog', N'In backlog')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orders' AND [Key] = 'stockFilter')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'orders', N'stockFilter', N'Filter by Stock Status', N'Filter by Stock Status', N'Filter by Stock Status', N'Filter by Stock Status')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'vippsPayment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'vippsPayment', N'VIPPS payment', N'VIPPS betaling', N'VIPPS payment', N'VIPPS payment')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'vippsRegistered')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'vippsRegistered', N'Payment registered. Reference {invoiceNumber}.', N'Betaling registrert med referanse {invoiceNumber}.', N'Payment registered. Reference {invoiceNumber}.', N'Payment registered. Reference {invoiceNumber}.')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'vippsPaid')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'vippsPaid', N'Paid', N'Paid', N'Paid', N'Paid')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'cancelPayment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'cancelPayment', N'Cancel vipps payment', N'Cancel vipps payment', N'Cancel vipps payment', N'Cancel vipps payment')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'sureCancelPayment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'sureCancelPayment', N'Are you sure want to cancel this payment(s)?', N'Are you sure want to cancel this payment(s)?', N'Are you sure want to cancel this payment(s)?', N'Are you sure want to cancel this payment(s)?')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'sureCancelPayment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'sureCancelPayment', N'Are you sure want to cancel this payment(s)?', N'Are you sure want to cancel this payment(s)?', N'Are you sure want to cancel this payment(s)?', N'Are you sure want to cancel this payment(s)?')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoiceReport' AND [Key] = 'telephone')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoiceReport', N'telephone', N'Phone', N'Phone', N'Phone', N'Phone')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoiceReport' AND [Key] = 'accNo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoiceReport', N'accNo', N'Acc no', N'Acc no', N'Acc no', N'Acc no')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoiceReport' AND [Key] = 'orgNo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoiceReport', N'orgNo', N'Org. no', N'Org. no', N'Org. no', N'Org. no')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoiceReport' AND [Key] = 'orgNo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoiceReport', N'orgNo', N'Org. no', N'Org. no', N'Org. no', N'Org. no')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoiceReport' AND [Key] = 'orderNo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoiceReport', N'orderNo', N'Order no', N'Order no', N'Order no', N'Order no')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orders' AND [Key] = 'invoiceAddress')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'orders', N'invoiceAddress', N'Invoice address', N'Fakturaaddresse', N'Invoice address', N'Invoice address')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orders' AND [Key] = 'deliveryAddress')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'orders', N'deliveryAddress', N'Delivery address', N'Leveringsadresse', N'Delivery address', N'Delivery address')
END
    UPDATE [dbo].[Translation] SET [No_Value] = 'Leveringsadresse' where [SectionKey] = 'orders' AND [Key] = 'deliveryAddress';

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoiceReport' AND [Key] = 'invoiceDate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoiceReport', N'invoiceDate', N'Invoice date', N'Fakturadato', N'Invoice date', N'Invoice date')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'delivery')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customer', N'delivery', N'Delivery', N'Delivery', N'Delivery', N'Delivery')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoiceReport' AND [Key] = 'mobile')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoiceReport', N'mobile', N'Mobile', N'Mobile', N'Mobile', N'Mobile')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoiceReport' AND [Key] = 'paymentDeadline')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoiceReport', N'paymentDeadline', N'Payment deadline', N'Betalingsfrist', N'Payment deadline', N'Payment deadline')
END
   UPDATE [dbo].[Translation] SET [No_Value] = 'Betalingsfrist' where [SectionKey] = 'invoiceReport' AND [Key] = 'paymentDeadline';

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orders' AND [Key] = 'deliveryTerms')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'orders', N'deliveryTerms', N'Delivery Terms', N'Delivery Terms', N'Delivery Terms', N'Delivery Terms')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'accountnumber')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customer', N'accountnumber', N'Account number', N'Kontonummer', N'Account number', N'Account number')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'xledger')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'xledger', N'xLedger', N'xLedger', N'xLedger', N'xLedger')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'factoring')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'factoring', N'Factoring', N'Factoring', N'Factoring', N'Factoring')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'paymentmethod' AND [Key] = 'add')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'paymentmethod', N'add', N'Add Paymentmethod', N'Add Paymentmethod', N'Add Paymentmethod', N'Add Paymentmethod')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'paymentmethod' AND [Key] = 'update')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'paymentmethod', N'update', N'Update Paymentmethod', N'Update Paymentmethod', N'Update Paymentmethod', N'Update Paymentmethod')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'paymentmethodbank' AND [Key] = 'add')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'paymentmethodbank', N'add', N'Add Payment bank detail', N'Add Payment bank detail', N'Add Payment bank detail', N'Add Payment bank detail')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'paymentmethodbank' AND [Key] = 'update')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'paymentmethodbank', N'update', N'Update Payment bank detail', N'Update Payment bank detail', N'Update Payment bank detail', N'Update Payment bank detail')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'paymentMethod1Bank')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'settings', N'paymentMethod1Bank', N'Payment method1 bank', N'Payment method1 bank', N'Payment method1 bank', N'Payment method1 bank')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'deliveryTerm' AND [Key] = 'add')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'deliveryTerm', N'add', N'Add delivery term', N'Add delivery term', N'Add delivery term', N'Add delivery term')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'deliveryTerm' AND [Key] = 'update')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'deliveryTerm', N'update', N'Update delivery term', N'Update delivery term', N'Update delivery term', N'Update delivery term')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'paymentmethod')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'settings', N'paymentmethod', N'Payment method', N'Payment method', N'Payment method', N'Payment method')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'potentialCustomer')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customer', N'potentialCustomer', N'Potential customer', N'Potential customer', N'Potential customer', N'Potential customer')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'buyingCustomer')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customer', N'buyingCustomer', N'Buying customer', N'Buying customer', N'Buying customer', N'Buying customer')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'norwegianLoc')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customer', N'norwegianLoc', N'Norwegian', N'Norwegian', N'Norwegian', N'Norwegian')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'foreign')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customer', N'foreign', N'Foreign', N'Foreign', N'Foreign', N'Foreign')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'industries')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customer', N'industries', N'Industries', N'Bransjer', N'Industries', N'Industries')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orders' AND [Key] = 'storeSales')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'orders', N'storeSales', N'Store sales', N'Salg i butikk', N'Store sales', N'Store sales')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'probability')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'probability', N'Probability', N'Sannsynlighet', N'Probability', N'Probability')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'createdFrom')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'createdFrom', N'Created from', N'Opprettet fra', N'Created from', N'Created from')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'exportedSuccess')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'exportedSuccess', N'Exported successfully!', N'Exported successfully!', N'Exported successfully!', N'Exported successfully!')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'pickedDate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'pickedDate', N'Picked date', N'Picked date', N'Picked date', N'Picked date')
END
     UPDATE [dbo].[Translation] SET [No_Value] = 'Plukket' where [SectionKey] = 'order' AND [Key] = 'pickedDate';

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'deliveredQty')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'deliveredQty', N'Delivered', N'Delivered', N'Delivered', N'Delivered')
END
   UPDATE [dbo].[Translation] SET [No_Value] = 'Levert' where [SectionKey] = 'order' AND [Key] = 'deliveredQty';

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'factoringText')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'factoringText', N'Factoring default text', N'Factoring default text', N'Factoring default text', N'Factoring default text')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'enableHose')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'admin', N'enableHose', N'Enable hose generation', N'Enable hose generation', N'Enable hose generation', N'Enable hose generation')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'enableCertificate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'admin', N'enableCertificate', N'Enable certificate generation', N'Enable certificate generation', N'Enable certificate generation', N'Enable certificate generation')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'enableVippsPayment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'admin', N'enableVippsPayment', N'Enable VIPPS payment', N'Enable VIPPS payment', N'Enable VIPPS payment', N'Enable VIPPS payment')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'enablePaymentMethod1')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'admin', N'enablePaymentMethod1', N'Enable payment method1', N'Enable payment method1', N'Enable payment method1', N'Enable payment method1')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'enableOrderProductOnList')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'admin', N'enableOrderProductOnList', N'View orderproduct order on list', N'View orderproduct order on list', N'View orderproduct order on list', N'View orderproduct order on list')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'enableOfferProbability')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'admin', N'enableOfferProbability', N'Enable offer probability', N'Enable offer probability', N'Enable offer probability', N'Enable offer probability')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'enableSupplierAddon')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'admin', N'enableSupplierAddon', N'Enable supplier addon', N'Enable supplier addon', N'Enable supplier addon', N'Enable supplier addon')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'enableCustomerNetPrice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'admin', N'enableCustomerNetPrice', N'Enable customer netprice', N'Enable customer netprice', N'Enable customer netprice', N'Enable customer netprice')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'enableLabelGeneration')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'admin', N'enableLabelGeneration', N'Enable label generation', N'Enable label generation', N'Enable label generation', N'Enable label generation')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'factoring' AND [Key] = 'factoringSG')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'factoring', N'factoringSG', N'Factoring SG', N'Factoring SG', N'Factoring SG', N'Factoring SG')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'factoring' AND [Key] = 'soapURL')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'factoring', N'soapURL', N'SOAP Url', N'SOAP Url', N'SOAP Url', N'SOAP Url')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'factoring' AND [Key] = 'soapAction')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'factoring', N'soapAction', N'SOAP Action', N'SOAP Action', N'SOAP Action', N'SOAP Action')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'factoring' AND [Key] = 'soapAuthCode')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'factoring', N'soapAuthCode', N'SOAP Auth Code', N'SOAP Auth Code', N'SOAP Auth Code', N'SOAP Auth Code')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'factoring' AND [Key] = 'soapClientId')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'factoring', N'soapClientId', N'SOAP ClientId', N'SOAP ClientId', N'SOAP ClientId', N'SOAP ClientId')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'turnoverReport' AND [Key] = 'groupby')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'turnoverReport', N'groupby', N'Group by', N'Group by', N'Group by', N'Group by')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'turnoverReport' AND [Key] = 'groupbyYear')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'turnoverReport', N'groupbyYear', N'Group by year', N'Grupper per år', N'Group by year', N'Group by year')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'turnoverReport' AND [Key] = 'groupbyMonth')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'turnoverReport', N'groupbyMonth', N'Group by month', N'Grupper per måned', N'Group by month', N'Group by month')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'turnoverReport' AND [Key] = 'groupbyCustomer')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'turnoverReport', N'groupbyCustomer', N'Group by customer', N'Grupper per kunde', N'Group by customer', N'Group by customer')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'turnOverReport')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'reports', N'turnOverReport', N'Turnover report', N'Turnover report', N'Turnover report', N'Turnover report')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'dashboard' AND [Key] = 'topCustomers')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'dashboard', N'topCustomers', N'Top customers', N'Top customers', N'Top customers', N'Top customers')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'dashboard' AND [Key] = 'storeVsWeb')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'dashboard', N'storeVsWeb', N'Store vs Web', N'Butikk vs Nett', N'Store vs Web', N'Store vs Web')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orders' AND [Key] = 'store')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'orders', N'store', N'Store', N'Butikk', N'Store', N'Store')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orders' AND [Key] = 'web')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'orders', N'web', N'Web', N'Nett', N'Web', N'Web')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orders' AND [Key] = 'totalInvoiced')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'orders', N'totalInvoiced', N'Total invoiced', N'Totalt fakturert', N'Total invoiced', N'Total invoiced')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orders' AND [Key] = 'totalOrders')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'orders', N'totalOrders', N'Total Orders', N'Totalt ordrer', N'Total Orders', N'Total Orders')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'enableStoreSales')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'admin', N'enableStoreSales', N'Enable store sales', N'Enable store sales', N'Enable store sales', N'Enable store sales')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'dashboard' AND [Key] = 'turnover')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'dashboard', N'turnover', N'Turnover', N'Turnover', N'Turnover', N'Turnover')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoiceSettings' AND [Key] = 'statusOfBankDetails')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoiceSettings', N'statusOfBankDetails', N'The payment method is enabled, and the banking details are configured <a href="/paymentmethod_bank_settings">here</a>.', N'The payment method is enabled, and the banking details are configured <a href="/paymentmethod_bank_settings">here</a>.', N'The payment method is enabled, and the banking details are configured <a href="/paymentmethod_bank_settings">here</a>.', N'The payment method is enabled, and the banking details are configured <a href="/paymentmethod_bank_settings">here</a>.')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'shopify')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'layout', N'shopify', N'Shopify', N'Shopify', N'Shopify', N'Shopify')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'shopify' AND [Key] = 'collections')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'shopify', N'collections', N'Collections', N'Collections', N'Collections', N'Collections')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'shopify' AND [Key] = 'isPublished')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'shopify', N'isPublished', N'Is published', N'Is published', N'Is published', N'Is published')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'shopify' AND [Key] = 'publishedAt')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'shopify', N'publishedAt', N'Published at', N'Published at', N'Published at', N'Published at')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'shopify' AND [Key] = 'addCollection')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'shopify', N'addCollection', N'Add shopify collection', N'Add shopify collection', N'Add shopify collection', N'Add shopify collection')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'shopify' AND [Key] = 'updateCollection')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'shopify', N'updateCollection', N'Update shopify collection', N'Update shopify collection', N'Update shopify collection', N'Update shopify collection')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'shopify' AND [Key] = 'image')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'shopify', N'image', N'Image', N'Image', N'Image', N'Image')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'shopify' AND [Key] = 'shopUrl')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'shopify', N'shopUrl', N'Shop URL', N'Shop URL', N'Shop URL', N'Shop URL')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'shopify' AND [Key] = 'accessToken')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'shopify', N'accessToken', N'Access token', N'Access token', N'Access token', N'Access token')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'document' AND [Key] = 'isFirstPicture')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'document', N'isFirstPicture', N'Is first picture', N'Is first picture', N'Is first picture', N'Is first picture')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'document' AND [Key] = 'syncToShopify')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'document', N'syncToShopify', N'Sync to shopify', N'Sync to shopify', N'Sync to shopify', N'Sync to shopify')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'confirmationReport' AND [Key] = 'productNo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'confirmationReport', N'productNo', N'Product No.', N'Produktnr.', N'Product No.', N'Product No.')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'confirmationReport' AND [Key] = 'price')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'confirmationReport', N'price', N'Price', N'Pris', N'Price', N'Price')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'confirmationReport' AND [Key] = 'total')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'confirmationReport', N'total', N'Total', N'Total', N'Total', N'Total')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'confirmationReport' AND [Key] = 'totalExVat')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'confirmationReport', N'totalExVat', N'Total Ex VAT', N'Totalt eks mva', N'Total Ex VAT', N'Total Ex VAT')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'confirmationReport' AND [Key] = 'totalVat')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'confirmationReport', N'totalVat', N'Total VAT', N'Totalt mva', N'Total VAT', N'Total VAT')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'confirmationReport' AND [Key] = 'totalSum')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'confirmationReport', N'totalSum', N'Total Sum (Currency)', N'Sum totalt (Valuta)', N'Total Sum (Currency)', N'Total Sum (Currency)')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'confirmationReport' AND [Key] = 'offerNumber')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'confirmationReport', N'offerNumber', N'Offer Number', N'Tilbudsnummer', N'Offer Number', N'Offer Number')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'confirmationReport' AND [Key] = 'offerDate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'confirmationReport', N'offerDate', N'Offer date', N'Tilbudsdato', N'Offer date', N'Offer date')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'confirmationReport' AND [Key] = 'deliveryDate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'confirmationReport', N'deliveryDate', N'Delivery date', N'Forsendelsesdato', N'Delivery date', N'Delivery date')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'confirmationReport' AND [Key] = 'shipment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'confirmationReport', N'shipment', N'Shipment', N'Forsendelsesmåte', N'Shipment', N'Shipment')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'confirmationReport' AND [Key] = 'paymentTerms')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'confirmationReport', N'paymentTerms', N'Payment terms', N'Bet. betingelser', N'Payment terms', N'Payment terms')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'confirmationReport' AND [Key] = 'deliveryTerms')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'confirmationReport', N'deliveryTerms', N'Delivery terms', N'Leveringsbetingelser', N'Delivery terms', N'Delivery terms')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'confirmationReport' AND [Key] = 'orderConfirmation')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'confirmationReport', N'orderConfirmation', N'Order confirmation', N'Ordrebekreftelse', N'Order confirmation', N'Order confirmation')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoiceReport' AND [Key] = 'ourRef')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoiceReport', N'ourRef', N'Our ref', N'Vår ref', N'Our ref', N'Our ref')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoiceReport' AND [Key] = 'yourRef')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoiceReport', N'yourRef', N'Your ref', N'Deres ref', N'Your ref', N'Your ref')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoiceReport' AND [Key] = 'yourContact')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoiceReport', N'yourContact', N'Your contact', N'Deres Kontakt', N'Your contact', N'Your contact')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoiceReport' AND [Key] = 'betBet')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoiceReport', N'betBet', N'P. terms', N'Bet.bet.', N'P. terms', N'P. terms')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoiceReport' AND [Key] = 'levBet')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoiceReport', N'levBet', N'D. terms', N'Lev.bet', N'D. terms', N'D. terms')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoiceReport' AND [Key] = 'customerNo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoiceReport', N'customerNo', N'Cust no', N'Kunde nr', N'Cust no', N'Cust no')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoiceReport' AND [Key] = 'amountToPay')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoiceReport', N'amountToPay', N'Amount to pay', N'Beløp å betale', N'Amount to pay', N'Amount to pay')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoiceReport' AND [Key] = 'dueDate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoiceReport', N'dueDate', N'Due Date', N'Forfall', N'Due Date', N'Due Date')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoiceReport' AND [Key] = 'email')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoiceReport', N'email', N'Email', N'Epost', N'Email', N'Email')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoiceReport' AND [Key] = 'line')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoiceReport', N'line', N'Number', N'Nummer', N'Number', N'Number')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoiceReport' AND [Key] = 'productDescription')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoiceReport', N'productDescription', N'Product description', N'Produkt beskrivelse', N'Product description', N'Product description')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoiceReport' AND [Key] = 'sum')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoiceReport', N'sum', N'Sum', N'Sum', N'Sum', N'Sum')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoiceReport' AND [Key] = 'vat')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoiceReport', N'vat', N'VAT', N'MVA', N'VAT', N'VAT')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoiceReport' AND [Key] = 'roundOff')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoiceReport', N'roundOff', N'Round off', N'Avrund', N'Round off', N'Round off')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoiceReport' AND [Key] = 'qty')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoiceReport', N'qty', N'Qty', N'Stk', N'Qty', N'Qty')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoiceReport' AND [Key] = 'totalExVat')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoiceReport', N'totalExVat', N'Total Ex VAT', N'Totalt eks mva', N'Total Ex VAT', N'Total Ex VAT')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'confirmationReport' AND [Key] = 'packList')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'confirmationReport', N'packList', N'Packing list', N'Pakkseddel', N'Packing list', N'Packing list')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'confirmationReport' AND [Key] = 'commercialInvoice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'confirmationReport', N'commercialInvoice', N'Commercial Invoice', N'Commercial Inv.', N'Commercial Invoice', N'Commercial Invoice')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'products' AND [Key] = 'isHosePackage')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'products', N'isHosePackage', N'Is hose package', N'Is hose package', N'Is hose package', N'Is hose package')
END;