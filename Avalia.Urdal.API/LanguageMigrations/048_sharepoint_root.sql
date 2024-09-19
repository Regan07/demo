IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'sharePoint' AND [Key] = 'loadFromRoot')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'sharePoint', N'loadFromRoot', N'Load from root', N'Load from root')
END;