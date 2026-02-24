IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'filterPriceList')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'customer', N'filterPriceList', N'Filter price list', N'Filtrer prisliste', N'Filter price list', N'Filter price list')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'selectProductGroups')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'customer', N'selectProductGroups', N'Select Product groups', N'Select Product groups', N'Select Product groups', N'Select Product groups')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'excludeZeroSalePrice')
    BEGIN
        INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'customer', N'excludeZeroSalePrice', N'Exclude products with 0 sales price', N'Ikke ta med varer med 0 i salgspris', N'Exclude products with 0 sales price', N'Exclude products with 0 sales price')
    END;
ELSE 
    BEGIN
        UPDATE [dbo].[Translation] SET [No_Value] = 'Ikke ta med varer med 0 i salgspris' where [SectionKey] = 'customer' AND [Key] = 'excludeZeroSalePrice'
    END;