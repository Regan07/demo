
Update EquipmentPaginationView Set [Model_Details] = (Select [Model_Details] From Equipment Where Equipment.Id = EquipmentPaginationView.EquipmentId);

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_UpdateEquipmentPaginationView.sql' ,0);

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_PaginateEquipments.sql' ,0);


INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_GetEquipmentPaginationTotalCount.sql' ,0);