
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'timer' AND [Key] = 'stopTimerConfirm')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'timer', N'stopTimerConfirm', N'Stop timer confirmation', N'Stop timer confirmation', N'Stop timer confirmation', N'Stop timer confirmation')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'timer' AND [Key] = 'stopTimer')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'timer', N'stopTimer', N'Stop timer', N'Stop timer', N'Stop timer', N'Stop timer')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'timer' AND [Key] = 'selectWorkType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'timer', N'selectWorkType', N'Select work type', N'Select work type', N'Select work type', N'Select work type')
END;