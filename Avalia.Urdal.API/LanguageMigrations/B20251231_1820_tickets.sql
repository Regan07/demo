IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'openProjectLink')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'ticket', N'openProjectLink', N'OP link', N'OP link', N'OP link', N'OP link')
END;