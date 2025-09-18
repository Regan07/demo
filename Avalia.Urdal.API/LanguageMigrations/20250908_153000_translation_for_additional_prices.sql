IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'priceSelection' AND [Key] = 'currencySelection')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'priceSelection', N'currencySelection', N'Default currency on product card', N'Produktkort valuta', N'Default currency on product card', N'Default currency on product card')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'priceSelection' AND [Key] = 'clientDefault')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'priceSelection', N'clientDefault', N'Client default', N'Standard for organisasjonen', N'Client default', N'Client default')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'priceSelection' AND [Key] = 'sameAsSupplier')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'priceSelection', N'sameAsSupplier', N'Same as main supplier', N'Samme som hoved leverandør', N'Same as main supplier', N'Same as main supplier')
END;
