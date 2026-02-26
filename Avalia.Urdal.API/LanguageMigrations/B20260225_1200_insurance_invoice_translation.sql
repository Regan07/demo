
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'invoice' AND [Key] = 'insurance')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'invoice', N'insurance', N'Insurance', N'Forsikringssak', N'Insurance', N'Insurance')
END;
