IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'overview' AND [Key] = 'selectFixedPriceGroup')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
    VALUES (N'overview', N'selectFixedPriceGroup', N'Select fixed price group', N'Select fixed price group', N'Select fixed price group', N'Select fixed price group')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'overview' AND [Key] = 'addToAddon')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
    VALUES (N'overview', N'addToAddon', N'Add as an addon', N'Add as an addon', N'Add as an addon', N'Add as an addon')
END;
