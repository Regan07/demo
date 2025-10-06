
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'calendar' AND [Key] = 'calendarSettings')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'calendar', N'calendarSettings', N'Calendar settings', N'Calendar settings', N'Calendar settings', N'Calendar settings')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'calendar' AND [Key] = 'setSchedulerMainWorkHours')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'calendar', N'setSchedulerMainWorkHours', N'Set scheduler main work hours', N'Set scheduler main work hours', N'Set scheduler main work hours', N'Set scheduler main work hours')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'calendar' AND [Key] = 'mainWorkHourStart')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'calendar', N'mainWorkHourStart', N'Main work hour start', N'Main work hour start', N'Main work hour start', N'Main work hour start')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'calendar' AND [Key] = 'mainWorkHourEnd')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'calendar', N'mainWorkHourEnd', N'Main work hour end', N'Main work hour end', N'Main work hour end', N'Main work hour end')
END;
 