UPDATE [SystemCustomization] set Value = 
	JSON_MODIFY([Value], 'append $', JSON_QUERY(N'{"key":"productCost","isactive":false,"order":7}')) 
	WHERE [Key] = 'orderdashboard_chartbars';
GO

UPDATE [SystemCustomization] set Value = 
	JSON_MODIFY([Value], 'append $', JSON_QUERY(N'{"key":"hourCost","isactive":false,"order":7}')) 
	WHERE [Key] = 'orderdashboard_chartbars';
GO