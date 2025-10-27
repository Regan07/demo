ALTER TABLE OrderStatusList 
	ADD IsCancelled bit NULL, IsRemovedFromOrderList bit NULL;

GO;

DECLARE @newId INT;

INSERT INTO OrderStatusList (Name, Color, Status, IsInternal, ExcludeFromResourceCalendar, IsClosed, IsCancelled, IsRemovedFromOrderList)
    VALUES ('cancelled', '#DF2A2A', 999, 1, 1, 1 ,1, 1);

SET @newId = SCOPE_IDENTITY();

UPDATE OrderStatusList
	SET Status = @newId
	WHERE Id = @newId;