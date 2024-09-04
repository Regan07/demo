INSERT INTO [dbo].[TaskAssignee](TaskId, UserId)
SELECT Id, AssignedTo
FROM [dbo].[ToDo];