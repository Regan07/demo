IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integration' AND [Key] = 'createOrdersInsteadOfInvoices')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'integration', N'createOrdersInsteadOfInvoices', N'Create orders instead of invoices', N'Opprett ordrer i stedet for fakturaer')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integration' AND [Key] = 'statusToSyncFinancialData')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'integration', N'statusToSyncFinancialData', N'Status to sync financial data', N'Status for å synkronisere økonomiske data')
END;
