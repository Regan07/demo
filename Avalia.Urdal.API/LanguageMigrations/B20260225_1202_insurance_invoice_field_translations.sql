IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'invoice' AND [Key] = 'deductible')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) 
    VALUES (N'invoice', N'deductible', N'Deductible amount ( Egenandel belastet kunde )', N'Egenandel belastet kunde', N'Deductible amount', N'Deductible amount')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'invoice' AND [Key] = 'vatToCustomer')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) 
    VALUES (N'invoice', N'vatToCustomer', N'VAT to customer ( MVA overfort til kunde )', N'MVA overført til kunde', N'VAT to customer', N'VAT to customer')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'invoice' AND [Key] = 'insuranceInvoiceTotal')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) 
    VALUES (N'invoice', N'insuranceInvoiceTotal', N'Insurance invoice total ( Faktureres forsikringsselskap )', N'Faktureres forsikringsselskap', N'Insurance invoice total', N'Insurance invoice total')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'invoice' AND [Key] = 'customerInvoiceTotal')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) 
    VALUES (N'invoice', N'customerInvoiceTotal', N'Customer invoice total ( Faktureres kunde )', N'Faktureres kunde', N'Customer invoice total', N'Customer invoice total')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'invoice' AND [Key] = 'orderTotalExVat')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) 
    VALUES (N'invoice', N'orderTotalExVat', N'Order total excl. VAT', N'Ordretotal ekskl. MVA', N'Order total excl. VAT', N'Order total excl. VAT')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'invoice' AND [Key] = 'customerSendMethod')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) 
    VALUES (N'invoice', N'customerSendMethod', N'Send method (customer)', N'Sendemetode (kunde)', N'Send method (customer)', N'Send method (customer)')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'invoice' AND [Key] = 'insuranceSendMethod')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) 
    VALUES (N'invoice', N'insuranceSendMethod', N'Send method (insurance company)', N'Sendemetode (forsikringsselskap)', N'Send method (insurance company)', N'Send method (insurance company)')
END;
