IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'permissions' AND [Key] = 'mailSentHistory')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'permissions', N'mailSentHistory', N'Mail sent history', N'Mail sent history', N'Mail sent history', N'Mail sent history')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'permissions' AND [Key] = 'smsSentHistory')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'permissions', N'smsSentHistory', N'SMS sent history', N'SMS sent history', N'SMS sent history', N'SMS sent history')
END;

