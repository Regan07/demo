IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'permissions' AND [Key] = 'canUnlockInpsection')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'permissions', N'canUnlockInpsection', N'Can unlock inspection', N'Can unlock inspection', N'Can unlock inspection', N'Can unlock inspection')
END;