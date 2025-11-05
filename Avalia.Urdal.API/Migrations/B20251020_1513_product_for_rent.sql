ALTER TABLE [Product] 
    ADD [IsForRent] bit;

GO

INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsVisibleInPwa], [IsRequired], [Type])
VALUES 
    ('product', 'isforrent', 'message.product.isForRent', 11, 1, 1, 0, 'field');
GO