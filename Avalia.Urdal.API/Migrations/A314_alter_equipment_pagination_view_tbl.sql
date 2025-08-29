ALTER TABLE EquipmentPaginationView
        Add Swl varchar(250);

Go

Update EquipmentPaginationView Set Swl = (Select Swl From Equipment Where Equipment.Id = EquipmentPaginationView.EquipmentId);

GO

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_UpdateEquipmentPaginationView.sql' ,0);

GO


INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_PaginateEquipments.sql' ,0);

GO