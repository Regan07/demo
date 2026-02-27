
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'totalCostNok')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'order', N'totalCostNok', N'Total cost (NOK)', N'Totalt kostnad (NOK)', N'Total cost (NOK)', N'Total cost (NOK)')
END;