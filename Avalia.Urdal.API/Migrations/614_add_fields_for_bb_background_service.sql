ALTER TABLE Customer
Add CreatedFrom varchar(255);

GO
ALTER TABLE ProductStockHistory
Add OcOrderId int, SbOrderId int;