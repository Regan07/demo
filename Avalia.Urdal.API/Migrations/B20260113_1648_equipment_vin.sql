ALTER TABLE [Equipment]
    ADD Vin varchar(2000) NULL;

ALTER TABLE [EquipmentPaginationView]
    ADD Vin varchar(2000) NULL;

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_PaginateEquipments.sql' ,0);

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_GetEquipmentPaginationTotalCount.sql' ,0);

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_UpdateEquipmentPaginationView.sql' ,0);

UPDATE [ListConfiguration] SET VisibleColumns = JSON_MODIFY(VisibleColumns, 'append $', 'vin') WHERE Module = 'equipment_filter_list';

INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsVisibleInPwa], [IsRequired], [Type])
VALUES
    ('equipment', 'vin', 'message.equipment.vin', (select TOP(1) OrderIndex from FieldCustomization where FieldName = 'swl' AND module = 'equipment') + 1, 0, 0, 0, 'field');