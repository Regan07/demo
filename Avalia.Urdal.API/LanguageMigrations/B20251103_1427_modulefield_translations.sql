IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'ourReferenceFromSaleOrder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'settings', N'ourReferenceFromSaleOrder', N'Our reference (sales order)', N'Vår referanse (salgsordre)', N'Our reference (sales order)', N'Our reference (sales order)')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'copyFromSaleOrder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'settings', N'copyFromSaleOrder', N'Copy from sales order', N'Fra salgsordre', N'Copy from sales order', N'Copy from sales order')
END;