-- On EquipmentInspectionDetail table
CREATE NONCLUSTERED INDEX IX_EquipmentInspectionDetail_EquipmentId_ControlTypeId 
ON EquipmentInspectionDetail (EquipmentId, ControlTypeId) 
INCLUDE (CalculatedLastVisitDate, CalculatedNextVisitDate, ServiceInterval);

-- On Inspection table  
CREATE NONCLUSTERED INDEX IX_Inspection_EquipmentId_TypeId_Date 
ON Inspection (EquipmentId, TypeId, Date DESC) 
INCLUDE (Status);

-- On InspectionControlType table
CREATE NONCLUSTERED INDEX IX_InspectionControlType_Id 
ON InspectionControlType (Id) 
INCLUDE (SetDueDateToEndOfMonth);