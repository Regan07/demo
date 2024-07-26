IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'trackingDeviceContactPerson')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'equipment', N'trackingDeviceContactPerson', N'Contact person', N'Contact person')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'trackingDeviceModel')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'equipment', N'trackingDeviceModel', N'Device model', N'Device model')
END;