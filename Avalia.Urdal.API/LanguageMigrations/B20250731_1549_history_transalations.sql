Delete FROM [dbo].[Translation] WHERE [SectionKey] = 'product' AND [Key] IN ('productCreatedFromExcelImport', 'productUpdatedFromExcelImport', 'productUpdated', 'productCreated');


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'productCreatedFromExcelImport')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'productCreatedFromExcelImport', N'Product created from excel import', N'Produkt opprettet (import)', N'Product created from excel import', N'Product created from excel import')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'productUpdatedFromExcelImport')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'productUpdatedFromExcelImport', N'Product updated from excel import', N'Produkt oppdatert (import)', N'Product updated from excel import', N'Product updated from excel import')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'productCreated')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'productCreated', N'Product created', N'Produkt opprettet', N'Product created', N'Product created')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'productUpdated')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'productUpdated', N'Product updated', N'Produkt oppdatert', N'Product updated', N'Product updated')
END;