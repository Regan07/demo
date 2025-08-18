IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'emailBounced' AND [Key] = 'emailBounceNotification')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'emailBounced', N'emailBounceNotification', N'Email Bounce Notification', N'Email Bounce Notification', N'Email Bounce Notification', N'Email Bounce Notification')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'emailBounced' AND [Key] = 'notifyOriginalSender')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'emailBounced', N'notifyOriginalSender', N'Notify the original sender', N'Notify the original sender', N'Notify the original sender', N'Notify the original sender')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'emailBounced' AND [Key] = 'notifyDefaultReceivers')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'emailBounced', N'notifyDefaultReceivers', N'Notify default receivers', N'Notify default receivers', N'Notify default receivers', N'Notify default receivers')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'emailBounced' AND [Key] = 'defaultReceiversEmails')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'emailBounced', N'defaultReceiversEmails', N'Default receivers email addresses', N'Default receivers email addresses', N'Default receivers email addresses', N'Default receivers email addresses')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'emailBounced' AND [Key] = 'emailSeparatedBySemicolon')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'emailBounced', N'emailSeparatedBySemicolon', N'Enter email addresses separated by semicolon (;)', N'Enter email addresses separated by semicolon (;)', N'Enter email addresses separated by semicolon (;)', N'Enter email addresses separated by semicolon (;)')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'emailBounced' AND [Key] = 'invalidEmailInList')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'emailBounced', N'invalidEmailInList', N'Invalid email address: {email}', N'Invalid email address: {email}', N'Invalid email address: {email}', N'Invalid email address: {email}')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'emailBounced' AND [Key] = 'originalSenderHint')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'emailBounced', N'originalSenderHint', N'The person who originally sent the email will receive bounce notifications automatically.', N'The person who originally sent the email will receive bounce notifications automatically.', N'The person who originally sent the email will receive bounce notifications automatically.', N'The person who originally sent the email will receive bounce notifications automatically.')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'emailBounced' AND [Key] = 'notifyNone')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'emailBounced', N'notifyNone', N'Notify none', N'Notify none', N'Notify none', N'Notify none')
END;