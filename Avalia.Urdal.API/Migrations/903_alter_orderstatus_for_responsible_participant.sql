UPDATE [OrderStatusList] set IsResponsibleOrParticipantRequired = 0 where Name = 'toBeAssigned';
GO
UPDATE [OrderStatusList] set IsResponsibleOrParticipantRequired = 1 where Name = 'onGoing';
GO
UPDATE [OrderStatusList] set IsResponsibleOrParticipantRequired = 1 where Name = 'completed';
GO