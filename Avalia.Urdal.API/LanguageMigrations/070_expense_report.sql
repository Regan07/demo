IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'reportPDFTemplate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'reportPDFTemplate',
        N'Expense Report Mail',
        N'Expense Report Mail',
        N'Expense Report Mail',
        N'Expense Report Mail'
    )
END