IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'showSendSMSToAllPhoneField')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'admin', N'showSendSMSToAllPhoneField', N'Show Send SMS button to all phone field', N'Show Send SMS button to all phone field', N'Show Send SMS button to all phone field', N'Show Send SMS button to all phone field')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'portalinfo' AND [Key] = 'showSendSMSToAllPhoneField')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'portalinfo', N'showSendSMSToAllPhoneField', N'Show Send SMS button to all phone field', N'Show Send SMS button to all phone field', N'Show Send SMS button to all phone field', N'Show Send SMS button to all phone field')
END;
