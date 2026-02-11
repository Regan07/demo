IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'equipment' AND [Key] = 'updateEquipmentStatus')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'equipment', N'updateEquipmentStatus', N'Update equipment status', N'Oppdater utstysstatus', N'Update equipment status', N'Update equipment status')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'equipment' AND [Key] = 'updateEquipmentCustomer')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'equipment', N'updateEquipmentCustomer', N'Update equipment customer', N'Update equipment customer', N'Update equipment customer', N'Update equipment customer')
END;