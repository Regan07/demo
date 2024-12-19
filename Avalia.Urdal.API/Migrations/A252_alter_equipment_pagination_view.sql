ALTER TABLE EquipmentPaginationView
    Add CustomerPriorityId INT,
        CustomerPriorityName varchar(250),
        InspectionDate Datetime;

Go


Update EquipmentPaginationView Set CustomerPriorityId = (Select [Priority] From Customer Where EquipmentPaginationView.Customer_Id = Customer.Id);


Update EquipmentPaginationView Set CustomerPriorityName = (Select [Name] From CustomerPriority Where CustomerPriority.Id = EquipmentPaginationView.CustomerPriorityId);



INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_UpdateEquipmentPaginationView.sql' ,0);

           
INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_PaginateEquipments.sql' ,0);

           
           
INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_GetEquipmentPaginationTotalCount.sql' ,0);

UPDATE [ListConfiguration] SET VisibleColumns = JSON_MODIFY(VisibleColumns, 'append $', 'customerpriority') WHERE Module = 'equipment_filter_list'

GO