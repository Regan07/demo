IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'useCrmReferenceOnOrderAndInvoice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value)
    VALUES (N'admin', N'useCrmReferenceOnOrderAndInvoice', N'Use CRM reference on order and invoice', N'Bruk CRM-referanse pa ordre og fakturaer', N'Use CRM reference on order and invoice', N'Use CRM reference on order and invoice')
END;
