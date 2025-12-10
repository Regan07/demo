IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'isForRent')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'isForRent', N'Product for rent', N'Utleieprodukt', N'Product for rent', N'Product for rent')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'isForRentTooltip')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'isForRentTooltip', N'Products can have qty in stock, but qty will not be reduced when invoiced.', N'Produkter kan ha beholdning. Lageret vil ikke bli justert ved fakturering. Ingen plukk.', N'Products can have qty in stock, but qty will not be reduced when invoiced.', N'Products can have qty in stock, but qty will not be reduced when invoiced.')
END;