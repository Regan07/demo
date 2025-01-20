IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'servicecontract' AND [Key] = 'lastorderstartdate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'servicecontract', N'lastorderstartdate', N'Last order start date', N'Last order start date', N'Last order start date', N'Last order start date')
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'servicecontract' AND [Key] = 'lastorderstartdatefrom')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'servicecontract', N'lastorderstartdatefrom', N'Last order start date', N'Last order start date', N'Last order start date', N'Last order start date')
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'servicecontract' AND [Key] = 'lastorderstartdateto')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'servicecontract', N'lastorderstartdateto', N'Last order start date from', N'Last order start date to', N'Last order start date', N'Last order start date')
END