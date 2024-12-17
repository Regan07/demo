IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'declinedOptions')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'booking', N'declinedOptions', N'Declined options', N'Declined options', N'Declined options', N'Declined options')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'decOptServiceLater')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'booking', N'decOptServiceLater', N'Service wanted later', N'Service wanted later', N'Service wanted later', N'Service wanted later')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'decOptDontNeedServ')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'booking', N'decOptDontNeedServ', N'Don''t need service this year', N'Don''t need service this year', N'Don''t need service this year', N'Don''t need service this year')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'decOptWantNewEq')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'booking', N'decOptWantNewEq', N'Want offer for new equipment', N'Want offer for new equipment', N'Want offer for new equipment', N'Want offer for new equipment')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'decOptMovedAddr')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'booking', N'decOptMovedAddr', N'I have moved from address', N'I have moved from address', N'I have moved from address', N'I have moved from address')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'decOptOther')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'booking', N'decOptOther', N'Other, please contact', N'Other, please contact', N'Other, please contact', N'Other, please contact')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'useDefault')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'booking', N'useDefault', N'Use default', N'Use default', N'Use default', N'Use default')
END;