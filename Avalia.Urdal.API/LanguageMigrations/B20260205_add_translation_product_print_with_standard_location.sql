IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'printWithStandardLocation')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'printWithStandardLocation', N'With Standard location', N'Med standard lokasjon', N'With Standard location', N'With Standard location')
END;
GO
