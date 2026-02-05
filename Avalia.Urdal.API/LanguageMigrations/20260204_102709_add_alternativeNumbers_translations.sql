
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'product' AND [Key] = 'alternativeNumbers')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'product', N'alternativeNumbers', N'Alternative Numbers', N'Alternative Numbers', N'Alternative Numbers', N'Alternative Numbers')
END;


IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'product' AND [Key] = 'alternativeNumber')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'product', N'alternativeNumber', N'Alternative Number', N'Alternative Number', N'Alternative Number', N'Alternative Number')
END;
