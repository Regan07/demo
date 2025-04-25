INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsRequired], [IsVisibleInPwa], [Type])
VALUES 
    ('inspection', 'controlnumber', 'message.common.controlNumber', 1, 1, 1, 1, 'field'),
    ('inspection', 'equipmentid', 'message.layout.equipment', 2, 1, 1, 1, 'field'),
    ('inspection', 'typeid', 'message.common.typee', 3, 1, 0, 1, 'field'),
	('inspection', 'orderid', 'message.common.order', 4, 1, 0, 1, 'field'),
	('inspection', 'date', 'message.equipment.inspectionDate', 5, 1, 0, 1, 'field'),
	('inspection', 'nextinspection', 'message.inspection.inspectionDue', 6, 1, 0, 1, 'field'),
	('inspection', 'status','message.common.status', 7, 1, 0, 1, 'field'),
	('inspection', 'checklisttemplateid', 'message.layout.checklists', 8, 1, 0, 1, 'field'),
	('inspection', 'inspectedby', 'message.common.inspectedBy', 9, 1, 0, 1, 'field'),
	('inspection', 'customername', 'message.customer.customerName', 10, 1, 0, 1, 'field'),
	('inspection', 'contactid', 'message.customer.contact', 11, 1, 0, 1, 'field'),
	('inspection', 'sourceforchange', 'message.inspection.sourceForChange', 12, 1, 0, 1, 'field'),
	('inspection', 'reasonforchange','message.inspection.reasonForChange', 13, 1, 0, 1, 'field'),
	('inspection', 'ishidden','message.common.hidden', 14, 1, 0, 1, 'field'),
	('inspection', 'customersignature', 'message.customer.customerSign', 15, 1, 0, 1, 'field'),
	('inspection', 'inspectorsignature', 'message.common.inspectorSign', 16, 0, 0, 0, 'field'),
	('inspection', 'responsiblesignature', 'message.common.responsibleSign', 17, 1, 0, 1, 'field');