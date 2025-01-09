CREATE NONCLUSTERED INDEX IX_Inspection_Equipment_Type_Date
ON Inspection (EquipmentId, TypeId, Date DESC);