Update [dbo].[Translation] Set 
[Key] = 'sumExcludingVatFromERP',
En_Value = 'Sum from ERP (exl. vat)',
No_Value = 'Sum fra ERP (Eksl. mva)'
Where SectionKey = 'order' AND [Key] = 'sumExcludingVat'

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'calculatedSumExVat')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'calculatedSumExVat', N'Calc. sum exl. vat', N'Kalk. sum eksl. mva')
END;