-- Months translations
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'months' AND [Key] = 'january')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'months', N'january', N'January', N'January', N'January', N'January')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'months' AND [Key] = 'february')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'months', N'february', N'February', N'February', N'February', N'February')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'months' AND [Key] = 'march')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'months', N'march', N'March', N'March', N'March', N'March')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'months' AND [Key] = 'april')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'months', N'april', N'April', N'April', N'April', N'April')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'months' AND [Key] = 'may')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'months', N'may', N'May', N'May', N'May', N'May')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'months' AND [Key] = 'june')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'months', N'june', N'June', N'June', N'June', N'June')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'months' AND [Key] = 'july')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'months', N'july', N'July', N'July', N'July', N'July')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'months' AND [Key] = 'august')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'months', N'august', N'August', N'August', N'August', N'August')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'months' AND [Key] = 'september')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'months', N'september', N'September', N'September', N'September', N'September')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'months' AND [Key] = 'october')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'months', N'october', N'October', N'October', N'October', N'October')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'months' AND [Key] = 'november')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'months', N'november', N'November', N'November', N'November', N'November')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'months' AND [Key] = 'december')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'months', N'december', N'December', N'December', N'December', N'December')
END;
