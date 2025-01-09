CREATE OR ALTER   PROCEDURE [dbo].[P_GetDrainFillReport]

@userId int,
@customerId int,
@drainFillType int,
@productIds varchar(max),
@equipmentIds varchar(max),
@dateFrom datetime,
@dateTill datetime

AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	select * from (
		Select 
			DrainFill.*,
			[USER].Name As UserName,
			Customer.Id As Equipment_CustomerId,
			Customer.Name As Equipment_CustomerName,
			FillProduct.Name As FillProduct_Name,
			DrainProduct.Name As DrainProduct_Name,
			Equipment.Id AS Equipment_Id,
			Equipment.Machine AS Equipment_Machine,
			Equipment.Serial_Number AS Equipment_Serial_Number,
			IIF(DrainFill.ModuleId = 3, Equipment.Customer_Id, IIF(DrainFill.ModuleId = 1, [Order].CustomerId, 0)) AS Customer_Id
			from DrainFill
			LEFT JOIN Product AS FillProduct ON FillProduct.Id = DrainFill.FillProductId
			LEFT JOIN Product AS DrainProduct ON DrainProduct.Id = DrainFill.DrainProductId
			LEFT JOIN [USER] ON [USER].Id = DrainFill.UserId
			LEFT JOIN EquipmentChecklist ON EquipmentChecklist.Id = DrainFill.ChecklistId AND DrainFill.ModuleId = 3
			LEFT JOIN OrderChecklist ON EquipmentChecklist.Id = DrainFill.ChecklistId AND DrainFill.ModuleId = 1
			LEFT JOIN Equipment ON Equipment.Id = EquipmentChecklist.Equipment_Id
			LEFT JOIN Customer ON Customer.Id = Equipment.Customer_Id
			LEFT JOIN [Order] ON [Order].Id = OrderChecklist.Order_Id
			WHERE (DrainFill.DrainProductId > 0 OR  DrainFill.FillProductId > 0))
			As Results
			WHERE
			(@userId = 0 OR @userId = Results.UserId)
			AND (@customerId = 0 OR @customerId = Results.Customer_Id)
			AND (@drainFillType = 0 OR @drainFillType = Results.DrainFillType)
			AND (@equipmentIds = '' OR (Results.Equipment_Id IN (SELECT value FROM OPENJSON(@equipmentIds)))) -- product filter
			AND (@productIds = '' OR (Results.FillProductId IN (SELECT value FROM OPENJSON(@productIds))) OR (Results.DrainProductId IN (SELECT value FROM OPENJSON(@productIds)))) -- product filter
			AND (Results.DateOn >= @dateFrom OR @dateFrom IS NULL)
			AND (Results.DateOn <= @dateTill OR @dateTill IS NULL)


EXEC sp_recompile P_GetDrainFillReport

END