IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'stralfors' AND [Key] = 'errInvoicePastDueDate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'stralfors', N'errInvoicePastDueDate',
        N'The invoice due date has expired',
        N'The invoice due date has expired',
        N'The invoice due date has expired',
        N'The invoice due date has expired'
    )
END
GO