
DECLARE @machineServiceEnabled BIT = 0;

SET @machineServiceEnabled = IIF((SELECT Equipment_As_Machine FROM SystemConfiguration) = 1, 1, 0);



DECLARE @makeEquipmentNumberAutoIncrement BIT = 0;

SET @makeEquipmentNumberAutoIncrement = IIF((SELECT MakeEquipmentNumberAutoIncrement FROM SystemConfiguration) = 1, 1, 0);

-- common fields 

INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible])
VALUES 
    ('equipment', 'id', 'message.equipment.sysId', 1, 1),
    ('equipment', 'customer_id', 'message.customer.customer', 2, 1),
    ('equipment', 'building_id', 'message.facilities.address', 3, 1),
    ('equipment', 'number', 'message.equipment.number', 4, 1),
    ('equipment', 'machine', 'message.equipment.machine', 5, 1),
    ('equipment', 'type_id', 'message.settings.equipmentType', 7, 1),
    ('equipment', 'fabricate_id', 'message.equipment.producer', 8, 1),
    ('equipment', 'model_id', 'message.products.model', 9, 1),
    ('equipment', 'serial_number', 'message.equipment.serialNumber', 16, 1),
    ('equipment', 'barcode', 'message.equipment.barcode', 17, 1),
    ('equipment', 'checklist_id', 'message.equipment.checklist', 21, 1),
    ('equipment', 'daily_checklist_id', 'message.equipment.dailyChecklist', 22, 1),
    ('equipment', 'status_id', 'message.settings.equipmentStatus', 23, 1),
    ('equipment', 'serviceinterval', 'message.equipment.inspectionInterval', 25, 1),
    ('equipment', 'calculatednextvisitdate', 'message.inspection.inspectionDue', 26, 1),
    ('equipment', 'calculatedlastvisitdate', 'message.equipment.lastInspected', 27, 1),
    ('equipment', 'rentalpercentage', 'message.equipment.rentalPercentage', 28, 1),
    ('equipment', 'isactive', 'message.common.isActive', 35, 1),
    ('equipment', 'availableforrental', 'message.equipment.availableForRental', 35, 1),
    ('equipment', 'info', 'message.equipment.equipmentInfo', 41, 1),
    ('equipment', 'comment', 'message.common.comments', 42, 1),
    ('equipment', 'followup', 'message.equipment.followUp', 24, 1)
;

-- machine only fields

INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible])
VALUES 
    ('equipment', 'pnr', 'message.equipment.pnr', 4, IIF (@machineServiceEnabled = 1, 1, 0)),
    ('equipment', 'categoryid', 'message.equipment.equipmentCategory', 6, IIF (@machineServiceEnabled = 1, 1, 0)),
    ('equipment', 'model_details', 'message.equipment.modelDetail', 10, IIF (@machineServiceEnabled = 1, 1, 0)),
    ('equipment', 'location', 'message.equipment.location', 10, IIF (@machineServiceEnabled = 1, 1, 0)),
    ('equipment', 'hourmeter', 'message.equipment.hourmeter', 23, IIF (@machineServiceEnabled = 1, 1, 0)),
    ('equipment', 'year', 'message.common.year', 23, IIF (@machineServiceEnabled = 1, 1, 0)),
    ('equipment', 'swl', 'message.equipment.swl', 29, IIF (@machineServiceEnabled = 1, 1, 0)),
    ('equipment', 'responsible_id', 'message.common.responsible', 29, IIF (@machineServiceEnabled = 1, 1, 0)),
    ('equipment', 'customerreferencenumber', 'message.equipment.customerReferenceNr', 32, IIF (@machineServiceEnabled = 1, 1, 0)),
    ('equipment', 'kickback', 'message.order.kickback', 32, IIF (@machineServiceEnabled = 1, 1, 0)),
    ('equipment', 'iskickback', 'message.equipment.isKickback', 32, IIF (@machineServiceEnabled = 1, 1, 0)),
    ('equipment', 'deactivatenotification', 'message.equipment.deactivateNotification', 34, IIF (@machineServiceEnabled = 1, 1, 0))
;

-- if equipment as machine
INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible])
VALUES 
    ('equipment', 'warrenty_due', 'message.equipment.warrantyUntil', 22, IIF (@machineServiceEnabled = 1, 0, 1)),
	('equipment', 'install_date', 'message.equipment.installed', 24, IIF (@machineServiceEnabled = 1, 0, 1)),
	('equipment', 'isserviceagreement', 'message.equipment.serviceAgreement', 37, IIF (@machineServiceEnabled = 1, 0, 1)),
	('equipment', 'unit_placement', 'message.equipment.placement', 40, IIF (@machineServiceEnabled = 1, 0, 1)),
	('equipment', 'airvolume_supply', 'message.equipment.airVolumeSupply', 38, IIF (@machineServiceEnabled = 1, 0, 1)),
	('equipment', 'airvolume_deduction', 'message.equipment.airVolumeDeduction', 39, IIF (@machineServiceEnabled = 1, 0, 1));


Go 

Update [FieldCustomization] Set [IsVisibleInPwa] = [IsVisible], [Type] = 'field' Where Module = 'equipment'

GO

Update [FieldCustomization] Set [IsRequired] = 1 Where Module = 'equipment' AND  [FieldName] = 'customer_id'

GO

Update [FieldCustomization] Set [IsRequired] = 1 Where Module = 'equipment' AND  [FieldName] = 'serial_number'

GO

Update [FieldCustomization] Set [IsRequired] = (IIF (@machineServiceEnabled = 1 OR @makeEquipmentNumberAutoIncrement = 1, 0, 1)) Where Module = 'equipment' AND  [FieldName] = 'number'

GO