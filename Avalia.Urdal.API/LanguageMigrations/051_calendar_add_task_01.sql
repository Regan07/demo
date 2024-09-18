IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'addTask')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'common', N'addTask', N'Add task', N'Add task')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'addHour')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'common', N'addHour', N'Add hours', N'Add hours')
END;