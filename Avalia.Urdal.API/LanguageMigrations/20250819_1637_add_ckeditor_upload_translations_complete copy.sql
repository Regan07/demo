IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'common' AND [Key] = 'onlyImageFilesAreAllowedToUpload')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'onlyImageFilesAreAllowedToUpload', N'Only image files are allowed to upload.', N'Only image files are allowed to upload.', N'Only image files are allowed to upload.', N'Only image files are allowed to upload.')
END;
