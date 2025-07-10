
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'price')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'price', N'Price', N'Price', N'Price', N'Price')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'info')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'info', N'Info', N'Info', N'Info', N'Info')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'productCreatedFromExcelImport')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'productCreatedFromExcelImport', N'Product created from excel import', N'Product created from excel import', N'Product created from excel import', N'Product created from excel import')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'productUpdatedFromExcelImport')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'productUpdatedFromExcelImport', N'Product updated from excel import', N'Product updated from excel import', N'Product updated from excel import', N'Product updated from excel import')
END;