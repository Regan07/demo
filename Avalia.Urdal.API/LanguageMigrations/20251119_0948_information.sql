
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'overview' AND [Key] = 'informationRow')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'overview', N'informationRow', N'This adds new text line to overview', N'This adds new text line to overview', N'This adds new text line to overview', N'This adds new text line to overview')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'overview' AND [Key] = 'information')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'overview', N'information', N'Information', N'Information', N'Information', N'Information')
END;
