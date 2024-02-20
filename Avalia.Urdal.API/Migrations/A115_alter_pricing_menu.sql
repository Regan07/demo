-- Find the id of the record with ModuleId = 'timer' and Icon = 'mdi-timer-outline'
DECLARE @timerId INT
SELECT TOP 1 @timerId = Id
FROM [Urdal].[dbo].[WebPage]
WHERE ModuleId = 'timer' AND Icon = 'mdi-timer-outline'

-- Update the parent_id of the record where path = '/hour_pricing'
UPDATE [Urdal].[dbo].[WebPage]
SET parent_id = @timerId,
Name_EN = 'Employee cost', Name_NO = 'Kostnad per time',
Name_PO = 'Employee cost', Name_SW = 'Employee cost'
WHERE path = '/hour_pricing';