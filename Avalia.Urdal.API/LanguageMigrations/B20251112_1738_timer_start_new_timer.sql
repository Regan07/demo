IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'timer' AND [Key] = 'startNewTimer')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'timer', N'startNewTimer', N'Start new timer', N'Start klokka', N'Start new timer', N'Start new timer')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'timer' AND [Key] = 'stopTimerforOrder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'timer', N'stopTimerforOrder', N'Timer will be stopped for order {name}', N'Klokka vil stoppe for ordre {name}', N'Timer will be stopped for order {name}', N'Timer will be stopped for order {name}')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'timer' AND [Key] = 'start')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'timer', N'start', N'Start', N'Start', N'Start', N'Start')
END;
