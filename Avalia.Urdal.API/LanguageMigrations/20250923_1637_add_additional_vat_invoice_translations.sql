IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'invoice' AND [Key] = 'showAdditionalVatOnInvoiceIn')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'invoice', N'showAdditionalVatOnInvoiceIn', N'Show additional vat on invoice in', N'Vis mva i tillegg i', N'Show additional vat on invoice in', N'Show additional vat on invoice in')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'invoice' AND [Key] = 'additionalVatInvoiceTooltip')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'invoice', N'additionalVatInvoiceTooltip', N'If checked Digitool will show extra mva information on pdf invoice in selected currency. Will only be visible if invoice currency differ from currency selected here.', N'Vis MVA-informasjon i valgt valuta på PDF-faktura. Vises kun når fakturavaluta er forskjellig fra valgt valuta. PDF-mal må inneholde dette feltet.', N'If checked Digitool will show extra mva information on pdf invoice in selected currency. Will only be visible if invoice currency differ from currency selected here.', N'If checked Digitool will show extra mva information on pdf invoice in selected currency. Will only be visible if invoice currency differ from currency selected here.')
END;