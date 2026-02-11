IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'expertisefolderperuser')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'admin', N'expertisefolderperuser', N'Expertise folder per user/employee', N'Expertise folder per user/employee', N'Expertise folder per user/employee', N'Expertise folder per user/employee')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'portalinfo' AND [Key] = 'expertisefolderperuser')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'portalinfo', N'expertisefolderperuser', N'Expertise folder per user/employee', N'Expertise folder per user/employee', N'Expertise folder per user/employee', N'Expertise folder per user/employee')
END;