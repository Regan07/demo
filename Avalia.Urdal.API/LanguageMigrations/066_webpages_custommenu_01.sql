IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'parentMenu')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'parentMenu',
        N'Parent menu',
        N'Parent menu',
        N'Parent menu',
        N'Parent menu'
    )
END
GO

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'addNewWepageMenu')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'addNewWepageMenu',
        N'Add new parent menu',
        N'Add new parent menu',
        N'Add new parent menu',
        N'Add new parent menu'
    )
END
GO
