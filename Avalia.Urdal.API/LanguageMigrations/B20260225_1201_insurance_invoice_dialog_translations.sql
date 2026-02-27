IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'invoice' AND [Key] = 'insuranceCaseTitle')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) 
    VALUES (N'invoice', N'insuranceCaseTitle', N'Insurance case ( Forsikringssak fakturering )', N'Forsikringssak fakturering', N'Insurance case ( Forsikringssak fakturering )', N'Insurance case ( Forsikringssak fakturering )')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'invoice' AND [Key] = 'createInvoices')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) 
    VALUES (N'invoice', N'createInvoices', N'Create invoices', N'Opprett fakturaer', N'Create invoices', N'Create invoices')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'invoice' AND [Key] = 'insuranceCompany')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) 
    VALUES (N'invoice', N'insuranceCompany', N'Insurance company', N'Forsikringsselskap', N'Insurance company', N'Insurance company')
END;
