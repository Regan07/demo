IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'composeMail')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'composeMail',
        N'Compose mail', N'Compose mail', N'Compose mail', N'Compose mail')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'mailConversation')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'mailConversation',
        N'Mail conversation', N'Mail conversation', N'Mail conversation', N'Mail conversation')
END;



IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'conversationWith')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'conversationWith',
        N'Conversation with', N'Conversation with', N'Conversation with', N'Conversation with')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'from')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'from',
        N'From', N'From', N'From', N'From')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'to')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'to',
        N'To', N'To', N'To', N'To')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'attachmentInfoNotAvailable')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'attachmentInfoNotAvailable',
        N'This message has attachments (details not available)', N'This message has attachments (details not available)', N'This message has attachments (details not available)', N'This message has attachments (details not available)')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'openInOutlook')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'openInOutlook',
        N'Open in Outlook', N'Open in Outlook', N'Open in Outlook', N'Open in Outlook')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'opened')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'opened',
        N'Opened', N'Opened', N'Opened', N'Opened')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'clicked')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'clicked',
        N'Clicked', N'Clicked', N'Clicked', N'Clicked')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'replyToMail')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'replyToMail',
        N'Reply to mail', N'Reply to mail', N'Reply to mail', N'Reply to mail')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'composeNewMail')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'composeNewMail',
        N'Compose new mail', N'Compose new mail', N'Compose new mail', N'Compose new mail')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'sent')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'sent',
        N'Sent', N'Sent', N'Sent', N'Sent')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'received')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'received',
        N'Received', N'Received', N'Received', N'Received')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ticket' AND [Key] = 'mail')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ticket', N'mail',
        N'Mail', N'Mail', N'Mail', N'Mail')
END;