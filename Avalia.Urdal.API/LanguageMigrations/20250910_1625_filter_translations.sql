IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'withOrder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'common', N'withOrder', N'With order', N'Med ordre', N'With order', N'With order')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'withoutOrder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'common', N'withoutOrder', N'Without order', N'Uten ordre', N'Without order', N'Without order')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'relatedToOrder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'inspection', N'relatedToOrder', N'Related to order', N'Relasjon til ordre', N'Related to order', N'Related to order')
END;
