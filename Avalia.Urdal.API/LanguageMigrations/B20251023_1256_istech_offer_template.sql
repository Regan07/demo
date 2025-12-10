IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'user' AND [Key] = 'position')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'user', N'position', N'Position', N'Stilling')
END;
GO
