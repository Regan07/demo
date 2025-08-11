
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'showUserExpertise')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'admin', N'showUserExpertise', N'Show expertise panel for user/employee', N'Show expertise panel for user/employee', N'Show expertise panel for user/employee', N'Show expertise panel for user/employee')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'portalinfo' AND [Key] = 'showUserExpertise')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'admin', N'showUserExpertise', N'Show expertise panel for user/employee', N'Show expertise panel for user/employee', N'Show expertise panel for user/employee', N'Show expertise panel for user/employee')
END;