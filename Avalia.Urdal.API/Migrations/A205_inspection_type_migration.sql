-- Delete the existing types
DELETE FROM InspectionType;
DELETE FROM EquipmentInspectionType;

-- Check if InspectionBy is 'default_inspection'
IF EXISTS (SELECT 1 FROM SystemConfiguration WHERE InspectionBy = 'default_inspection')
BEGIN
    

    -- Insert the default inspection type
    INSERT INTO InspectionType (
        [Name]
       ,[ControlType]
       ,[Interval]
       ,[SetDueDateToEndOfMonth]
       ,[DefaultChoice])
    VALUES
       ('Sakkyndig kontroll', 'Expert', 12, 1, 1);

    -- Update all inspections with the new TypeId
    UPDATE Inspection 
    SET [TypeId] = (SELECT TOP (1) Id FROM InspectionType);

    -- Insert new records into EquipmentInspectionType based on equipment data
    INSERT INTO [EquipmentInspectionType]
        ([EquipmentId]
        ,[ControlTypeId]
        ,[ChecklistId]
        ,[ServiceInterval]
        ,[CalculatedLastVisitDate]
        ,[CalculatedNextVisitDate])
    SELECT 
        Equipment.Id, 
        (SELECT TOP (1) Id FROM InspectionType), 
        Equipment.Checklist_Id,
        Equipment.ServiceInterval,
        Equipment.CalculatedLastVisitDate, 
        Equipment.CalculatedNextVisitDate  
    FROM Equipment;
END
ELSE
BEGIN

	INSERT INTO InspectionType (
        [Name]
       ,[ControlType]
       ,[Interval]
       ,[SetDueDateToEndOfMonth]
       ,[DefaultChoice])
    VALUES
       ('Periodisk', 'periodic', 12, 1, 1);

	-- Insert new records into EquipmentInspectionType based on equipment data
    INSERT INTO [EquipmentInspectionType]
        ([EquipmentId]
        ,[ControlTypeId]
        ,[ChecklistId]
        ,[ServiceInterval]
        ,[CalculatedLastVisitDate]
        ,[CalculatedNextVisitDate])
    SELECT 
        Equipment.Id, 
        (SELECT TOP (1) Id FROM InspectionType), 
        Equipment.Checklist_Id,
        Equipment.ServiceInterval,
        Equipment.CalculatedLastVisitDate, 
        Equipment.CalculatedNextVisitDate  
    FROM Equipment;

END