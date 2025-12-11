IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'noOfRemindersSent')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'invoice', N'noOfRemindersSent', N'No. of reminders sent', N'Antall påminnelser sendt', N'No. of reminders sent', N'No. of reminders sent')
END;