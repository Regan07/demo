IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'user' AND [Key] = 'donotshowindropdown')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'user', N'donotshowindropdown',
        N'Do not show in dropdowns',
        N'Kan ikke velges',
        N'Do not show in dropdowns',
        N'Do not show in dropdowns'
    )
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'user' AND [Key] = 'donotshowindropdowninfo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'user', N'donotshowindropdowninfo',
        N'User will not be visible in dropdowns when creating new records and reports.',
        N'Bruker vil ikke være synlig i nedtrekksmenyer og rapporter.',
        N'User will not be visible in dropdowns when creating new records and reports.',
        N'User will not be visible in dropdowns when creating new records and reports.'
    )
END
