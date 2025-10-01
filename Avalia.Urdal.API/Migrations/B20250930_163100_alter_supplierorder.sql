ALTER TABLE [WarehouseOrder]
  ADD DeliveryTermId INT NULL;

GO

INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsRequired], [Type])
VALUES 
    ('supplierorder', 'deliverytermid', 'message.whOrder.deliveryTermId', 11, 0, 0, 'field')