IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'report' AND [Key] = 'kickbackOnly')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'report', N'kickbackOnly', N'Kickback only', N'Kun provisjon', N'Kickback only', N'Kickback only')
END;