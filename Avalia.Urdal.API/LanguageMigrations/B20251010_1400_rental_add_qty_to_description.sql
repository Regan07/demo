-- RentalSettings AddQtyToDescription translation
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'rental' AND [Key] = 'AddQtyToDescription')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'rental', N'AddQtyToDescription', N'Add amount to product description on invoice', N'Vis mengde på faktura', N'Add amount to product description on invoice', N'Add amount to product description on invoice')
END;
