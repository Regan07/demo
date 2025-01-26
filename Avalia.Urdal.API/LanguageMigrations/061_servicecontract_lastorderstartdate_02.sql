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

UPDATE [dbo].[Translation] SET 
    [En_Value] = N'Last order',
    [Po_Value] = N'Last order',
    [Sw_Value] = N'Last order',
    [No_Value] = N'Siste ordre'
WHERE [SectionKey] = 'servicecontract' AND [Key] = 'lastorderstartdate';

UPDATE [dbo].[Translation] SET 
    [En_Value] = N'Last order from',
    [Po_Value] = N'Last order from',
    [Sw_Value] = N'Last order from',
    [No_Value] = N'Siste ordre fra'
WHERE [SectionKey] = 'servicecontract' AND [Key] = 'lastorderstartdatefrom';

UPDATE [dbo].[Translation] SET 
    [En_Value] = N'Last order to',
    [Po_Value] = N'Last order to',
    [Sw_Value] = N'Last order to',
    [No_Value] = N'Siste ordre til'
WHERE [SectionKey] = 'servicecontract' AND [Key] = 'lastorderstartdateto';