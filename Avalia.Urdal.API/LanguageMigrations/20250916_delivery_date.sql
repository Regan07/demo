IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'norfloReport' AND [Key] = 'requestedDelieveryDate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'norfloReport', N'requestedDelieveryDate', N'Requested delivery date', N'Requested delivery date', N'Requested delivery date', N'Requested delivery date')
END;
