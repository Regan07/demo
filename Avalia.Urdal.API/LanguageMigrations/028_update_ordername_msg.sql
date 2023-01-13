Update [dbo].[Translation] Set 
	En_Value = 'Order name',
	No_Value = 'Ordre navn'
Where SectionKey = 'reports' AND [Key] = 'orderName'
GO