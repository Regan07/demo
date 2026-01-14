INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [Type], 
		[OrderIndex], [IsVisible], [IsVisibleInPwa], [ShowInsidePanelOnPwa])
VALUES 
	('order', 'customcomment', 'message.order.customComment', 'field',
	(select TOP(1) OrderIndex from FieldCustomization where FieldName = 'admincomments' And [Module] = 'order') + 1, 1, 1, 1);

GO