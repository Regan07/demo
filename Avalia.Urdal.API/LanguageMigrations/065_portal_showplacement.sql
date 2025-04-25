IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'showPlacement')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'admin', N'showPlacement',
        N'Show placement in order''s equipment',
        N'Show placement in order''s equipment',
        N'Show placement in order''s equipment',
        N'Show placement in order''s equipment'
    )
END
