IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'event' AND [Key] = 'outlookSyncFailed')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'event', N'outlookSyncFailed', N'Outlook synchronization failed', N'Outlook-synkronisering mislyktes', N'Outlook synchronization failed', N'Outlook synchronization failed')
END;