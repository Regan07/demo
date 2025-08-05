IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'inspector')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'common', N'inspector', N'Inspector', N'Inspector')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'lastInspection')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'equipment', N'lastInspection', N'Last inspection', N'Last inspection')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'report')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'equipment', N'report', N'Equipment Report', N'Equipment Report')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'report')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'inspection', N'report', N'Inspection Report', N'Inspection Report')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'lastInspectionFrom')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'inspection', N'lastInspectionFrom', N'Last inspection from', N'Last inspection from')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'lastInspectionTill')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'inspection', N'lastInspectionTill', N'Last inspection to', N'Last inspection to')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'showCompletedOnly')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'inspection', N'showCompletedOnly', N'Show completed only', N'Show completed only')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'inspectedBy')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'common', N'inspectedBy', N'Inspected by', N'Inspected by')
END;