IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'calculateBothWays')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'product', N'calculateBothWays', N'Calculate both ways', N'Beregn tur/retur', N'Calculate both ways', N'Calculate both ways')
END;