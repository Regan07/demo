INSERT INTO [dbo].[SystemConfiguration_V2]
           ([KeyName]
           ,[Value])
     VALUES
           ('ShouldStopCostAndSalePriceCalculationForOpenStructure', 'false');

GO

ALTER TABLE [OrderOverview]
	ADD UserEditedSalePrice bit NOT NULL DEFAULT(0);

GO


INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_GetOrderOverview.sql' ,0);

GO

ALTER TABLE [OfferOrderOverview]
	ADD UserEditedSalePrice bit NOT NULL DEFAULT(0),
	UserEditedCostPrice bit NOT NULL DEFAULT(0);

GO