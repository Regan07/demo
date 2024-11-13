IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoicePdf' AND [Key] = 'shipToAddress')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoicePdf', N'shipToAddress', N'Ship-to Address', N'Leveringsadresse', N'Leveringsadresse', N'Leveransadress')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoicePdf' AND [Key] = 'billToAddress')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoicePdf', N'billToAddress', N'Bill-to Address', N'Fakturaadresse', N'Fakturaadresse', N'Fakturaadress')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoicePdf' AND [Key] = 'customerNo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoicePdf', N'customerNo', N'Customer No', N'Kundenr', N'Kundenr.', N'Kundnr')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoicePdf' AND [Key] = 'orderNo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoicePdf', N'orderNo', N'Order No', N'Ordrenr', N'Ordrenr', N'Ordrenr')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoicePdf' AND [Key] = 'yourRef')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoicePdf', N'yourRef', N'Your ref', N'Deres ref', N'Deres ref', N'Er ref')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoicePdf' AND [Key] = 'ourRef')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoicePdf', N'ourRef', N'Our ref', N'Vår ref', N'Vår ref', N'Vår ref')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoicePdf' AND [Key] = 'shipmentTag')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoicePdf', N'shipmentTag', N'Shipment Tag', N'Godsmerking', N'Godsmerking', N'Godsmärke')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoicePdf' AND [Key] = 'dueDate2')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoicePdf', N'dueDate2', N'Due Date', N'Forfallsdato', N'Forfallsdato', N'Förfallodatum')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoicePdf' AND [Key] = 'interestLatePaymentFee')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoicePdf', N'interestLatePaymentFee', N'Reminder fee', N'Forsinkelsesrente', N'Forsinkelsesrente', N'Påminnelseavgift')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoicePdf' AND [Key] = 'net')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoicePdf', N'net', N'Net', N'Ex mva', N'Ex mva', N'Netto')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoicePdf' AND [Key] = 'vat')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoicePdf', N'vat', N'Vat', N'MVA', N'MVA', N'Moms')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoicePdf' AND [Key] = 'gross')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoicePdf', N'gross', N'Gross', N'Å betale', N'Å betale', N'Brutto')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoicePdf' AND [Key] = 'orgnumbershort')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoicePdf', N'orgnumbershort', N'Org.nr', N'Org.nr', N'Org.nr', N'Org.nr')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoicePdf' AND [Key] = 'vatnr')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoicePdf', N'vatnr', N'VAT-No.', N'MVA-Nr.', N'MVA-Nr.', N'VAT-Nr.')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoicePdf' AND [Key] = 'quantity')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoicePdf', N'quantity', N'Quantity', N'Antall', N'Antall', N'Antall')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoicePdf' AND [Key] = 'aprice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoicePdf', N'aprice', N'A-Price', N'A-Pris', N'A-Pris', N'A-Pris')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoicePdf' AND [Key] = 'shippingsubtext')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoicePdf', N'shippingsubtext', N'Shipping and/or packaging costs may apply.', N'Leveringsdatoen refererer til levering fra oss.', N'Leveringsdatoen refererer til levering fra oss.', N'Eventuell frakt- och/eller emballagekostnad kan tillkomma.')
END;

UPDATE [dbo].[Translation] SET [En_Value] = N'Product No / Item.Ref.No', [No_Value] = N'Produktnr / Art.Ref.Nr', [Sw_Value] = N'Produktnr / Art.Ref.Nr' WHERE [SectionKey] = 'invoice' AND [Key] = 'productNrArtNr';
UPDATE [dbo].[Translation] SET [Sw_Value] = N'Fakturadatum' WHERE [SectionKey] = 'invoice' AND [Key] = 'invoicedDate';
UPDATE [dbo].[Translation] SET [Sw_Value] = N'Fakturadatum' WHERE [SectionKey] = 'invoice' AND [Key] = 'invoiceDate';
UPDATE [dbo].[Translation] SET [En_Value] = N'Reference', [No_Value] = N'Deres ordernr', [Sw_Value] = N'Referens' WHERE [SectionKey] = 'invoicePdf' AND [Key] = 'youOrderNo';
UPDATE [dbo].[Translation] SET [Sw_Value] = N'Betalningsvillkor' WHERE [SectionKey] = 'invoice' AND [Key] = 'paymentTerm';
UPDATE [dbo].[Translation] SET [En_Value] = N'Shipment Terms', [No_Value] = N'Lev. betingelser', [Sw_Value] = N'Leveransvillkor' WHERE [SectionKey] = 'invoicePdf' AND [Key] = 'liveCondition';
UPDATE [dbo].[Translation] SET [En_Value] = N'Reminder interest', [No_Value] = N'Forsinkelsesrente', [Sw_Value] = N'Forsinkelsesrente' WHERE [SectionKey] = 'invoicePdf' AND [Key] = 'interestLatePayment';
UPDATE [dbo].[Translation] SET [En_Value] = N'Shipment Method', [No_Value] = N'Levereringsform', [Sw_Value] = N'Leveranssätt' WHERE [SectionKey] = 'invoicePdf' AND [Key] = 'formDelivery';
UPDATE [dbo].[Translation] SET [En_Value] = N'Currency Code', [No_Value] = N'Valutakode', [Sw_Value] = N'Valutakod' WHERE [SectionKey] = 'invoicePdf' AND [Key] = 'currencyCode';
UPDATE [dbo].[Translation] SET [En_Value] = N'Vat USD', [No_Value] = N'MVA NOK', [Sw_Value] = N'Moms EUR' WHERE [SectionKey] = 'invoicePdf' AND [Key] = 'mvaNok';
UPDATE [dbo].[Translation] SET [Sw_Value] = N'Summa' WHERE [SectionKey] = 'invoice' AND [Key] = 'sum';
UPDATE [dbo].[Translation] SET [Sw_Value] = N'Beskrivelse' WHERE [SectionKey] = 'invoice' AND [Key] = 'description';