Delete from [dbo].[FieldCustomization] where [Module] = 'servicecontract';

GO

INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsRequired], [IsVisibleInPwa], [Type])
VALUES 
    ('servicecontract', 'number', 'message.inputType.number', 1, 1, 1, 1, 'field'),
    ('servicecontract', 'name', 'message.common.name', 2, 1, 1, 1, 'field'),
    ('servicecontract', 'customerid', 'message.customer.customer', 3, 1, 1, 1, 'field'),
    ('servicecontract', 'facilityid', 'message.servicecontract.facilityaddress', 4, 1, 0, 1, 'field'),
    ('servicecontract', 'type', 'message.common.type', 5, 1, 0, 1, 'field'),
    ('servicecontract', 'status', 'message.common.status', 6, 1, 0, 1, 'field'),
    ('servicecontract', 'startdate', 'message.order.startDate', 7, 1, 0, 1, 'field'),
    ('servicecontract', 'enddate', 'message.order.endDate', 8, 1, 0, 1, 'field'),
    ('servicecontract', 'interval', 'message.servicecontract.interval', 9, 1, 0, 1, 'field'),
    ('servicecontract', 'months', 'message.servicecontract.selectmonth', 10, 1, 0, 1, 'field'),
    ('servicecontract', 'estimatedhours', 'message.servicecontract.estimatedHours', 11, 1, 0, 1, 'field'),
    ('servicecontract', 'responsibleid', 'message.deviations.responsible', 12, 1, 0, 1, 'field'),
    ('servicecontract', 'comment', 'message.common.adminComments', 13, 1, 0, 1, 'field'),
    ('servicecontract', 'internalcomment', 'message.order.internalComments', 14, 1, 0, 1, 'field'),
    ('servicecontract', 'orderdescription', 'message.servicecontract.orderdescription', 15, 1, 0, 1, 'field');