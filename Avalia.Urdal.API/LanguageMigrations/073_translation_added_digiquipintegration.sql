IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'digiquipintegration' AND [Key] = 'multipleAssetsFoundChooseOneForMapping')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'digiquipintegration', N'multipleAssetsFoundChooseOneForMapping', N'Multiple assets found, choose one for mapping', N'Multiple assets found, choose one for mapping')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'digiquipintegration' AND [Key] = 'choose')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'digiquipintegration', N'choose', N'Choose', N'Choose')
END;
