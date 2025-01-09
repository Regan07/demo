IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'moduleStatusEmpty')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'moduleStatusEmpty', N'Empty', N'Empty')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'moduleStatusOpen')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'moduleStatusOpen', N'Open', N'Open')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'moduleStatusBooked')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'moduleStatusBooked', N'Booked', N'Booked')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'moduleStatusDeclined')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'booking', N'moduleStatusDeclined', N'Declined', N'Declined')
END;