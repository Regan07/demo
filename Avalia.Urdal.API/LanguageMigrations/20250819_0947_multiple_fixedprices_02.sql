IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'overview' AND [Key] = 'selectFixedPriceGroup')
    BEGIN
        INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
        VALUES (N'overview', N'selectFixedPriceGroup', N'Select fixed price group', N'Select fixed price group', N'Select fixed price group', N'Select fixed price group')
    END;
ELSE 
    BEGIN
        Update [dbo].[Translation] SET [No_Value] = 'Velg' where [SectionKey] = 'overview' AND [Key] = 'selectFixedPriceGroup'
    END;

GO

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'overview' AND [Key] = 'addToAddon')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
    VALUES (N'overview', N'addToAddon', N'Add as an addon', N'Add as an addon', N'Add as an addon', N'Add as an addon')
END;
