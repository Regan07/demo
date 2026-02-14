IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'akontoInvoiceOnly')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'akontoInvoiceOnly', N'Akonto invoices only', N'Kun Akonto fakturaer', N'Akonto invoices only', N'Akonto invoices only')
END;
GO
