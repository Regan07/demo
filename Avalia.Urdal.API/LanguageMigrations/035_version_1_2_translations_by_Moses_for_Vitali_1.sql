
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'whenInvoicingSetOrderStatusAsInvoiced')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) 
    VALUES (N'order', N'whenInvoicingSetOrderStatusAsInvoiced', N'Can set order to Invoiced', N'Kan endre status til Fakturert', N'Can set order to Invoiced', N'Can set order to Invoiced')
END
ELSE 
    UPDATE [dbo].[Translation] set [No_Value] = 'Kan endre status til Fakturert' WHERE [SectionKey] = 'order' AND [Key] = 'whenInvoicingSetOrderStatusAsInvoiced';

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'warehouseSettings')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) 
    VALUES (N'product', N'warehouseSettings', N'Warehouse settings', N'Lager innstillinger', N'Warehouse settings', N'Warehouse settings')
END
ELSE 
    UPDATE [dbo].[Translation] set [No_Value] = 'Lager innstillinger' WHERE [SectionKey] = 'product' AND [Key] = 'warehouseSettings';

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'importDefaultLocations')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) 
    VALUES (N'product', N'importDefaultLocations', N'Import default locations', N'Importer standard lokasjoner', N'Import default locations', N'Import default locations')
END
ELSE 
    UPDATE [dbo].[Translation] set [No_Value] = 'Importer standard lokasjoner' WHERE [SectionKey] = 'product' AND [Key] = 'importDefaultLocations';

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'exportDefaultLocations')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) 
    VALUES (N'product', N'exportDefaultLocations', N'Export default locations', N'Eksporter standard lokasjoner', N'Export default locations', N'Export default locations')
END
ELSE 
    UPDATE [dbo].[Translation] set [No_Value] = 'Eksporter standard lokasjoner' WHERE [SectionKey] = 'product' AND [Key] = 'exportDefaultLocations';

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'activeOnly')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) 
    VALUES (N'product', N'activeOnly', N'Active only', N'Kun aktive', N'Active only', N'Active only')
END
ELSE 
    UPDATE [dbo].[Translation] set [No_Value] = 'Kun aktive' WHERE [SectionKey] = 'product' AND [Key] = 'activeOnly';

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'onlyProductsWithoutDefaultLocation')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) 
    VALUES (N'product', N'onlyProductsWithoutDefaultLocation', N'Produkter uten standard lokasjon', N'Only products without default location', N'Only products without default location', N'Only products without default location')
END
ELSE 
    UPDATE [dbo].[Translation] set [No_Value] = 'Produkter uten standard lokasjon' WHERE [SectionKey] = 'product' AND [Key] = 'onlyProductsWithoutDefaultLocation';

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'production' AND [Key] = 'previous')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) 
    VALUES (N'production', N'previous', N'Previous', N'Forrige', N'Previous', N'Previous')
END
ELSE 
    UPDATE [dbo].[Translation] set [No_Value] = 'Forrige' WHERE [SectionKey] = 'production' AND [Key] = 'previous';

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'production' AND [Key] = 'next')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) 
    VALUES (N'production', N'next', N'Next', N'Neste', N'Next', N'Next')
END
ELSE 
    UPDATE [dbo].[Translation] set [No_Value] = 'Neste' WHERE [SectionKey] = 'production' AND [Key] = 'next';

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'production' AND [Key] = 'complete')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) 
    VALUES (N'production', N'complete', N'Complete', N'Fullfør', N'Complete', N'Complete')
END
ELSE 
    UPDATE [dbo].[Translation] set [No_Value] = 'Fullfør' WHERE [SectionKey] = 'production' AND [Key] = 'complete';

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'production' AND [Key] = 'product_completed')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) 
    VALUES (N'production', N'product_completed', N'Product completed', N'Produkt fullført', N'Product completed', N'Product completed')
END
ELSE 
    UPDATE [dbo].[Translation] set [No_Value] = 'Produkt fullført' WHERE [SectionKey] = 'production' AND [Key] = 'product_completed';

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'sameSerialNumberExisitsOnAnotherEquipment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) 
    VALUES (N'equipment', N'sameSerialNumberExisitsOnAnotherEquipment', N'Same serial number already exists on another', N'Serienummer er allerede registrert', N'Same serial number already exists on another', N'Same serial number already exists on another')
END
ELSE 
    UPDATE [dbo].[Translation] set [No_Value] = 'Serienummer er allerede registrert' WHERE [SectionKey] = 'equipment' AND [Key] = 'sameSerialNumberExisitsOnAnotherEquipment';

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'usage')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) 
    VALUES (N'common', N'usage', N'Usage', N'Forbruk', N'Usage', N'Usage')
END
ELSE 
    UPDATE [dbo].[Translation] set [No_Value] = 'Forbruk' WHERE [SectionKey] = 'common' AND [Key] = 'usage';