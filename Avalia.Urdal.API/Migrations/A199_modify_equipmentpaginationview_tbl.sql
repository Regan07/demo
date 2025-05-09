Alter table EquipmentPaginationView
Add
	Responsible_Name varchar(200),
	Responsible_Id int;

GO;

Update EquipmentPaginationView Set Responsible_Id = (Select Responsible_Id from Equipment Where Equipment.Id = EquipmentPaginationView.EquipmentId);

Update EquipmentPaginationView Set Responsible_Name = (Select [Name] from [User] Where [User].Id = EquipmentPaginationView.Responsible_Id);