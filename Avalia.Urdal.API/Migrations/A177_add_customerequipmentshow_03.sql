Alter table SystemConfiguration
	Add
		ShowEquipmentForNewCustomer bit;
GO

Alter table SystemConfiguration
	Add
		EquipmentSectionForCustomerType int;
GO

Update SystemConfiguration 
		Set ShowEquipmentForNewCustomer = 0;
GO