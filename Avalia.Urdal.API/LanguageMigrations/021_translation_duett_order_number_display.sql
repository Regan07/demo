IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integration' AND [Key] = 'duettOrderNr')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'integration', N'duettOrderNr', N'Duett Order Nr', N'Duett Ordrenr')
END;