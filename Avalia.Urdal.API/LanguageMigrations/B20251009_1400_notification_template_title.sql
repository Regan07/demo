IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'notification' AND [Key] = 'expertiseExpiresSummarizeReminder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'notification', N'expertiseExpiresSummarizeReminder', N'Expertise expires summarized reminder', N'Expertise expires summarized reminder', N'Expertise expires summarized reminder', N'Expertise expires summarized reminder')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'notification' AND [Key] = 'taskDueSummarizeReminder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'notification', N'taskDueSummarizeReminder', N'Task due date summarized reminder', N'Task due date summarized reminder', N'Task due date summarized reminder', N'Task due date summarized reminder')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'notification' AND [Key] = 'bankGuaranteeReminder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'notification', N'bankGuaranteeReminder', N'Bank Guarantee', N'Bank Guarantee', N'Bank Guarantee', N'Bank Guarantee')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'notification' AND [Key] = 'equipmentDueDateReminderToCustomer')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'notification', N'equipmentDueDateReminderToCustomer', N'Equipment due date notification to Customer', N'Equipment due date notification to Customer', N'Equipment due date notification to Customer', N'Equipment due date notification to Customer')
END;