IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'sendToPowerOffice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'sendToPowerOffice', N'Send to PowerOffice', N'Send til PowerOffice')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'sentToPowerOfficeSuccessfully')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'sentToPowerOfficeSuccessfully', N'Successfully sent to PowerOffice', N'Vellykket sendt til PowerOffice')
END;
