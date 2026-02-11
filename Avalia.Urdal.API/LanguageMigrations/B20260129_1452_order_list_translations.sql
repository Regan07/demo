
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'unInvoicedTotalExVat')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'order', N'unInvoicedTotalExVat', N'Uninvoiced Total Ex VAT', N'Ufakturert totalt eks .MVA', N'Uninvoiced Total Ex VAT', N'Uninvoiced Total Ex VAT')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'unInvoicedTotalInclVat')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'order', N'unInvoicedTotalInclVat', N'Uninvoiced Total Incl VAT', N'Ufakturert totalt inkl .MVA', N'Uninvoiced Total Incl VAT', N'Uninvoiced Total Incl VAT')
END;