CREATE OR ALTER PROCEDURE [dbo].[P_GetOrderRentalEquipmentReport]

@equipmentIds varchar(max),
@typeIds varchar(max),
@orderIds varchar(max),
@customerIds varchar(max),
@rentFrom datetime,
@rentTill datetime

AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	Select 
			OrderRentalEquipment.*,
			RentalProduct.PricePerRental,
			[Order].Name As Order_Name,
			[Order].Number As Order_Number,
			[Order].RentalInvoiceType As RentalInvoiceType,
			[Customer].Name As Customer_Name,
			Equipment.Id AS Equipment_Id,
			Equipment.Machine AS Equipment_Machine,
			EquipmentType.Name AS Equipment_Type,
			EquipmentFabricate.Name AS Equipment_Fabricate,
			EquipmentModel.Name AS Equipment_Model,
			Equipment.Serial_Number AS Equipment_Serial_Number,

			CASE 
				WHEN OrderRentalEquipment.RentStart >= @rentFrom THEN OrderRentalEquipment.RentStart
				ELSE @rentFrom 
			END AS ReportStartDate,
			CASE 
				WHEN OrderRentalEquipment.RentEnd <= @rentTill THEN OrderRentalEquipment.RentEnd 
				ELSE @rentTill 
			END AS ReportEndDate,

			0 As RentalDays
			from OrderRentalEquipment
			LEFT JOIN Equipment ON Equipment.Id = OrderRentalEquipment.EquipmentId

			LEFT JOIN (
				Select  RentalId, SUM(Qty * PriceExVat) AS PricePerRental from OrderRentalEquipmentProduct  OREP
				WHERE OREP.IsRecurring = 1 AND (OREP.FromDate IS NULL OR OREP.FromDate <= @rentTill) AND (OREP.UntilDate IS NULL OR OREP.UntilDate >= @rentFrom)
				group by RentalId
			) RentalProduct ON RentalProduct.RentalId = OrderRentalEquipment.Id

			LEFT JOIN EquipmentType ON EquipmentType.Id = Equipment.Type_Id
			LEFT JOIN EquipmentFabricate ON EquipmentFabricate.Id = Equipment.Fabricate_Id
			LEFT JOIN EquipmentModel ON EquipmentModel.Id = Equipment.Model_Id
			LEFT JOIN [Order] ON [Order].Id = OrderRentalEquipment.OrderId
			LEFT JOIN [Customer] ON [Customer].Id = [Order].CustomerId
			WHERE
			(@equipmentIds = '' OR (OrderRentalEquipment.EquipmentId IN (SELECT value FROM OPENJSON(@equipmentIds))))
			AND (@orderIds = '' OR (OrderRentalEquipment.OrderId IN (SELECT value FROM OPENJSON(@orderIds))))
			AND (@typeIds = '' OR (Equipment.Type_Id IN (SELECT value FROM OPENJSON(@typeIds))))
			AND (@customerIds = '' OR ([Order].CustomerId IN (SELECT value FROM OPENJSON(@customerIds))))
			AND OrderRentalEquipment.RentStart <= @rentTill
			AND (OrderRentalEquipment.RentEnd IS NULL OR OrderRentalEquipment.RentEnd >= @rentFrom)
			ORDER BY OrderRentalEquipment.RentStart


EXEC sp_recompile P_GetOrderRentalEquipmentReport

END