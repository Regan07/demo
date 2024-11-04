IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'smscounter')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'smscounter', N'{length}/{totalLength} characters. {smsCount} SMS', N'{length}/{totalLength} tegn. {smsCount} SMS', N'{length}/{totalLength} characters. {smsCount} SMS', N'{length}/{totalLength} characters. {smsCount} SMS')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'smscounterapprox')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'smscounterapprox', N'Approx {length}/{totalLength} characters. {smsCount} SMS', N'Ca {length}/{totalLength} tegn. {smsCount} SMS', N'Approx {length}/{totalLength} characters. {smsCount} SMS', N'Approx {length}/{totalLength} characters. {smsCount} SMS')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'smscounter')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'booking', N'smscounter', N'Approx {smsCount} parts per SMS', N'Ca {smsCount} deler per SMS', N'Approx {smsCount} parts per SMS', N'Approx {smsCount} parts per SMS')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'smscounterdefault')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'booking', N'smscounterdefault', N'Default templ. {smsCount} parts per SMS', N'Standard mal ca {smsCount} deler per SMS', N'Default templ. {smsCount} parts per SMS', N'Default templ. {smsCount} parts per SMS')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'totalSMSCount')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'booking', N'totalSMSCount', N'You will be invoiced for {smsCount} SMS', N'Du vil bli fakturert for {smsCount} SMS', N'You will be invoiced for {smsCount} SMS', N'You will be invoiced for {smsCount} SMS')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'maxSMSCount')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'maxSMSCount', N'Max of {count} SMS', N'Max of {count} SMS', N'Max of {count} SMS', N'Max of {count} SMS')
END;
