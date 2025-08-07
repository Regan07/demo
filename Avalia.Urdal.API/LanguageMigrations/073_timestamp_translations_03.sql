IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'enableTimestamp')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'enableTimestamp', N'Enable Timestamp', N'Enable Timestamp')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'timerange')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'layout', N'timerange', N'Time Range', N'Time Range')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'id')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'common', N'id', N'Id', N'Id')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'timer' AND [Key] = 'startTimer')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'timer', N'startTimer', N'Start timer', N'Start timer')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'timer' AND [Key] = 'stopTimer')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'timer', N'stopTimer', N'Stop timer', N'Stop timer')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'timer' AND [Key] = 'stoppedBySystem')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'timer', N'stoppedBySystem', N'Stopped by system', N'Stopped by system')
END;