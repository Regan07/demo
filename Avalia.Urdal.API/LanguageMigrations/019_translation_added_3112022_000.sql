IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'actualCostFromERPCalculatedSum')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'actualCostFromERPCalculatedSum', N'Actual cost (Calculated by ERP from all Sup.Inv)', N'Actual cost (Calculated by ERP from all Sup.Inv)')
END;