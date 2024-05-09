 IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'showAsIframe')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'common', N'showAsIframe', N'Show as iframe', N'Vis som iframe',  N'Show as iframe', N'Show as iframe')
END 

 IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'powerBI')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'common', N'powerBI', N'Power BI', N'Power BI',  N'Power BI', N'Power BI')
END 

 IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'sendSeparateMail')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'common', N'sendSeparateMail', N'Send seperate mail to each recipient', N'Send separate epost til hver mottaker',  N'Send seperate mail to each recipient', N'Send seperate mail to each recipient')
END 