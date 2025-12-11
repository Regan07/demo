IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'product' AND [Key] = 'showStockItemsOnly')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'product', N'showStockItemsOnly', N'Show stock products only', N'Show stock products only', N'Show stock products only',  N'Show stock products only')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'product' AND [Key] = 'showRentItemsOnly')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'product', N'showRentItemsOnly', N'Show rent products only', N'Show rent products only', N'Show rent products only',  N'Show rent products only')
END;


IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'products' AND [Key] = 'verkstedmateriell')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'products', N'Workshop material', N'verkstedmateriell', N'verkstedmateriell', N'verkstedmateriell',  N'verkstedmateriell')
END;