IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'calendar' AND [Key] = 'showAbsenceType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'calendar', N'showAbsenceType', N'Show absence type', N'Show absence type', N'Show absence type', N'Show absence type')
END;