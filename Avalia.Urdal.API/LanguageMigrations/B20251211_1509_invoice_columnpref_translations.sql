IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'invoice' AND [Key] = 'yourContactColPref')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'invoice', N'yourContactColPref',
        N'Your contact',
        N'Deres ref',
        N'Your contact',
        N'Your contact')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'invoice' AND [Key] = 'referenceColPref')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'invoice', N'referenceColPref',
        N'Reference',
        N'Ref',
        N'Reference',
        N'Reference')
END;