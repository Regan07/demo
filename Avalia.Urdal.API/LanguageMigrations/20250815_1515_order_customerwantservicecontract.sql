
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'customerwantservicecontract')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'customerwantservicecontract', N'Customer want a servicecontract', N'Customer want a servicecontract', N'Customer want a servicecontract', N'Customer want a servicecontract')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'servicecontractmonth')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'servicecontractmonth', N'Service contract months', N'Service contract months', N'Service contract months', N'Service contract months')
END;