
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'shippingInvoice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'shippingInvoice', N'Shipping Invoice', N'Shipping Invoice', N'Shipping Invoice', N'Shipping Invoice')
END;