
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'removeEquipmentChildConfirmation')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'removeEquipmentChildConfirmation', 
        N'The selected equipment is already assigned as a child to another equipment. Do you want to remove it existing?', 
        N'The selected equipment is already assigned as a child to another equipment. Do you want to remove it existing?',
        N'The selected equipment is already assigned as a child to another equipment. Do you want to remove it existing?',
        N'The selected equipment is already assigned as a child to another equipment. Do you want to remove it existing?')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'remove')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'remove', 
        N'Remove',  N'Remove', N'Remove', N'Remove')
END;