
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'separatePdfPerEquipment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value)
    VALUES (N'order', N'separatePdfPerEquipment', N'Separate PDF per equipment', N'Separate PDF per equipment', N'Separate PDF per equipment', N'Separate PDF per equipment')
END;
