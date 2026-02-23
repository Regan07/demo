
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'sameBarcodeExisitsOnAnotherEquipment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value)
    VALUES (N'equipment', N'sameBarcodeExisitsOnAnotherEquipment', N'Same barcode already exists on another', N'Strekkode er allerede registrert', N'Same barcode already exists on another', N'Same barcode already exists on another')
END;
