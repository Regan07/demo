Update [dbo].[Translation] Set 
	En_Value = 'Set sale price from cost price',
	No_Value = 'Set sale price from cost price'
Where SectionKey = 'customer' AND [Key] = 'setCostpriceFromSaleprice'
GO

Update [dbo].[Translation] Set 
	[Key] = 'setSalepriceFromCostprice'
Where SectionKey = 'customer' AND [Key] = 'setCostpriceFromSaleprice'
GO