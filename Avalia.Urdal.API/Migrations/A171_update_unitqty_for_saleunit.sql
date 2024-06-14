UPDATE [UnitMatrix] set Qty = 1 where Qty is null AND IsSaleUnit = 1;
GO

UPDATE [UnitMatrix] set Qty = 1 where Qty is not null and Qty > 1 AND IsSaleUnit = 1;

GO