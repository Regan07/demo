
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'notification' AND [Key] = 'userAssignedNotification')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'notification', N'userAssignedNotification', N'User assigned notification', N'User assigned notification', N'User assigned notification', N'User assigned notification')
END;