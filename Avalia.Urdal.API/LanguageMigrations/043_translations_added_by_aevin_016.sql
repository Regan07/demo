IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'loggedHours')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'loggedHours', N'Logged hours', N'Timerapport')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'uninvoicedOnly')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'uninvoicedOnly', N'Uninvoiced only', N'Kun ufakturerte')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'saveToSharepoint')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'saveToSharepoint', N'Save to Sharepoint', N'Save to Sharepoint')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'loggedHourdownload')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'loggedHourdownload', N'Download', N'Last ned')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'loggedHourdownloadAndSave')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'loggedHourdownloadAndSave', N'Download & Save', N'Last ned og lagre')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'showOnSeparateTab')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'common', N'showOnSeparateTab', N'Show on separate tab', N'Show on separate tab')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'timer' AND [Key] = 'rejected')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'timer', N'rejected', N'Rejected', N'Rejected')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'resourcePlanner' AND [Key] = 'showProjectNumber')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'resourcePlanner', N'showProjectNumber', N'Show project number on resource planner', N'Show project number on resource planner')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'project' AND [Key] = 'keepCreateOrderEnabled')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'project', N'keepCreateOrderEnabled', N'Keep "Create order" enabled by default', N'Keep "Create order" enabled by default')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'project' AND [Key] = 'keepAutoImportSupplierInvoice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'project', N'keepAutoImportSupplierInvoice', N'Keep "Auto supplier import invoices" enabled by default', N'Keep "Auto supplier import invoices" enabled by default')
END;

<<<<<<<< HEAD:Avalia.Urdal.API/LanguageMigrations/043_translations_added_by_aevin_015.sql
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'inclVat')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'product', N'inclVat', N'Incl. VAT', N'Inkl. MVA')
========
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'simplifiedEquipmentInfo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'equipment', N'simplifiedEquipmentInfo', N'Simplified equipment info', N'Simplified equipment info')
>>>>>>>> 330df05f73dcdda5fbcb783ae217cf38d72b74e7:Avalia.Urdal.API/LanguageMigrations/043_translations_added_by_aevin_016.sql
END;