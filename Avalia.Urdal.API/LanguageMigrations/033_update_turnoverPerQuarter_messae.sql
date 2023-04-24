Update [dbo].[Translation] Set 
	En_Value = 'Turnover per quarter',
	No_Value = 'Per kvartal Quarterly'
Where SectionKey = 'budget' AND [Key] = 'turnoverPerQuarter'
GO