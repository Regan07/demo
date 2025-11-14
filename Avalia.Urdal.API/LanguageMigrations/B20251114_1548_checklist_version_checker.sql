IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'checklist' AND [Key] = 'currentVersionIsOutdated')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'checklist', N'currentVersionIsOutdated', N'Update Required', N'Update Required', N'Update Required', N'Update Required')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'checklist' AND [Key] = 'currentVersionIsOutdatedText')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'checklist', N'currentVersionIsOutdatedText', N'The data has changed since you opened this form. Please reload to continue with the latest version.', N'The data has changed since you opened this form. Please reload to continue with the latest version.', N'The data has changed since you opened this form. Please reload to continue with the latest version.', N'The data has changed since you opened this form. Please reload to continue with the latest version.')
END;