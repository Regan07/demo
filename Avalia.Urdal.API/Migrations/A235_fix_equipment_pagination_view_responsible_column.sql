ALTER TABLE EquipmentPaginationView
DROP COLUMN Responsible_Id;

Go


ALTER TABLE EquipmentPaginationView
Add Responsible_Id INT;

Go

Update EquipmentPaginationView Set Responsible_Id = (Select Responsible_Id From Equipment Where Equipment.Id = EquipmentPaginationView.EquipmentId);


Update EquipmentPaginationView Set Responsible_Name = (Select [Name] From [User] Where [User].Id = EquipmentPaginationView.Responsible_Id);

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_UpdateEquipmentPaginationView.sql' ,0);