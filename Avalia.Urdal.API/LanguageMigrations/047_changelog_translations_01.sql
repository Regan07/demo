IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'changelog' AND [Key] = 'changelog')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'changelog', N'changelog', N'Changelog', N'Changelog')
END;
GO
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'changelog' AND [Key] = 'changelogupdated')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'changelog', N'changelogupdated', N'has been updated. To see changes click HERE.', N'er blittt oppdatert. For å se endringene klikk HER.')
END;
GO
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'changelog' AND [Key] = 'here')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'changelog', N'here', N'here', N'her')
END;
GO