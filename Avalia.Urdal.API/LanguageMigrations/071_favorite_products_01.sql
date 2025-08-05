IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'favorites')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'favorites',
        N'Favorites',
        N'Favorites',
        N'Favorites',
        N'Favorites'
    )
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'showFavoritesOnly')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'showFavoritesOnly',
        N'Show favorites only',
        N'Show favorites only',
        N'Show favorites only',
        N'Show favorites only'
    )
END