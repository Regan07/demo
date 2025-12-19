ALTER TABLE EquipmentPaginationView
    ADD [HourMeter] decimal(18, 2) NULL,
        [Daily_Checklist_Id] int NULL,
        [DeactivateNotification] bit NULL;

GO

Update EquipmentPaginationView Set [HourMeter] = (Select [HourMeter] From Equipment Where Equipment.Id = EquipmentPaginationView.EquipmentId);
Update EquipmentPaginationView Set [Daily_Checklist_Id] = (Select [Daily_Checklist_Id] From Equipment Where Equipment.Id = EquipmentPaginationView.EquipmentId);
Update EquipmentPaginationView Set [DeactivateNotification] = (Select [DeactivateNotification] From Equipment Where Equipment.Id = EquipmentPaginationView.EquipmentId);

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_UpdateEquipmentPaginationView.sql' ,0);

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_PaginateEquipments.sql' ,0);

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_GetEquipmentPaginationTotalCount.sql' ,0);