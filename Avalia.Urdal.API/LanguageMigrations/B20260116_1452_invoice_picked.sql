IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'invoiceAllOrPickedOnlyDialog')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (
        N'invoice',
        N'invoiceAllOrPickedOnlyDialog',
        N'Would you like to invoice all rows or picked only?',
        N'Vil du fakturere hele ordre eller kun plukkede linjer?',
        N'Would you like to invoice all rows or picked only?',
        N'Would you like to invoice all rows or picked only?'
    )
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'pickAllAndInvoice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (
        N'invoice',
        N'pickAllAndInvoice',
        N'Pick all and invoice',
        N'Plukk alt',
        N'Pick all and invoice',
        N'Pick all and invoice'
    )
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'pickedOnly')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (
        N'invoice',
        N'pickedOnly',
        N'Picked only',
        N'Kun plukket',
        N'Picked only',
        N'Picked only'
    )
END;