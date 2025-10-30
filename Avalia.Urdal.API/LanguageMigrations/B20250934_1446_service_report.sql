
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orderReport' AND [Key] = 'yourContact')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'orderReport', N'yourContact', N'Your contact', N'Deres kontakt', N'Your contact', N'Your contact')
END;



IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orderReport' AND [Key] = 'projectLeader')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'orderReport', N'projectLeader', N'Project leader', N'Prosjektleder', N'Project leader', N'Project leader')
END;
