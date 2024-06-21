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

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'POCreateTwoRecordMessage')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'customer', N'POCreateTwoRecordMessage', N'You have PowerOffice integration enabled, so this record will be creating 2 records, 1 for supplier and 1 for customer.', N'You have PowerOffice integration enabled, so this record will be creating 2 records, 1 for supplier and 1 for customer.')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'okproceed')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'common', N'okproceed', N'Ok proceed', N'Ok proceed')
END;