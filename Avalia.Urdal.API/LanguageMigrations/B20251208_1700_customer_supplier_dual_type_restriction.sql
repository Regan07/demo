IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'cannotEnableBothCustomerAndSupplier')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [PO_Value], [Sw_Value]) VALUES (N'customer', N'cannotEnableBothCustomerAndSupplier',
        N'Cannot enable both customer and supplier on the same record when Tripletex or PowerOffice integration is active',
        N'Kan ikke aktivere både kunde og leverandør på samme post når Tripletex eller PowerOffice integrasjon er aktiv',
        N'Cannot enable both customer and supplier on the same record when Tripletex or PowerOffice integration is active',
        N'Cannot enable both customer and supplier on the same record when Tripletex or PowerOffice integration is active')
END;
GO
