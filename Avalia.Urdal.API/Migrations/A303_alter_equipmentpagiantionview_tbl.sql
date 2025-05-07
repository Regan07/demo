Alter Table EquipmentPaginationView 
	Add  Unit_Placement [varchar](max);

GO

Update EquipmentPaginationView  Set Unit_Placement = (Select Unit_Placement From Equipment Where Equipment.Id = EquipmentPaginationView.EquipmentId);

Go

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_PaginateEquipments.sql' ,0);

GO

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_UpdateEquipmentPaginationView.sql' ,0);

GO


