IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'UnimicroCreateTwoRecordMessage')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [PO_Value], [Sw_Value]) VALUES (N'customer', N'UnimicroCreateTwoRecordMessage',
        N'The customer is marked as both customer and supplier. 2 objects will be created in Unimicro. Do you want to continue?',
        N'Kunden er merket både som kunde og leverandør. Det vil bli opprettet 2 objekter i Unimicro. Vil du fortsette?',
        N'The customer is marked as both customer and supplier. 2 objects will be created in Unimicro. Do you want to continue?',
        N'The customer is marked as both customer and supplier. 2 objects will be created in Unimicro. Do you want to continue?')
END;
GO

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'cannotChangeTypeWithIntegration')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [PO_Value], [Sw_Value]) VALUES (N'customer', N'cannotChangeTypeWithIntegration',
        N'Cannot change between customer and supplier types when accounting integration is enabled',
        N'Kan ikke endre mellom kunde- og leverandørtyper når regnskapsintegrasjon er aktivert',
        N'Cannot change between customer and supplier types when accounting integration is enabled',
        N'Cannot change between customer and supplier types when accounting integration is enabled')
END;
GO
