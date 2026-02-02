ALTER TABLE [EquipmentPaginationView]
    ADD CustomerReferenceNumber varchar(250) NULL;

GO

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_PaginateEquipments.sql' ,0);

GO

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_GetEquipmentPaginationTotalCount.sql' ,0);

GO

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_UpdateEquipmentPaginationView.sql' ,0);

GO

UPDATE [EquipmentPaginationView]
SET CustomerReferenceNumber = (
    SELECT CustomerReferenceNumber
    FROM [Equipment]
    WHERE [Equipment].Id = [EquipmentPaginationView].EquipmentId
);