IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'isRentalOrderInvoicedOnce')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'admin', N'isRentalOrderInvoicedOnce', N'Rental invoiced once', N'Rental invoiced once', N'Rental invoiced once', N'Rental invoiced once')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'portalinfo' AND [Key] = 'isRentalOrderInvoicedOnce')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'portalinfo', N'isRentalOrderInvoicedOnce', N'Rental invoiced once', N'Rental invoiced once', N'Rental invoiced once', N'Rental invoiced once')
END;