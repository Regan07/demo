IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'invoice' AND [Key] = 'originalAmountExVat')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) 
    VALUES (N'invoice', N'originalAmountExVat', N'Original amount excl. VAT', N'Opprinnelig beløp eks.mva', N'Original amount excl. VAT', N'Original amount excl. VAT')
END;
