IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'user' AND [Key] = 'doNotSyncOutlook')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'user', N'doNotSyncOutlook', N'Don''t Sync Outlook Event', N'Don''t Sync Outlook Event', N'Don''t Sync Outlook Event', N'Don''t Sync Outlook Event')
END;