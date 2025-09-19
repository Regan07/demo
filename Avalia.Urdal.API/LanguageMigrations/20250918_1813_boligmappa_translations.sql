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
