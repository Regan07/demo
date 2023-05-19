alter table OrderRentalEquipment
Add
	IsInvoiced bit

GO

Update OrderRentalEquipment SET IsInvoiced = 1 where OrderRentalEquipment.RentEnd <= GETDATE()

GO