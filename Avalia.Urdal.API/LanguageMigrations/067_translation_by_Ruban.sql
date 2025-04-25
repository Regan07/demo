IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'downloadAsExcel')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'reports', N'downloadAsExcel',
        N'Download as Excel',
        N'Download as Excel',
        N'Download as Excel',
        N'Download as Excel'
    )
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'downloadAsHlt')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'reports', N'downloadAsHlt',
        N'Download as HLT file',
        N'Download as HLT file',
        N'Download as HLT file',
        N'Download as HLT file'
    )
END