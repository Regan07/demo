IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'servicecontract' AND [Key] = 'copyEquipmentProductToOverview')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'servicecontract', N'copyEquipmentProductToOverview', N'Would you like to include the equipment''s products in the order overview?', N'Would you like to include the equipment''s products in the order overview?', N'Would you like to include the equipment''s products in the order overview?', N'Would you like to include the equipment''s products in the order overview?')
END;
