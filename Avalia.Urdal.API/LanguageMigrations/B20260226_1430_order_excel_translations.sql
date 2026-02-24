
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'formattedDescription')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'order', N'formattedDescription', N'Formatted Description', N'Formattert beskrivelse', N'Formatted Description', N'Formatted Description')
END;



IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'formattedTasksPerformed')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'order', N'formattedTasksPerformed', N'Formatted Task performed', N'Formattert utført', N'Formatted Task performed', N'Formatted Task performed')
END;
