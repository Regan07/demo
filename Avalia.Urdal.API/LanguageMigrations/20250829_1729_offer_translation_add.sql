IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offerReport' AND [Key] = 'duedate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'offerReport', N'duedate',
        N'Due Date',
        N'Forfallsdato',
        N'Due Date',
        N'Due Date'
    )
END
GO