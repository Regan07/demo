IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'wiki' AND [Key] = 'shareLink')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'wiki', N'shareLink', N'Shareable Link', N'Shareable Link')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'wiki' AND [Key] = 'showInMainMenu')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'wiki', N'showInMainMenu', N'Show in main menu', N'Show in main menu')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'wiki' AND [Key] = 'useAsTemplate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'wiki', N'useAsTemplate', N'Use as Template', N'Use as Template')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'wiki' AND [Key] = 'share')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'wiki', N'share', N'Share', N'Share')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'wiki' AND [Key] = 'generateNewLink')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'wiki', N'generateNewLink', N'Generate new link', N'Generate new link')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'wiki' AND [Key] = 'createFromTemplate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'wiki', N'createFromTemplate', N'Create from template', N'Create from template')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'gotoMobileApp')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'common', N'gotoMobileApp', N'Go to mobile app', N'Go to mobile app')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'props' AND [Key] = 'rowsToAutoCreate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'props', N'rowsToAutoCreate', N'Rows to auto create on checklist create', N'Rows to auto create on checklist create')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'props' AND [Key] = 'showInNextRow')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'props', N'showInNextRow', N'Show in next row', N'Show in next row')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'props' AND [Key] = 'addTopSpace')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'props', N'addTopSpace', N'Add top space', N'Add top space')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'login' AND [Key] = 'sendMobileAppLink')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'login', N'sendMobileAppLink', N'Send mobile app link', N'Send mobile app link')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'warehouse' AND [Key] = 'warehouseOrderTracking')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'warehouse', N'warehouseOrderTracking', N'Warehouse order tracking history', N'Warehouse order tracking history')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'props' AND [Key] = 'enableSignature')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'props', N'enableSignature', N'Enable signature', N'Enable signature')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'props' AND [Key] = 'enableOptions')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'props', N'enableOptions', N'Enable options', N'Enable options')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'props' AND [Key] = 'enableComments')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'props', N'enableComments', N'Enable comments', N'Enable c')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'props' AND [Key] = 'enableDate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'props', N'enableDate', N'Enable date', N'Enable date')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'whOrder' AND [Key] = 'priceRequest')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'whOrder', N'priceRequest', N'Price request', N'Pris forespørsel')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'whOrder' AND [Key] = 'bestilling')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'whOrder', N'bestilling', N'Supplier order', N'Bestilling')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'packingList')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'packingList', N'Packing List', N'Packing List')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'app' AND [Key] = 'saveAll')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'app', N'saveAll', N'Save all', N'Lagre alle')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'whOrder' AND [Key] = 'supplierOrderNr')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'whOrder', N'supplierOrderNr', N'Supplier Ordernr.', N'Bestillingsnr')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'whOrder' AND [Key] = 'deliveryDate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'whOrder', N'deliveryDate', N'Delivery date', N'Leveringsdato')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'whOrder' AND [Key] = 'sumNetPrice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'whOrder', N'sumNetPrice', N'Sum price', N'Sum Netto:')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'whOrder' AND [Key] = 'vatDefault')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'whOrder', N'vatDefault', N'VAT 25%', N'MVA 25%')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'whOrder' AND [Key] = 'totalInclDefaultVat')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'whOrder', N'totalInclDefaultVat', N'Total incl.vat', N'Total inkl. mva')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'projectConfirmation')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'projectConfirmation', N'Project confirmation', N'Prosjektbekreftelse')
END;
