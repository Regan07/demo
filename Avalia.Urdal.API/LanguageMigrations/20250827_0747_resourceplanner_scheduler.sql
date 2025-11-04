
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'useSchedulerCalendarByDefault')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'admin', N'useSchedulerCalendarByDefault', N'Use scheduler view by default', N'Use scheduler view by default', N'Use scheduler view by default', N'Use scheduler view by default')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'portalinfo' AND [Key] = 'useSchedulerCalendarByDefault')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'portalinfo', N'useSchedulerCalendarByDefault', N'Use scheduler view by default', N'Use scheduler view by default', N'Use scheduler view by default', N'Use scheduler view by default')
END;