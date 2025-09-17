ALTER TABLE [WarehouseOrder]
    ADD [Vat] decimal(18, 2) NULL;

GO

INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsRequired], [Type])
VALUES 
    ('supplierorder', 'vat', 'message.customer.vatId', 12, 0, 0, 'field')