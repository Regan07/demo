IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'common' AND [Key] = 'uploadingImages')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'uploadingImages', N'Uploading Images', N'Uploading Images', N'Uploading Images', N'Uploading Images')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'common' AND [Key] = 'imageUploadedSuccessfully')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'imageUploadedSuccessfully', N'Image uploaded successfully', N'Image uploaded successfully', N'Image uploaded successfully', N'Image uploaded successfully')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'common' AND [Key] = 'imageUploadFailed')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'imageUploadFailed', N'Image upload failed', N'Image upload failed', N'Image upload failed', N'Image upload failed')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'common' AND [Key] = 'uploadingInChunks')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'uploadingInChunks', N'Uploading in chunks', N'Uploading in chunks', N'Uploading in chunks', N'Uploading in chunks')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'common' AND [Key] = 'uploadedInChunks')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'uploadedInChunks', N'uploaded in chunks', N'uploaded in chunks', N'uploaded in chunks', N'uploaded in chunks')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'common' AND [Key] = 'uploadCompleted')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'uploadCompleted', N'Upload completed', N'Upload completed', N'Upload completed', N'Upload completed')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'common' AND [Key] = 'uploadFailed')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'uploadFailed', N'Upload failed', N'Upload failed', N'Upload failed', N'Upload failed')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'common' AND [Key] = 'uploaded')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'uploaded', N'uploaded', N'uploaded', N'uploaded', N'uploaded')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'common' AND [Key] = 'processing_image')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'processing_image', N'Processing image...', N'Processing image...', N'Processing image...', N'Processing image...')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'common' AND [Key] = 'overallProgress')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'overallProgress', N'Overall Progress', N'Overall Progress', N'Overall Progress', N'Overall Progress')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'common' AND [Key] = 'uploadCompletedStatus')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'uploadCompletedStatus', N'completed', N'completed', N'completed', N'completed')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'common' AND [Key] = 'timeRemaining')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'timeRemaining', N'Time remaining', N'Time remaining', N'Time remaining', N'Time remaining')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'common' AND [Key] = 'compressingImage')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'compressingImage', N'Compressing image...', N'Compressing image...', N'Compressing image...', N'Compressing image...')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'common' AND [Key] = 'compressionComplete')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'compressionComplete', N'Compression complete', N'Compression complete', N'Compression complete', N'Compression complete')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'common' AND [Key] = 'compressionRatio')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'compressionRatio', N'Compressed by', N'Compressed by', N'Compressed by', N'Compressed by')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'common' AND [Key] = 'unknownError')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'unknownError', N'Unknown error', N'Unknown error', N'Unknown error', N'Unknown error')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'common' AND [Key] = 'uploading_please_wait')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'uploading_please_wait', N'Uploading, please wait...', N'Uploading, please wait...', N'Uploading, please wait...', N'Uploading, please wait...')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'common' AND [Key] = 'uploading_large_file')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'uploading_large_file', N'Uploading large file, please wait...', N'Uploading large file, please wait...', N'Uploading large file, please wait...', N'Uploading large file, please wait...')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'common' AND [Key] = 'processing_please_wait')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'processing_please_wait', N'Processing image, please wait...', N'Processing image, please wait...', N'Processing image, please wait...', N'Processing image, please wait...')
END;
