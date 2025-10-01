IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'timer' AND [Key] = 'lockedUntil')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'timer', N'lockedUntil',
        N'Hourlogging is currently locked for all users until {date}',
        N'Timeføring er låst for alle brukere til {date}',
        N'Hourlogging is currently locked for all users until {date}',
        N'Hourlogging is currently locked for all users until {date}'
    )
END

GO

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'timer' AND [Key] = 'lockedUserUntil')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'timer', N'lockedUserUntil',
        N'Lock the hourlogging for all users up to and including',
        N'Lås timeføring for brukere til og med',
        N'Lock the hourlogging for all users up to and including',
        N'Lock the hourlogging for all users up to and including'
    )
END

GO

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'dayLockedSuccess')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'dayLockedSuccess',
        N'{date} successfully locked',
        N'{date} successfully locked',
        N'{date} successfully locked',
        N'{date} successfully locked'
    )
END

GO

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'dayUnlockedSuccess')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'dayUnlockedSuccess',
        N'{date} successfully unlocked',
        N'{date} successfully unlocked',
        N'{date} successfully unlocked',
        N'{date} successfully unlocked'
    )
END