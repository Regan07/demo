IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'equipment' AND [Key] = 'eqDetails')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'equipment', N'eqDetails', N'Equipment details', N'Equipment details', N'Equipment details', N'Equipment details')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'equipment' AND [Key] = 'updateEquipmentDetails')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'equipment', N'updateEquipmentDetails', N'Update equipment details', N'Update equipment details', N'Update equipment details', N'Update equipment details')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'equipment' AND [Key] = 'noChanges')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'equipment', N'noChanges', N'No changes', N'No changes', N'No changes', N'No changes')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'equipment' AND [Key] = 'valueVaries')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'equipment', N'valueVaries', N'Varies', N'Varies', N'Varies', N'Varies')
END;