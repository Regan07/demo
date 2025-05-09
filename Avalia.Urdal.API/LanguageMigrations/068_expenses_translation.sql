IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'hideprojbookedlinkinexprtsrpt')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'admin', N'hideprojbookedlinkinexprtsrpt',
        N'Hide other columns in expense report',
        N'Hide other columns in expense report',
        N'Hide other columns in expense report',
        N'Hide other columns in expense report'
    )
END
