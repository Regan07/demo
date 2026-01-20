IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'contact' AND [Key] = 'receiveAutomaticNotificationScheduledForEquipment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'contact', N'receiveAutomaticNotificationScheduledForEquipment', N'Receive automatic notification scheduled for equipment',
        N'Receive automatic notification scheduled for equipment',
        N'Receive automatic notification scheduled for equipment',
        N'Receive automatic notification scheduled for equipment')
END;