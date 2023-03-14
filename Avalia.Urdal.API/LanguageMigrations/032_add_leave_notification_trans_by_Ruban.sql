IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'timer' AND [Key] = 'leavenotificationsubject')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'timer', N'leavenotificationsubject', N'Leave notification', N'Leave notification')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'timer' AND [Key] = 'leavenotificationbody')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'timer', N'leavenotificationbody', N'Hi, {0} has applied for leave from {1} till {2}. <br/> Type: {3} <br/> Comments: {4}', N'Hi, {0} has applied for leave from {1} till {2}. <br/> Type: {3} <br/> Comments: {4}')
END;