
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'warehouse' AND [Key] = 'adjustStockFor')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'warehouse', N'adjustStockFor', N'Adjust stock for {productNumber} at {locationName}', N'Juster beholdning for {productNumber} i {locationName}', N'Adjust stock for {productNumber} at {locationName}', N'Adjust stock for {productNumber} at {locationName}')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'warehouse' AND [Key] = 'newStock')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'warehouse', N'newStock', N'New stock', N'Ny beholdning', N'New stock', N'New stock')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'warehouse' AND [Key] = 'oldStock')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'warehouse', N'oldStock', N'Old stock', N'Gammel beholdning', N'Old stock', N'Old stock')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'warehouse' AND [Key] = 'unitCost')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'warehouse', N'unitCost', N'Unit cost', N'Enhetskostnad', N'Unit cost', N'Unit cost')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'warehouse' AND [Key] = 'change')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'warehouse', N'change', N'Change', N'Endring', N'Change', N'Change')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'warehouse' AND [Key] = 'noStockChange')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'warehouse', N'noStockChange', N'No change in the stock', N'No change in the stock', N'No change in the stock', N'No change in the stock')
END;
