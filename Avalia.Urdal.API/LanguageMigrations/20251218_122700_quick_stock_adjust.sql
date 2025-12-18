IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'warehouse' AND [Key] = 'selectWarehouse')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'warehouse', N'selectWarehouse', N'Select warehouse', N'Velg lager', N'Select warehouse', N'Select warehouse')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'warehouse' AND [Key] = 'selectLocation')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'warehouse', N'selectLocation', N'Select location', N'Velg lokasjon', N'Select location', N'Select location')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'warehouse' AND [Key] = 'selectBatch')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'warehouse', N'selectBatch', N'Select batch', N'Velg batch', N'Select batch', N'Select batch')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'warehouse' AND [Key] = 'adjustStockForProduct')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'warehouse', N'adjustStockForProduct', N'Adjust stock for product {productNumber}', N'Juster beholdning for {productNumber}', N'Adjust stock for product {productNumber}', N'Adjust stock for product {productNumber}')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'warehouse' AND [Key] = 'noLocationsInWarehouse')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'warehouse', N'noLocationsInWarehouse', N'No locations in warehouse', N'Ingen lokasjoner i lager', N'No locations in warehouse', N'No locations in warehouse')
END;
