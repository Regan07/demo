UPDATE [SystemCustomization] set Value = 
	JSON_MODIFY([Value], 'append $', JSON_QUERY(N'{"key":"totalDB","isactive":false,"order":12}')) 
	WHERE [Key] = 'orderdashboard_chartbars';
GO