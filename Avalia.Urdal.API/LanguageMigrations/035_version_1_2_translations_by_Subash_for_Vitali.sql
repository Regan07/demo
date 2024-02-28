IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'pricesInfo' AND [Key] = 'pricesAndFinance')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'pricesInfo', N'pricesAndFinance', N'Prices', N'Priser', N'Prices', N'Prices')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'pricesInfo' AND [Key] = 'fixesPrices')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'pricesInfo', N'fixesPrices', N'Fixed prices', N'Fastpris', N'Fixed prices', N'Fixed prices')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'pricesInfo' AND [Key] = 'obsoleteHours')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'pricesInfo', N'obsoleteHours', N'OBSOLETE! Hours discounts and earnings', N'AVVIKLES! Timer rabatter og avanse', N'OBSOLETE! Hours discounts and earnings', N'OBSOLETE! Hours discounts and earnings')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'pricesInfo' AND [Key] = 'obsoleteProducts')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'pricesInfo', N'obsoleteProducts', N'OBSOLETE! Product earnings', N'AVVIKLES!: Produkt fortjeneste', N'OBSOLETE! Product earnings', N'OBSOLETE! Product earnings')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'pricesInfo' AND [Key] = 'discountAndMargin')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'pricesInfo', N'discountAndMargin', N'Product discounts and margins', N'Produkt avanse og rabatter', N'Product discounts and margins', N'Product discounts and margins')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'pricesInfo' AND [Key] = 'fixedHoursRate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'pricesInfo', N'fixedHoursRate', N'Fixed hour rates', N'Faste timesatser', N'Fixed hour rates', N'Fixed hour rates')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'pricesInfo' AND [Key] = 'fixedProductsRate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'pricesInfo', N'fixedProductsRate', N'Fixed product prices', N'Faste produktpriser', N'Fixed product prices', N'Fixed product prices')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'productMarginAndDiscount')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'settings', N'productMarginAndDiscount',
    N'Product margins and discounts',
    N'Produkt avanse og rabatter',
    N'Product margin and discount',
    N'Product margin and discount'
)
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'marginDiscountMatrixNote')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'settings', N'marginDiscountMatrixNote',
    N'These settings will only apply to customers where «Use global settings» is activated. It is activated by default for new customers. Margin is calculated from the cost and Discount is calculated from sales price. Leave blank for no discount or margin applied. Set to any other value to activate the calculation.',
    N'Disse innstillingene vil kun gjelde for kunder hvor "Bruk globale innstillinger" er aktivert. Dette er aktivert som standard for nye kunder. Avanse legges til kostprisen og rabatt trekkes fra salgsprisen. La feltet stå tomt hvis rabatt eller avanse ikke skal brukes.',
    N'These settings will only apply to customers where «Use global settings» is activated. It is activated by default for new customers. Margin is calculated from the cost and Discount is calculated from sales price. Leave blank for no discount or margin applied. Set to any other value to activate the calculation.',
    N'These settings will only apply to customers where «Use global settings» is activated. It is activated by default for new customers. Margin is calculated from the cost and Discount is calculated from sales price. Leave blank for no discount or margin applied. Set to any other value to activate the calculation.'
)
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'products' AND [Key] = 'margin')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'products', N'margin',
    N'Margin',
    N'Avanse',
    N'Margin',
    N'Margin'
)
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'pricesInfo' AND [Key] = 'useGlobalSettings')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'pricesInfo', N'useGlobalSettings', N'Use global settings', N'Bruk globale innstillinger', N'Use global settings', N'Use global settings')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'pricesInfo' AND [Key] = 'setCostEnabled')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'pricesInfo', N'setCostEnabled', 
    N'It is a cost price customer. Cannot set margins or discounts. Please change customertype to activate this section.', 
    N'Dette er en kostpris kunde. Rabatter og marginer er deaktivert. Vennligst endre kundetype for å aktivere dette', 
    N'It is a cost price customer. Cannot set margins or discounts. Please change customertype to activate this section.', 
    N'It is a cost price customer. Cannot set margins or discounts. Please change customertype to activate this section.')
END;