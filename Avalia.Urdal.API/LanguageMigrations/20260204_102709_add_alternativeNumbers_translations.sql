
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'product' AND [Key] = 'alternativeNumbers')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'product', N'alternativeNumbers', N'Alternative Numbers', N'Alternative Numbers', N'Alternative Numbers', N'Alternative Numbers')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'product' AND [Key] = 'alternativeNumber')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'product', N'alternativeNumber', N'Alternative Number', N'Alternative Number', N'Alternative Number', N'Alternative Number')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'product' AND [Key] = 'alternativeProducts')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'product', N'alternativeProducts', N'Alternative products', N'Alternative products', N'Alternative products', N'Alternative products')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'product' AND [Key] = 'relationType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'product', N'relationType', N'Relation type', N'Relation type', N'Relation type', N'Relation type')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'product' AND [Key] = 'relationReplaceUp')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'product', N'relationReplaceUp', N'Replaced by (use up stock)', N'Replaced by (use up stock)', N'Replaced by (use up stock)', N'Replaced by (use up stock)')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'product' AND [Key] = 'relationReplaceScrap')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'product', N'relationReplaceScrap', N'Replaced by (scrap)', N'Replaced by (scrap)', N'Replaced by (scrap)', N'Replaced by (scrap)')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'product' AND [Key] = 'relationAlternative')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'product', N'relationAlternative', N'Alternative', N'Alternative', N'Alternative', N'Alternative')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'product' AND [Key] = 'replacementAvailable')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'product', N'replacementAvailable', N'Replacement Product Available', N'Replacement Product Available', N'Replacement Product Available', N'Replacement Product Available')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'product' AND [Key] = 'alternativesAvailable')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'product', N'alternativesAvailable', N'Alternative Products Available', N'Alternative Products Available', N'Alternative Products Available', N'Alternative Products Available')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'product' AND [Key] = 'selectedProduct')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'product', N'selectedProduct', N'Selected Product', N'Selected Product', N'Selected Product', N'Selected Product')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'product' AND [Key] = 'currentStock')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'product', N'currentStock', N'Current Stock', N'Current Stock', N'Current Stock', N'Current Stock')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'product' AND [Key] = 'recommendedReplacement')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'product', N'recommendedReplacement', N'Recommended Replacement', N'Recommended Replacement', N'Recommended Replacement', N'Recommended Replacement')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'product' AND [Key] = 'otherAlternatives')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'product', N'otherAlternatives', N'Other Alternatives', N'Other Alternatives', N'Other Alternatives', N'Other Alternatives')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'product' AND [Key] = 'availableAlternatives')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'product', N'availableAlternatives', N'Available Alternatives', N'Available Alternatives', N'Available Alternatives', N'Available Alternatives')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'product' AND [Key] = 'continueWithOriginal')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'product', N'continueWithOriginal', N'Continue with original', N'Continue with original', N'Continue with original', N'Continue with original')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'product' AND [Key] = 'productBlockedMsg')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'product', N'productBlockedMsg', N'This product is replaced by {productNumber} and cannot be sold.', N'Dette produktet er erstattet med {productNumber}. Kan ikke selges.', N'This product is replaced by {productNumber} and cannot be sold.', N'This product is replaced by {productNumber} and cannot be sold.')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'product' AND [Key] = 'alternativesAvailableMsg')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'product', N'alternativesAvailableMsg', N'Has alternatives', N'Has alternatives', N'Has alternatives', N'Has alternatives')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'product' AND [Key] = 'hasReplacement')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'product', N'hasReplacement', N'Has replacement', N'Har erstatning', N'Has replacement', N'Has replacement')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'product' AND [Key] = 'isReplacement')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'product', N'isReplacement', N'Is replacement', N'Erstatning', N'Is replacement', N'Is replacement')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'product' AND [Key] = 'hasAlternatives')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'product', N'hasAlternatives', N'Has alternatives', N'Har alternativer', N'Has alternatives', N'Has alternatives')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'product' AND [Key] = 'productIsScrapped')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'product', N'productIsScrapped', N'Product is scrapped', N'Produkt er skrapet', N'Product is scrapped', N'Product is scrapped')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'product' AND [Key] = 'productIsReplaced')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'product', N'productIsReplaced', N'Product is replaced', N'Produkt er erstattet', N'Product is replaced', N'Product is replaced')
END;