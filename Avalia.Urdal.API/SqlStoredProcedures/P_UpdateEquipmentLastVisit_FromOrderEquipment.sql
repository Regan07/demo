CREATE OR ALTER  PROCEDURE [dbo].[P_UpdateEquipmentLastVisit_FromOrderEquipment]
  @EquipmentId INT
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
	DECLARE @lastVisitDate datetime = null;
    
	-- Insert statements for trigger here
	IF EXISTS (Select * From SystemConfiguration where SystemConfiguration.Id != 0 AND SystemConfiguration.InspectionBy = 'inspection_by_order')
	BEGIN
		SET @lastVisitDate = (Select TOP(1) [Order].StartDate FROM [Order] 
					WHERE
					([Order].Status = 3 OR [Order].Status = 4 OR [Order].Status = 5)
					AND [Order].Id IN (SELECT OrderEquipment.Order_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id = @EquipmentId)
					AND [Order].Type_Id IN (SELECT OrderType.Id FROM OrderType WHERE OrderType.Id = [Order].Type_Id AND OrderType.IsServiceType = 1 AND OrderType.HasNextServiceCalculation = 1)
							Order By [Order].StartDate DESC);

		Update dbo.[Equipment] SET CalculatedLastVisitDate = @lastVisitDate WHERE [Equipment].Id = @EquipmentId;
	END

	EXEC sp_recompile P_UpdateEquipmentLastVisit_FromOrderEquipment

END