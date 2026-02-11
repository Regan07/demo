INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsVisibleInPWA], [Type])
VALUES 
	('order', 'occuronspecificdays', 'message.order.specificDates', (select TOP(1) OrderIndex from FieldCustomization where FieldName = 'servicecontractmonth' AND [Module] = 'order') + 1, 0, 0, 'field');
GO