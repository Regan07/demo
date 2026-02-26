
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'workType' AND [Key] = 'excludefromverkstedsmateriel')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'workType', N'excludefromverkstedsmateriel', N'Exclude from Verkstedsmateriel calculation', N'Exclude from Verkstedsmateriel calculation', N'Exclude from Verkstedsmateriel calculation', N'Exclude from Verkstedsmateriel calculation')
END;