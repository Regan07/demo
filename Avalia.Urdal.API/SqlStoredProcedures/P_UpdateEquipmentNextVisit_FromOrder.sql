CREATE OR ALTER PROCEDURE [dbo].[P_UpdateEquipmentNextVisit_FromOrder]
  @OrderId INT
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
	DECLARE @nextVisitDate datetime = null;
	DECLARE @equipmentId int = 0;

    -- Insert statements for trigger here
	IF EXISTS (Select * From SystemConfiguration where SystemConfiguration.Id != 0 AND SystemConfiguration.InspectionBy = 'inspection_by_order')
	BEGIN
		SET @equipmentId = (SELECT TOP(1) OrderEquipment.Equipment_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id IN (Select OrderEquipment.Equipment_Id FROm OrderEquipment WHERE OrderEquipment.Order_Id = @OrderId));
			
		SET @nextVisitDate = (SELECT TOP(1) [Order].StartDate FROM [Order] 
						WHERE
						[Order].StartDate IS NOT NULL 
						AND [Order].Status != 3 AND [Order].Status != 4 AND [Order].Status != 5
						AND [Order].Id IN (SELECT OrderEquipment.Order_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id = @equipmentId)
						AND [Order].Type_Id IN (SELECT OrderType.Id FROM OrderType WHERE OrderType.Id = [Order].Type_Id AND OrderType.IsServiceType = 1 AND OrderType.HasNextServiceCalculation = 1)
								Order By [Order].StartDate ASC);

		
		Update dbo.[Equipment] SET CalculatedNextVisitDate = @nextVisitDate WHERE [Equipment].Id = @equipmentId;
	END

	EXEC sp_recompile P_UpdateEquipmentNextVisit_FromOrder

END