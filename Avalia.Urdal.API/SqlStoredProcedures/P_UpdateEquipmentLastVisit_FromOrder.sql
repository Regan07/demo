CREATE OR ALTER  PROCEDURE [dbo].[P_UpdateEquipmentLastVisit_FromOrder]
  @OrderId INT
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
	DECLARE @equipmentId int = 0;
	DECLARE @lastVisitDate datetime = null;
    
	-- Insert statements for trigger here
	IF EXISTS (Select * From SystemConfiguration where SystemConfiguration.Id != 0 AND SystemConfiguration.InspectionBy = 'inspection_by_order')
	BEGIN
		SET @equipmentId = (SELECT TOP(1) OrderEquipment.Equipment_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id IN (Select OrderEquipment.Equipment_Id FROm OrderEquipment WHERE OrderEquipment.Order_Id = @OrderId));

		SET @lastVisitDate = (Select TOP(1) [Order].StartDate FROM [Order] 
				WHERE
					([Order].Status = 3 OR [Order].Status = 4 OR [Order].Status = 5)
					AND [Order].Id IN (SELECT OrderEquipment.Order_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id = @equipmentId)
					AND [Order].Type_Id IN (SELECT OrderType.Id FROM OrderType WHERE OrderType.Id = [Order].Type_Id AND OrderType.IsServiceType = 1 AND OrderType.HasNextServiceCalculation = 1)
							Order By [Order].StartDate DESC);

		Update dbo.[Equipment] SET CalculatedLastVisitDate = @lastVisitDate WHERE [Equipment].Id = @equipmentId;
	END

	EXEC sp_recompile P_UpdateEquipmentLastVisit_FromOrder

END