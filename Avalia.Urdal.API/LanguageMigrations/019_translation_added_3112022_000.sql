IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'actualCostFromERPCalculatedSum')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'actualCostFromERPCalculatedSum', N'Calc. sum exl. vat (from all Sup.Inv)', N'Calc. sum exl. vat (from all Sup.Inv)')
END;