ALTER TABLE [SystemConfiguration]
	Add IsOrderInvoicedOnce bit NOT NULL Default(0);

GO

ALTER TABLE [OrderStatusList]
	Add IsResponsibleOrParticipantRequired bit NOT NULL Default(0);

GO

UPDATE [OrderStatusList] set IsResponsibleOrParticipantRequired = 1 where Name = 'toBeAssigned';
GO
UPDATE [OrderStatusList] set IsResponsibleOrParticipantRequired = 1 where Name = 'completed';
GO