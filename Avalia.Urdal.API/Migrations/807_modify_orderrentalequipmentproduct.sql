Alter table OrderRentalEquipmentProduct
Add
	ProductNumber varchar(100),
	ProductName varchar(1000)

GO

Update OrderRentalEquipmentProduct Set ProductNumber = (select Product.Number from Product where Product.Id = OrderRentalEquipmentProduct.ProductId)
GO

Update OrderRentalEquipmentProduct Set ProductName = (select Product.[Name] from Product where Product.Id = OrderRentalEquipmentProduct.ProductId)