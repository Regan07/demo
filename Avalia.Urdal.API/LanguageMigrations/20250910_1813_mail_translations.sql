IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'common' AND [Key] = 'clickHereToDownloadReport')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'common', N'clickHereToDownloadReport', N'click here to download report', N'click here to download report', N'click here to download report', N'click here to download report')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'common' AND [Key] = 'linkWillExpiredIn14Days')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'common', N'linkWillExpiredIn14Days', N'This link will expire in 14 days.', N'This link will expire in 14 days.', N'This link will expire in 14 days.', N'This link will expire in 14 days.')
END;
