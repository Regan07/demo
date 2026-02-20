
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'urdKlimaOrderConfirmationText')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'order', N'urdKlimaOrderConfirmationText', N'ORDREBEKREFTELSE', N'ORDREBEKREFTELSE', N'ORDREBEKREFTELSE', N'ORDREBEKREFTELSE')
END;
