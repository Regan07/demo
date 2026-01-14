IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'stralfors' AND [Key] = 'errInvalidDueDate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'stralfors', N'errInvalidDueDate',
        N'Invoice due date cannot be in the past',
        N'Invoice due date cannot be in the past',
        N'Invoice due date cannot be in the past',
        N'Invoice due date cannot be in the past'
    )
END
