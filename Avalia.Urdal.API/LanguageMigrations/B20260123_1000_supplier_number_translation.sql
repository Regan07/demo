IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'supplierNumber')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'customer', N'supplierNumber', N'Supplier Number', N'Leverandørnummer', N'Supplier Number', N'Supplier Number')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'cannotChangeTypeWithIntegration')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'customer', N'cannotChangeTypeWithIntegration', N'Cannot change customer/supplier type when accounting integration is enabled', N'Kan ikke endre kunde/leverandør type når regnskapsintegrasjon er aktivert', N'Cannot change customer/supplier type when accounting integration is enabled', N'Cannot change customer/supplier type when accounting integration is enabled')
END;
