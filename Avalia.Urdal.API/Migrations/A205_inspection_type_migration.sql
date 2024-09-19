-- Delete the existing types
DELETE FROM InspectionControlType;
DELETE FROM EquipmentInspectionDetail;

-- Check if InspectionBy is 'default_inspection'
IF EXISTS (SELECT 1 FROM SystemConfiguration WHERE InspectionBy = 'default_inspection')
BEGIN
    

    -- Insert the default inspection type
    INSERT INTO InspectionControlType (
        [Name]
       ,[ControlType]
       ,[Interval]
       ,[SetDueDateToEndOfMonth]
       ,[DefaultChoice])
    VALUES
       ('Sakkyndig kontroll', 'Expert', 12, 1, 1);

    -- Update all inspections with the new TypeId
    UPDATE Inspection 
    SET [TypeId] = (SELECT TOP (1) Id FROM InspectionControlType);

END
ELSE
BEGIN

	INSERT INTO InspectionControlType (
        [Name]
       ,[ControlType]
       ,[Interval]
       ,[SetDueDateToEndOfMonth]
       ,[DefaultChoice])
    VALUES
       ('Periodisk', 'periodic', 12, 1, 1);

END


-- Insert new records into EquipmentInspectionDetail based on equipment data
INSERT INTO [EquipmentInspectionDetail]
    ([EquipmentId]
    ,[ControlTypeId]
    ,[ChecklistId]
    ,[ServiceInterval]
    ,[CalculatedLastVisitDate]
    ,[CalculatedNextVisitDate])
SELECT 
    Equipment.Id, 
    (SELECT TOP (1) Id FROM InspectionControlType), 
    Equipment.Checklist_Id,
    Equipment.ServiceInterval,
    Equipment.CalculatedLastVisitDate, 
    Equipment.CalculatedNextVisitDate  
FROM Equipment;