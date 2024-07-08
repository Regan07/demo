IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'showOrderDefaultDashboard')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'admin', N'showOrderDefaultDashboard', N'Show order default dashboard', N'Show order default dashboard')
END;
GO
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'showProjectDefaultDashboard')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'admin', N'showProjectDefaultDashboard', N'Show project default dashboard', N'Show project default dashboard')
END;