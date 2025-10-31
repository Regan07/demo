IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'cannotRelateToItself')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'equipment', N'cannotRelateToItself', N'Equipment cannot be related to itself', N'Utstyr kan ikke relateres til seg selv', N'Equipment cannot be related to itself', N'Equipment cannot be related to itself')
END;