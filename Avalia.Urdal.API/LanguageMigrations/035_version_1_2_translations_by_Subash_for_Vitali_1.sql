IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'pricesInfo' AND [Key] = 'pricesAndFinance')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'pricesInfo', N'pricesAndFinance', N'Prices', N'Priser', N'Prices', N'Prices')
END
ELSE 
    UPDATE [dbo].[Translation] set [No_Value] = 'Priser' WHERE [SectionKey] = 'pricesInfo' AND [Key] = 'pricesAndFinance';

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'pricesInfo' AND [Key] = 'fixesPrices')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'pricesInfo', N'fixesPrices', N'Fixed prices', N'Fastpris', N'Fixed prices', N'Fixed prices')
END
ELSE 
    UPDATE [dbo].[Translation] set [No_Value] = 'Fastpris' WHERE [SectionKey] = 'pricesInfo' AND [Key] = 'fixesPrices';

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'pricesInfo' AND [Key] = 'obsoleteHours')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'pricesInfo', N'obsoleteHours', N'OBSOLETE! Hours discounts and earnings', N'AVVIKLES! Timer rabatter og avanse', N'OBSOLETE! Hours discounts and earnings', N'OBSOLETE! Hours discounts and earnings')
END
ELSE 
    UPDATE [dbo].[Translation] set [No_Value] = 'AVVIKLES! Timer rabatter og avanse' WHERE [SectionKey] = 'pricesInfo' AND [Key] = 'obsoleteHours';


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'pricesInfo' AND [Key] = 'obsoleteProducts')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'pricesInfo', N'obsoleteProducts', N'OBSOLETE! Product earnings', N'AVVIKLES!: Produkt fortjeneste', N'OBSOLETE! Product earnings', N'OBSOLETE! Product earnings')
END
ELSE 
    UPDATE [dbo].[Translation] set [No_Value] = 'AVVIKLES!: Produkt fortjeneste' WHERE [SectionKey] = 'pricesInfo' AND [Key] = 'obsoleteProducts';

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'pricesInfo' AND [Key] = 'discountAndMargin')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'pricesInfo', N'discountAndMargin', N'Product discounts and margins', N'Produkt avanse og rabatter', N'Product discounts and margins', N'Product discounts and margins')
END
ELSE 
    UPDATE [dbo].[Translation] set [No_Value] = 'Produkt avanse og rabatter' WHERE [SectionKey] = 'pricesInfo' AND [Key] = 'discountAndMargin';

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'pricesInfo' AND [Key] = 'fixedHoursRate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'pricesInfo', N'fixedHoursRate', N'Fixed hour rates', N'Faste timesatser', N'Fixed hour rates', N'Fixed hour rates')
END
ELSE 
    UPDATE [dbo].[Translation] set [No_Value] = 'Faste timesatser' WHERE [SectionKey] = 'pricesInfo' AND [Key] = 'fixedHoursRate';

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'pricesInfo' AND [Key] = 'fixedProductsRate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'pricesInfo', N'fixedProductsRate', N'Fixed product prices', N'Faste produktpriser', N'Fixed product prices', N'Fixed product prices')
END
ELSE 
    UPDATE [dbo].[Translation] set [No_Value] = 'Faste produktpriser' WHERE [SectionKey] = 'pricesInfo' AND [Key] = 'fixedProductsRate';

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'productMarginAndDiscount')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'settings', N'productMarginAndDiscount',
    N'Product margins and discounts',
    N'Produkt avanse og rabatter',
    N'Product margin and discount',
    N'Product margin and discount'
)
END
ELSE 
    UPDATE [dbo].[Translation] set [No_Value] = 'Produkt avanse og rabatter' WHERE [SectionKey] = 'settings' AND [Key] = 'productMarginAndDiscount';


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'marginDiscountMatrixNote')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'settings', N'marginDiscountMatrixNote',
    N'These settings will only apply to customers where «Use global settings» is activated. It is activated by default for new customers. Margin is calculated from the cost and Discount is calculated from sales price. Leave blank for no discount or margin applied. Set to any other value to activate the calculation.',
    N'Disse innstillingene vil kun gjelde for kunder hvor "Bruk globale innstillinger" er aktivert. Dette er aktivert som standard for nye kunder. Avanse legges til kostprisen og rabatt trekkes fra salgsprisen. La feltet stå tomt hvis rabatt eller avanse ikke skal brukes.',
    N'These settings will only apply to customers where «Use global settings» is activated. It is activated by default for new customers. Margin is calculated from the cost and Discount is calculated from sales price. Leave blank for no discount or margin applied. Set to any other value to activate the calculation.',
    N'These settings will only apply to customers where «Use global settings» is activated. It is activated by default for new customers. Margin is calculated from the cost and Discount is calculated from sales price. Leave blank for no discount or margin applied. Set to any other value to activate the calculation.'
)
END
ELSE 
    UPDATE [dbo].[Translation] set [No_Value] = 'Disse innstillingene vil kun gjelde for kunder hvor "Bruk globale innstillinger" er aktivert. Dette er aktivert som standard for nye kunder. Avanse legges til kostprisen og rabatt trekkes fra salgsprisen. La feltet stå tomt hvis rabatt eller avanse ikke skal brukes.' WHERE [SectionKey] = 'settings' AND [Key] = 'marginDiscountMatrixNote';

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'products' AND [Key] = 'margin')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'products', N'margin',
    N'Margin',
    N'Avanse',
    N'Margin',
    N'Margin'
)
END
ELSE 
    UPDATE [dbo].[Translation] set [No_Value] = 'Avanse' WHERE [SectionKey] = 'products' AND [Key] = 'margin';

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'pricesInfo' AND [Key] = 'useGlobalSettings')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'pricesInfo', N'useGlobalSettings', N'Use global settings', N'Bruk globale innstillinger', N'Use global settings', N'Use global settings')
END
ELSE 
    UPDATE [dbo].[Translation] set [No_Value] = 'Bruk globale innstillinger' WHERE [SectionKey] = 'pricesInfo' AND [Key] = 'useGlobalSettings';

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'pricesInfo' AND [Key] = 'setCostEnabled')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'pricesInfo', N'setCostEnabled', 
    N'It is a cost price customer. Cannot set margins or discounts. Please change customertype to activate this section.', 
    N'Dette er en kostpris kunde. Rabatter og marginer er deaktivert. Vennligst endre kundetype for å aktivere dette', 
    N'It is a cost price customer. Cannot set margins or discounts. Please change customertype to activate this section.', 
    N'It is a cost price customer. Cannot set margins or discounts. Please change customertype to activate this section.')
END
ELSE 
    UPDATE [dbo].[Translation] set [No_Value] = 'Dette er en kostpris kunde. Rabatter og marginer er deaktivert. Vennligst endre kundetype for å aktivere dette' WHERE [SectionKey] = 'pricesInfo' AND [Key] = 'setCostEnabled';