
Update EquipmentPaginationView Set Comment = (Select Comment From Equipment Where Equipment.Id = EquipmentPaginationView.EquipmentId);

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_UpdateEquipmentPaginationView.sql' ,0);