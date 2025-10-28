-- Translation migration for AutoAddToSupplierOrder field
-- Date: 2025-10-27
-- Description: Adds translation for autoAddToSupplierOrder key in product section

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'product' AND [Key] = 'autoAddToSupplierOrder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'product', N'autoAddToSupplierOrder', N'Auto add to supplier order', N'Legg til automatisk i leverandørordre', N'Auto add to supplier order', N'Auto add to supplier order')
END;
