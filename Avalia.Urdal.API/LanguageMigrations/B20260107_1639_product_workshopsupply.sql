IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'workshopSupply')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'product', N'workshopSupply', N'Workshop supplies', N'Verkstedmateriell', N'Workshop supplies', N'Workshop supplies')
END;