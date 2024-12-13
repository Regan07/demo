IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'pickedMaterialCost')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'pickedMaterialCost', N'Picked material list', N'Picked material list', N'Picked material list', N'Picked material list')
END;