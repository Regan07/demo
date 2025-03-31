IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'predefinedPeriods')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'predefinedPeriods',
        N'Predefined periods',
        N'Predefined periods',
        N'Predefined periods',
        N'Predefined periods'
    )
END

GO

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'preDateLastMonth')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'preDateLastMonth',
        N'Last month',
        N'Last month',
        N'Last month',
        N'Last month'
    )
END

GO

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'preDateLastXMonth')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'preDateLastXMonth',
        N'Last {month} month',
        N'Last {month} month',
        N'Last {month} month',
        N'Last {month} month'
    )
END

GO

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'preDateLastYear')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'preDateLastYear',
        N'Last year',
        N'Last year',
        N'Last year',
        N'Last year'
    )
END

GO