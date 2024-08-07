CREATE OR ALTER PROCEDURE [dbo].[P_GetFGasReport]
@customerIds varchar(max)

AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	select * from (
		Select 
			EquipmentRefrigerantDetail.*,
			Equipment.Id AS Equipment_Id,
			Refrigerant.Name as Refrigerant_Name,
			Equipment.Customer_Id,
			Customer.Name as CustomerName,

			CASE 
				WHEN Customer.Address IS NOT NULL AND Customer.Address <> '' THEN 
					CONCAT(Customer.Address, ', ', Customer.PostCode, ' ', Customer.City)
				ELSE 
					CONCAT(Customer.PostCode, ' ', Customer.City)
			END AS CustomerFullAddress,

			Equipment.Info AS Equipment_Info,
			Equipment.Serial_Number AS Equipment_Serial_Number
			from EquipmentRefrigerantDetail
			LEFT JOIN Equipment ON Equipment.Id = EquipmentRefrigerantDetail.EquipmentId
			LEFT JOIN Refrigerant ON Refrigerant.Id = EquipmentRefrigerantDetail.Refrigerant_Id
			LEFT JOIN Building ON Building.Id = Equipment.Building_Id
			LEFT JOIN Customer ON Customer.Id = Equipment.Customer_Id)
			As Results
			WHERE
			(@customerIds = '' OR (Results.Customer_Id IN (SELECT value FROM OPENJSON(@customerIds)))) -- customer filter
			Order by Equipment_Id


EXEC sp_recompile P_GetFGasReport

END

GO