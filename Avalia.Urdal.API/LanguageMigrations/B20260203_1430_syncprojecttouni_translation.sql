
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integration' AND [Key] = 'syncProjectToUni')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'integration', N'syncProjectToUni', N'Sync Project to UniMicro', N'Synkroniser prosjekt til UniMicro', N'Sync Project to UniMicro', N'Sync Project to UniMicro')
END;
