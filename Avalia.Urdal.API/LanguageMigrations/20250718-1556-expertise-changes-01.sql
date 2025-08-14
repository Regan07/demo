IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'changeImage')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'changeImage', N'Change image', N'Change image', N'Change image', N'Change image')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'removeImage')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'removeImage', N'Remove image', N'Remove image', N'Remove image', N'Remove image')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'uploadImage')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'uploadImage', N'Upload image', N'Upload image', N'Upload image', N'Upload image')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'expertise' AND [Key] = 'subtypeTitleMenu')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'expertise', N'subtypeTitleMenu', N'Expertise sub-types', N'Expertise sub-types', N'Expertise sub-types', N'Expertise sub-types')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'expertise' AND [Key] = 'issuedBy')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'expertise', N'issuedBy', N'Issued by', N'Issued by', N'Issued by', N'Issued by')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'expertise' AND [Key] = 'subType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'expertise', N'subType', N'Subtype', N'Subtype', N'Subtype', N'Subtype')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'expertise' AND [Key] = 'createExpertiseSubtype')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'expertise', N'createExpertiseSubtype', N'Create expertise subtype', N'Create expertise subtype', N'Create expertise subtype', N'Create expertise subtype')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'expertise' AND [Key] = 'updateExpertiseSubtype')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'expertise', N'updateExpertiseSubtype', N'Update expertise subtype', N'Update expertise subtype', N'Update expertise subtype', N'Update expertise subtype')
END;