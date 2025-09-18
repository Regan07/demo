ALTER TABLE [WarehouseOrder]
  ADD [OtherRef] VARCHAR(255) NULL;

GO

INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsRequired], [Type])
VALUES
    ('supplierorder', 'otherref', 'message.order.otherRef', 12, 1, 0, 'field');