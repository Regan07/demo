-- Add translations for Rental Invoice Type feature

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'equipment' AND [Key] = 'rentalInvoiceType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'equipment', N'rentalInvoiceType', N'Rental invoicing type', N'Leiefaktureringstype', N'Typ fakturowania wynajmu', N'Typ av hyresfakturering')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'equipment' AND [Key] = 'postPaymentInvoicing')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'equipment', N'postPaymentInvoicing', N'Post-payment invoicing', N'Etterskuddsvis fakturering', N'Fakturowanie po płatności', N'Efterbetalningsfakturering')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'equipment' AND [Key] = 'advanceInvoicing')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'equipment', N'advanceInvoicing', N'Advance invoicing', N'Forskuddsfakturering', N'Fakturowanie z góry', N'Förskottsfakturering')
END;
