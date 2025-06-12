IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'tripletex' AND [Key] = 'syncorderasproject')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'tripletex', N'syncorderasproject', N'Sync order as project on tripletex', N'Sync order as project on tripletex')
END;