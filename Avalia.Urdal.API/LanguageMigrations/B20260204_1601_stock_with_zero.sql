
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'stock' AND [Key] = 'includeZeroStock')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'stock', N'includeZeroStock', N'Include 0 stock', N'Inkluder 0 i beholdning', N'Include 0 stock', N'Include 0 stock')
END;
