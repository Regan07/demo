Update ProductWarehouseLocation set 
	[MinQty] = (select top(1) MinQty from UnitMatrix Where UnitMatrix.ProductId = [ProductWarehouseLocation].ProductId Order by UnitMatrix.IsSupplier Desc),
	OrderQty = (select top(1) OrderQty from UnitMatrix Where UnitMatrix.ProductId = [ProductWarehouseLocation].ProductId Order by UnitMatrix.IsSupplier Desc),
	UnitId = (select top(1) UnitId from UnitMatrix Where UnitMatrix.ProductId = [ProductWarehouseLocation].ProductId Order by UnitMatrix.IsSupplier Desc);