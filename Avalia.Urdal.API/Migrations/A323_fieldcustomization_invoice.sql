INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsVisibleInPwa], [IsRequired], [Type])
VALUES 
    ('invoice', 'number', 'message.invoice.invoiceNumber', 1, 1, 1, 1, 'field'),
    ('invoice', 'customername', 'message.timer.toInvoice', 2, 1, 1, 1, 'field'),
    ('invoice', 'your_reference', 'message.invoice.yourReference', 3, 1, 1, 0, 'field'),
    ('invoice', 'completed_date', 'message.invoice.completedDate', 4, 1, 1, 0, 'field'),
    ('invoice', 'payment_term', 'message.invoice.pmtTerms', 5, 1, 1, 0, 'field'),
    ('invoice', 'referencecomment', 'message.invoice.reference', 6, 1, 1, 0, 'field'),
    ('invoice', 'your_contact', 'message.invoice.yourContact', 7, 1, 1, 0, 'field'),
    ('invoice', 'our_reference', 'message.invoice.ourReference', 8, 1, 1, 0, 'field'),
    ('invoice', 'invoice_date', 'message.invoice.invoicedDate', 9, 1, 1, 1, 'field'),
    ('invoice', 'due_date', 'message.invoice.duedate', 10, 1, 1, 1, 'field'),
    ('invoice', 'building_list', 'message.facilities.address', 11, 1, 1, 0, 'field'),
    ('invoice', 'equipment_list', 'message.equipment.equipmentNumber', 12, 1, 1, 0, 'field'),
    ('invoice', 'comments', 'message.invoice.description', 13, 1, 1, 0, 'field'),
    ('invoice', 'tasks_performed', 'message.order.tasksPerformed', 14, 1, 1, 0, 'field'),
    ('invoice', 'order_checklist', 'message.layout.checklists', 15, 1, 1, 0, 'field');