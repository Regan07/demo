IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'norfloReport' AND [Key] = 'ourRef')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'norfloReport', N'ourRef', N'Our ref', N'Our ref', N'Our ref', N'Our ref')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'norfloReport' AND [Key] = 'deliveryTerms')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'norfloReport', N'deliveryTerms', N'Delivery terms', N'Delivery terms', N'Delivery terms', N'Delivery terms')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'norfloReport' AND [Key] = 'productDescription')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'norfloReport', N'productDescription', N'Product description', N'Product description', N'Product description', N'Product description')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'norfloReport' AND [Key] = 'unit')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'norfloReport', N'unit', N'Unit', N'Unit', N'Unit', N'Unit')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'norfloReport' AND [Key] = 'qty')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'norfloReport', N'qty', N'Qty.', N'Qty.', N'Qty.', N'Qty.')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'norfloReport' AND [Key] = 'unitPrice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'norfloReport', N'unitPrice', N'Unit price', N'Unit price', N'Unit price', N'Unit price')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'norfloReport' AND [Key] = 'total')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'norfloReport', N'total', N'Total', N'Total', N'Total', N'Total')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'norfloReport' AND [Key] = 'deliveryAddress')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'norfloReport', N'deliveryAddress', N'Delivery address', N'Delivery address', N'Delivery address', N'Delivery address')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'norfloReport' AND [Key] = 'order')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'norfloReport', N'order', N'Order', N'Order', N'Order', N'Order')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'norfloReport' AND [Key] = 'orderNo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'norfloReport', N'orderNo', N'Order No', N'Order No', N'Order No', N'Order No')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'norfloReport' AND [Key] = 'date')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'norfloReport', N'date', N'Date', N'Date', N'Date', N'Date')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'norfloReport' AND [Key] = 'customerNo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'norfloReport', N'customerNo', N'Customer No', N'Customer No', N'Customer No', N'Customer No')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'norfloReport' AND [Key] = 'offer')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'norfloReport', N'offer', N'Offer', N'Offer', N'Offer', N'Offer')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'norfloReport' AND [Key] = 'description')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'norfloReport', N'description', N'Description', N'Description', N'Description', N'Description')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'norfloReport' AND [Key] = 'totalPrice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'norfloReport', N'totalPrice', N'Total price', N'Total price', N'Total price', N'Total price')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'norfloReport' AND [Key] = 'deliveryDate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'norfloReport', N'deliveryDate', N'Delivery Date', N'Delivery Date', N'Delivery Date', N'Delivery Date')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'norfloReport' AND [Key] = 'offerNo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'norfloReport', N'offerNo', N'Offer No', N'Offer No', N'Offer No', N'Offer No')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'norfloReport' AND [Key] = 'deliveryNote')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'norfloReport', N'deliveryNote', N'Delivery note', N'Delivery note', N'Delivery note', N'Delivery note')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'norfloReport' AND [Key] = 'shippingDate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'norfloReport', N'shippingDate', N'Shipping date', N'Shipping date', N'Shipping date', N'Shipping date')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'norfloReport' AND [Key] = 'yourRef')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'norfloReport', N'yourRef', N'Your ref.', N'Your ref.', N'Your ref.', N'Your ref.')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'norfloReport' AND [Key] = 'partNo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'norfloReport', N'partNo', N'Part. no', N'Part. no', N'Part. no', N'Part. no')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'norfloReport' AND [Key] = 'qtyPurchased')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'norfloReport', N'qtyPurchased', N'Qty. purchased', N'Qty. purchased', N'Qty. purchased', N'Qty. purchased')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'norfloReport' AND [Key] = 'delivery')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'norfloReport', N'delivery', N'Delivery', N'Delivery', N'Delivery', N'Delivery')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'norfloReport' AND [Key] = 'invoice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'norfloReport', N'invoice', N'Invoice', N'Invoice', N'Invoice', N'Invoice')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'norfloReport' AND [Key] = 'vat')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'norfloReport', N'vat', N'VAT', N'VAT', N'VAT', N'VAT')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'norfloReport' AND [Key] = 'rounding')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'norfloReport', N'rounding', N'Rounding', N'Rounding', N'Rounding', N'Rounding')
END;
