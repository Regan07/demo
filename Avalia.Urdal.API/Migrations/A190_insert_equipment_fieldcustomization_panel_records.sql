
DECLARE @machineServiceEnabled BIT = 0;

SET @machineServiceEnabled = IIF((SELECT Equipment_As_Machine FROM SystemConfiguration) = 1, 1, 0);


DECLARE @equipment_As_TrackingDevice BIT = 0;

SET @equipment_As_TrackingDevice = IIF((SELECT Equipment_As_TrackingDevice FROM SystemConfiguration) = 1, 1, 0);


DECLARE @equipment_Having_Sensors BIT = 0;

SET @equipment_Having_Sensors = IIF((SELECT Equipment_Having_Sensors FROM SystemConfiguration) = 1, 1, 0);



-- common fields 

INSERT INTO [dbo].[FieldCustomization] ([Module], [Type], [FieldName], [Label], [OrderIndex], [IsVisible])
VALUES 
    ('equipment', 'panel', 'equipment_parts', 'message.equipment.serialNumber', 1, (IIF (@machineServiceEnabled != 1, 1, 0))),
    ('equipment', 'panel', 'equipment_refrigerants', 'message.equipment.refrigerantDetails', 2, (IIF (@machineServiceEnabled != 1, 1, 0))),
    ('equipment', 'panel', 'equipment_products', 'message.layout.products', 3, 1),

    ('equipment', 'panel', 'equipment_sensor_details', 'message.equipment.sensorDetails', 3, (IIF (@equipment_Having_Sensors = 1, 1, 0))),
    ('equipment', 'panel', 'equipment_tracking_device_details', 'message.equipment.trackingDeviceDetails', 3, (IIF (@equipment_As_TrackingDevice = 1, 1, 0))),
    ('equipment', 'panel', 'equipment_details', 'message.equipment.equipmentDetails', 3, (IIF (@machineServiceEnabled = 1, 1, 0))),
    
    ('equipment', 'panel', 'equipment_history', 'message.invoice.history', 3, 1),
    ('equipment', 'panel', 'equipment_default_text', 'message.common.defaultText', 3, 1);


Update [FieldCustomization] Set [IsVisibleInPwa] = [IsVisible] Where Module = 'equipment';