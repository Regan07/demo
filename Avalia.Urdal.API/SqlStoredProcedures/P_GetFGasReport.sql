CREATE OR ALTER     PROCEDURE [dbo].[P_GetFGasReport]
@customerIds varchar(max),
@buildingIds varchar(max),
@equipmentIds varchar(max)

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
			Equipment.Building_Id,

			Equipment.Customer_Id,
			Customer.Name as CustomerName,
			Contact.Id as ContactId,
			Contact.FirstName as ContactFirstName,
			Contact.LastName as ContactLastName,
			CASE 
				WHEN Customer.Address IS NOT NULL AND Customer.Address <> '' THEN 
					CONCAT(Customer.Address, ', ', Customer.PostCode, ' ', Customer.City)
				ELSE 
					CONCAT(Customer.PostCode, ' ', Customer.City)
			END AS CustomerFullAddress,

			BuildingMainCustomer.Id as BuildingMainCustomerId,
			BuildingMainCustomer.Name as BuildingMainCustomerName,
			BuildingMainContact.Id as BuildingMainContactId,
			BuildingMainContact.FirstName as BuildingMainContactFirstName,
			BuildingMainContact.LastName as BuildingMainContactLastName,
			CASE 
				WHEN BuildingMainCustomer.Address IS NOT NULL AND BuildingMainCustomer.Address <> '' THEN 
					CONCAT(BuildingMainCustomer.Address, ', ', BuildingMainCustomer.PostCode, ' ', BuildingMainCustomer.City)
				ELSE 
					CONCAT(BuildingMainCustomer.PostCode, ' ', BuildingMainCustomer.City)
			END AS BuildingMainCustomerFullAddress,


			CASE 
				WHEN Building.Address IS NOT NULL AND Building.Address <> '' THEN 
					CONCAT(Building.Address, ', ', Building.Short_Name, ' ', Building.Zip)
				ELSE 
					CONCAT(Building.Short_Name, ' ', Building.Zip)
			END AS BuildingFullAddress,

			Equipment.Machine AS Equipment_Machine,
			Equipment.Info AS Equipment_Info,
			Equipment.Serial_Number AS Equipment_Serial_Number
			from EquipmentRefrigerantDetail
			LEFT JOIN Equipment ON Equipment.Id = EquipmentRefrigerantDetail.EquipmentId
			LEFT JOIN Refrigerant ON Refrigerant.Id = EquipmentRefrigerantDetail.Refrigerant_Id
			LEFT JOIN Building ON Building.Id = Equipment.Building_Id
			LEFT JOIN Customer ON Customer.Id = Equipment.Customer_Id
			LEFT JOIN Contact ON Contact.Id = (Select Top 1 Id From Contact Where Contact.Customer_Id = Customer.Id And IsMain = 1)
			LEFT JOIN CustomerBuilding ON (Select Top 1 Id from CustomerBuilding Where CustomerBuilding.Building_Id = Building.Id ORDER BY IsMainContact Desc) = CustomerBuilding.Id
			LEFT JOIN Customer As BuildingMainCustomer ON BuildingMainCustomer.Id = CustomerBuilding.Customer_Id
			LEFT JOIN Contact As BuildingMainContact ON BuildingMainContact.Id = (SELECT TOP 1 value
																								FROM OPENJSON(IIF(ISJSON(CustomerBuilding.Contacts) = 1, CustomerBuilding.Contacts, '[]')))
			)
			As Results
			WHERE
			(@customerIds = '' OR (Results.Customer_Id IN (SELECT value FROM OPENJSON(@customerIds)))) -- customer filter
			And
			(@buildingIds = '' OR (Results.Building_Id IN (SELECT value FROM OPENJSON(@buildingIds)))) -- building filter
			And
			(@equipmentIds = '' OR (Results.Equipment_Id IN (SELECT value FROM OPENJSON(@equipmentIds)))) -- building filter
			Order by Equipment_Id


EXEC sp_recompile P_GetFGasReport

END