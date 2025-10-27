IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'integrations' AND [Key] = 'boligmappaNumber')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'integrations', N'boligmappaNumber', N'Boligmappa Number:', N'Boligmappa Number:', N'Boligmappa Number:', N'Boligmappa Number:')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'integrations' AND [Key] = 'boligmappaDocuments')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'integrations', N'boligmappaDocuments', N'Boligmappa documents', N'Boligmappa documents', N'Boligmappa documents', N'Boligmappa documents')
END;


IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'boligmappa' AND [Key] = 'relateExistingProperty')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'boligmappa', N'relateExistingProperty', N'Relate existing property', N'Relate existing property', N'Relate existing property', N'Relate existing property')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'boligmappa' AND [Key] = 'connectNewProperty')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'boligmappa', N'connectNewProperty', N'Connect new property', N'Connect new property', N'Connect new property', N'Connect new property')
END;


IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'boligmappa' AND [Key] = 'boligmappaProperties')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'boligmappa', N'boligmappaProperties', N'Boligmappa properties', N'Boligmappa properties', N'Boligmappa properties', N'Boligmappa properties')
END;


IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'boligmappa' AND [Key] = 'showAllBoligmappaPlants')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'boligmappa', N'showAllBoligmappaPlants', N'Show all Boligmappa plants', N'Show all Boligmappa plants', N'Show all Boligmappa plants', N'Show all Boligmappa plants')
END;

