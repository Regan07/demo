IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'archivingInspeciton')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inspection', N'archivingInspeciton', N'Archiving Inspection', N'Archivering Inspeksjon', N'Archiving Inspeksjon', N'Archiving Inspeksjon')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'empty')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'empty', N'Empty', N'Empty', N'Empty', N'Empty')
END;