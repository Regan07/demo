IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'product' AND [Key] = 'favoriteProducts')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'product', N'favoriteProducts', N'Favorite products', N'Favoritt produkter', N'Favorite products',  N'Favorite products')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'products' AND [Key] = 'verkstedmateriell')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'products', N'verkstedmateriell', N'Verkstedmateriell', N'Verkstedmateriell', N'Verkstedmateriell',  N'Verkstedmateriell')
END;