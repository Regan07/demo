
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'serviceReport' AND [Key] = 'techinician')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'serviceReport', N'techinician', N'Tekniker', N'Tekniker', N'Tekniker', N'Tekniker')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'serviceReport' AND [Key] = 'completedDate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'serviceReport', N'completedDate', N'Utført dato', N'Utført dato', N'Utført dato', N'Utført dato')
END;
