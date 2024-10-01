IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'addTask')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'common', N'addTask', N'Add task', N'Add task')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'addHour')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'common', N'addHour', N'Add hours', N'Add hours')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'Lead')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'layout', N'Lead', N'Lead', N'Lead')
END;

UPDATE [dbo].[Translation] SET [En_Value] = N'Add appointment for', [No_Value] = N'Ny avtale for' WHERE [SectionKey] = 'common' AND [Key] = 'addAppointment';
UPDATE [dbo].[Translation] SET [En_Value] = N'Add order', [No_Value] = N'Ny ordre' WHERE [SectionKey] = 'common' AND [Key] = 'addOrder';
UPDATE [dbo].[Translation] SET [En_Value] = N'Add hours', [No_Value] = N'Logg timer' WHERE [SectionKey] = 'common' AND [Key] = 'addHour';
UPDATE [dbo].[Translation] SET [En_Value] = N'Add task', [No_Value] = N'Ny oppgave' WHERE [SectionKey] = 'common' AND [Key] = 'addTask';