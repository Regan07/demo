IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integrations' AND [Key] = 'duettOrderNumber')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'integrations', N'duettOrderNumber', N'Duett ordernr.', N'Duett ordernr.', N'Duett ordernr.', N'Duett ordernr.')
END;
