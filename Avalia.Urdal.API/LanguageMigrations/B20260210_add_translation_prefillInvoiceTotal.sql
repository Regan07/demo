IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'prefillInvoiceTotal')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'prefillInvoiceTotal', N'Prefill invoice total', N'Forhåndsutfyll fakturatotal', N'Prefill invoice total', N'Prefill invoice total')
END;
GO

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'invoiceTotalPrefilled')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'invoiceTotalPrefilled', N'Invoice total has been prefilled', N'Fakturatotal er forhåndsutfylt', N'Invoice total has been prefilled', N'Invoice total has been prefilled')
END;
GO
