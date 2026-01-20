IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'draftInvoiceCreated')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'order', N'draftInvoiceCreated', N'Draft invoice is created', N'Fakturautkast opprettet.', N'Draft invoice is created', N'Draft invoice is created')
END;