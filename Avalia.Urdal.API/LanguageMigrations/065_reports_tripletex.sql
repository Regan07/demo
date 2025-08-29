IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'includeProjecInReport')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'reports', N'includeProjecInReport',
        N'Include project in report',
        N'Include project in report',
        N'Include project in report',
        N'Include project in report'
    )
END
