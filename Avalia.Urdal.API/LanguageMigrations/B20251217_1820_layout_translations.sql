IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'stock')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'layout', N'stock', N'Stock', N'Lager', N'Stock', N'Stock')
END;