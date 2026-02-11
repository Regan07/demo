ALTER TABLE [dbo].[Product]
ADD [CalculateBothWays] bit NULL;

INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsVisibleInPwa], [IsRequired], [Type])
VALUES ('product', 'calculatebothways', 'message.product.calculateBothWays', (select TOP(1) OrderIndex from FieldCustomization where FieldName = 'useaddress' AND [Module] = 'product') + 1, 1, 1, 0, 'field');