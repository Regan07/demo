-- Language Migration: Add translation for "Search by part number" in stock section
-- Date: 2025-12-11
-- Section: stock

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'stock' AND [Key] = 'searchByPartNumber')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'stock', N'searchByPartNumber', N'Search by partnr', N'Search by partnr', N'Search by partnr', N'Search by partnr')
END;
