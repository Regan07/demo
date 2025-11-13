INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsVisibleInPwa], [IsRequired], [Type])
VALUES ('product', 'calculatedistanceonorder', 'message.product.calculateDistanceOnOrder', (select TOP(1) OrderIndex from FieldCustomization where FieldName = 'setnodiscountandearning') + 1, 1, 1, 0, 'field');

GO

INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsVisibleInPwa], [IsRequired], [Type])
VALUES ('product', 'useaddress', 'message.product.useAddress', (select TOP(1) OrderIndex from FieldCustomization where FieldName = 'calculatedistanceonorder') + 1, 1, 1, 0, 'field');