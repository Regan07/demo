
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'norfloReport' AND [Key] = 'paymentTerms')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'norfloReport', N'paymentTerms', N'Payment terms', N'Payment terms', N'Payment terms', N'Payment terms')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'norfloReport' AND [Key] = 'days')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'norfloReport', N'days', N'Days', N'Days', N'Days', N'Days')
END;