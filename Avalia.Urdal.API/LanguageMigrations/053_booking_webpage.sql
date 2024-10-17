IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'webpageText')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'booking', N'webpageText', N'Vi kommer til å være i ditt område i periode {date}. Din {record} trenger regelmessig tilsyn. Du kan reservere tid i kalender under', N'Vi kommer til å være i ditt område i periode {date}. Din {record} trenger regelmessig tilsyn. Du kan reservere tid i kalender under', N'Vi kommer til å være i ditt område i periode {date}. Din {record} trenger regelmessig tilsyn. Du kan reservere tid i kalender under', N'Vi kommer til å være i ditt område i periode {date}. Din {record} trenger regelmessig tilsyn. Du kan reservere tid i kalender under')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'booking' AND [Key] = 'kingRegards')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'booking', N'kingRegards', N'Med venlig hilsen', N'Med venlig hilsen', N'Med venlig hilsen', N'Med venlig hilsen')
END;