ALTER TABLE [EquipmentProduct]
  ADD
    [ProductNumber] varchar(100),
    [ProductName] varchar(1000);
GO

UPDATE ep
SET
    ep.ProductNumber = p.[Number],
    ep.ProductName   = p.[Name]
FROM EquipmentProduct ep
JOIN Product p ON p.Id = ep.ProductId;
