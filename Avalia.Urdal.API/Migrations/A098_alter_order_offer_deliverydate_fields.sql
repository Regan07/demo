/* UPDATE [Order]
SET DeliveryDate = NULL
Go

UPDATE [Offer]
SET DeliveryDate = NULL
Go
*/

ALTER TABLE [Order]
ALTER COLUMN DeliveryDate VARCHAR(500)
Go

ALTER TABLE [Offer]
ALTER COLUMN DeliveryDate VARCHAR(500)
Go

EXEC sp_rename '[Order].DeliveryDate', 'DeliveryTime', 'COLUMN';
EXEC sp_rename '[Offer].DeliveryDate', 'DeliveryTime', 'COLUMN';
Go