ALTER TABLE Equipment
	 Add CustomTickbox bit NULL;

GO

ALTER TABLE EquipmentPaginationView
    Add CustomTickbox bit NULL;

GO

INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsVisibleInPwa], [IsRequired], [Type])
VALUES
    ('equipment', 'customtickbox', 'message.equipment.customTickbox', (select TOP(1) OrderIndex from FieldCustomization where FieldName = 'vin' AND module = 'equipment') + 1, 0, 0, 0, 'field');

GO

UPDATE [ListConfiguration] SET VisibleColumns = JSON_MODIFY(VisibleColumns, 'append $', 'customtickbox') WHERE Module = 'equipment_filter_list';

GO

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_UpdateEquipmentPaginationView.sql' ,0);
           
INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_PaginateEquipments.sql' ,0);
       
INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_GetEquipmentPaginationTotalCount.sql' ,0);