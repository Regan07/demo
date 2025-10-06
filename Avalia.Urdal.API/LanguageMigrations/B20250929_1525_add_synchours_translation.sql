IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integration' AND [Key] = 'syncHours')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'integration', N'syncHours', N'Enable Hour Synchronization', N'Aktiver timesynkronisering', N'Włącz synchronizację godzin', N'Aktivera timsynkronisering')
END;
GO