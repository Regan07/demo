IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'defaultDashboard')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'defaultDashboard', N'Default dashboard', N'Default dashboard', N'Default dashboard', N'Default dashboard')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'sensorDashboard')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'sensorDashboard', N'Sensor dashboard', N'Sensor dashboard', N'Sensor dashboard', N'Sensor dashboard')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'pckasseDashboard')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'pckasseDashboard', N'PcKasse dashboard', N'PcKasse dashboard', N'PcKasse dashboard', N'PcKasse dashboard')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'qualityManagement')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'qualityManagement', N'Quality Management', N'Quality Management', N'Quality Management', N'Quality Management')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'confirmMoveEvent')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'confirmMoveEvent', N'Are you sure you want to update?', N'Are you sure you want to update?', N'Are you sure you want to update?', N'Are you sure you want to update?')
END;
