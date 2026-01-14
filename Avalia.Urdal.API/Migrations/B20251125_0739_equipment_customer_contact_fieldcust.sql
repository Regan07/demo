INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsVisibleInPwa], [IsRequired], [Type])
VALUES
    ('equipment', 'notifyemailcontactid', 'message.equipment.notifyEmailCustCont', (select TOP(1) OrderIndex from FieldCustomization WHERE module = 'equipment' ORDER BY OrderIndex DESC) + 1, 0, 0, 0, 'field');

GO

INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsVisibleInPwa], [IsRequired], [Type])
VALUES
    ('equipment', 'notifysmscontactid', 'message.equipment.notifySMSCustCont', (select TOP(1) OrderIndex from FieldCustomization WHERE module = 'equipment' ORDER BY OrderIndex DESC) + 1, 0, 0, 0, 'field');