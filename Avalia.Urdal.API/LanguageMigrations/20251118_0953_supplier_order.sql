
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'whOrder' AND [Key] = 'noCurrencyOnSupplier')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'whOrder', N'noCurrencyOnSupplier', N'No currency is set on this supplier. Please set currency on supplier before creating an order.', N'No currency is set on this supplier. Please set currency on supplier before creating an order.', N'No currency is set on this supplier. Please set currency on supplier before creating an order.', N'No currency is set on this supplier. Please set currency on supplier before creating an order.')
END;
