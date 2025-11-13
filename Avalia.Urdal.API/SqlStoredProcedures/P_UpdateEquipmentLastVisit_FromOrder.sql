CREATE OR ALTER  PROCEDURE [dbo].[P_UpdateEquipmentLastVisit_FromOrder]
  @OrderId INT
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
	DECLARE @equipmentId int = 0;
	DECLARE @lastVisitDate datetime = null;
	DECLARE @nextVisitDate datetime = null;
	DECLARE @controlTypeId int = 0;
	DECLARE @orderTypeId int = 0;
	DECLARE @equipmentInspectionDetailId int = 0;
	DECLARE @setMonthEndAsNextVisit int = 0;
    
	-- Insert statements for trigger here
	IF EXISTS (Select * From SystemConfiguration where SystemConfiguration.Id != 0 AND SystemConfiguration.InspectionBy = 'inspection_by_order')
	BEGIN
		SET @orderTypeId = (Select Top (1) Type_Id From [Order] 
							LEFT JOIN OrderType ON OrderType.Id = Type_Id
							Where [Order].Id = @OrderId 
							AND OrderType.IsServiceType = 1 AND OrderType.HasNextServiceCalculation = 1);

		SET @equipmentId = (SELECT TOP(1) OrderEquipment.Equipment_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id IN (Select OrderEquipment.Equipment_Id FROm OrderEquipment WHERE OrderEquipment.Order_Id = @OrderId));
			
		SET @controlTypeId = (Select TOP(1) InspectionControlTypeId From OrderType Where Id = @orderTypeId);
		
		SET @setMonthEndAsNextVisit = IIF((Select TOP(1) SetDueDateToEndOfMonth  From InspectionControlType Where Id = @controlTypeId) = 1, 1, 0);

		SET @lastVisitDate = (Select TOP(1) [Order].StartDate FROM [Order] 
				WHERE
					([Order].Status = 3 OR [Order].Status = 4 OR [Order].Status = 5)
					AND [Order].Id IN (SELECT OrderEquipment.Order_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id = @equipmentId)
					AND [Order].Type_Id = @orderTypeId
							Order By [Order].StartDate DESC);

		SET @nextVisitDate = (SELECT TOP(1) [Order].StartDate FROM [Order] 
						WHERE
						[Order].StartDate IS NOT NULL 
						AND [Order].Status != 3 AND [Order].Status != 4 AND [Order].Status != 5
						AND [Order].Id IN (SELECT OrderEquipment.Order_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id = @equipmentId)
						AND [Order].Type_Id = @orderTypeId
								Order By [Order].StartDate ASC);

		-- Check if the month end should be used, and if so, set the next visit date to the last day of the month
		IF @setMonthEndAsNextVisit = 1 AND @nextVisitDate IS NOT NULL
		BEGIN
			-- Calculate the end of the month based on the nextVisitDate
			SET @nextVisitDate = EOMONTH(@nextVisitDate);
		END


		Update EquipmentInspectionDetail SET 
							CalculatedLastVisitDate = @lastVisitDate,
							CalculatedNextVisitDate = @nextVisitDate 
									WHERE EquipmentId In (Select OrderEquipment.Equipment_Id FROm OrderEquipment WHERE OrderEquipment.Order_Id = @OrderId)
											And ControlTypeId = @controlTypeId;

	END

	EXEC sp_recompile P_UpdateEquipmentLastVisit_FromOrder

END