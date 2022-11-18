Update [dbo].[Translation] Set
	En_Value = 'Actual cost (Overview)',
	No_Value = 'Faktisk kost (Grunnlag)'
Where SectionKey = 'order' AND [Key] = 'actualCost'

Update [dbo].[Translation] Set
	En_Value = 'All sup. inv + hours',
	No_Value = 'Alle lev. fakt. + timer'
Where SectionKey = 'order' AND [Key] = 'actualCostFromERPCalculatedSum'

Update [dbo].[Translation] Set
	En_Value = 'Actual cost + hours',
	No_Value = 'Faktisk kost + timer'
Where SectionKey = 'order' AND [Key] = 'actualCostOnlySupplierInvAndHours'