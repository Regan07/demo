
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'autoDeliverHours')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'admin', N'autoDeliverHours', N'Auto deliver hours', N'Autosynkroniser timer', N'Auto deliver hours', N'Auto deliver hours')
END;



IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'portalinfo' AND [Key] = 'autoDeliverHoursEnabled')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'portalinfo', N'autoDeliverHoursEnabled', N'Auto deliver hours enabled', N'Autosynkronisering av timer aktivert', N'Auto deliver hours enabled', N'Auto deliver hours enabled')
END;
