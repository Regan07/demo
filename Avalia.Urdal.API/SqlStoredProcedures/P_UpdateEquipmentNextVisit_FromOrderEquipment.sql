--CREATE OR ALTER  PROCEDURE [dbo].[P_UpdateEquipmentNextVisit_FromOrderEquipment]
--  @EquipmentId INT
--AS
--BEGIN
--	-- SET NOCOUNT ON added to prevent extra result sets from
--	-- interfering with SELECT statements.
--	SET NOCOUNT ON;
--	DECLARE @nextVisitDate datetime = null;
--	DECLARE @sql NVARCHAR(MAX);
    
--	-- Insert statements for trigger here
--	IF EXISTS (Select * From SystemConfiguration where SystemConfiguration.Id != 0 AND SystemConfiguration.InspectionBy = 'inspection_by_order')
--	BEGIN
--		--SET @nextVisitDate = (SELECT TOP(1) [Order].StartDate FROM [Order] 
--		--			WHERE
--		--					[Order].StartDate IS NOT NULL AND [Order].Status != 3 AND [Order].Status != 4 AND [Order].Status != 5
--		--					AND [Order].Id IN (SELECT OrderEquipment.Order_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id = @EquipmentId)
--		--					AND [Order].Type_Id IN (SELECT OrderType.Id FROM OrderType WHERE OrderType.Id = [Order].Type_Id AND OrderType.IsServiceType = 1 AND OrderType.HasNextServiceCalculation = 1)
--		--							Order By [Order].StartDate ASC);

--		Update EquipmentInspectionDetail 
--						SET CalculatedNextVisitDate = COALESCE((Select 
--																	TOP(1) IIF([Order].StartDate is not null And InspectionControlType.SetDueDateToEndOfMonth = 1, EOMONTH([Order].StartDate), [Order].StartDate) 
--																FROM [Order] 
--																	LEFT JOIN OrderType ON OrderType.Id = [Order].Type_Id
--																	LEFT JOIN InspectionControlType ON InspectionControlType.Id = OrderType.InspectionControlTypeId
--																WHERE
--																		-- OrderType.InspectionControlTypeId = EquipmentInspectionDetail.ControlTypeId
--																		OrderType.IsServiceType = 1 AND OrderType.HasNextServiceCalculation = 1
--																		AND ([Order].StartDate IS NOT NULL AND [Order].Status != 3 AND [Order].Status != 4 AND [Order].Status != 5)
--																		AND [Order].Id IN (SELECT OrderEquipment.Order_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id = @EquipmentId)
--																		-- AND [Order].Type_Id IN (SELECT OrderType.Id FROM OrderType WHERE OrderType.Id = [Order].Type_Id AND OrderType.IsServiceType = 1 AND OrderType.HasNextServiceCalculation = 1)
--																		Order By [Order].StartDate DESC), 
--																		CalculatedNextVisitDate)
--						WHERE 
--							EquipmentId = @EquipmentId;

--			--Update dbo.[Equipment] 
--			--	SET
--			--		CalculatedNextVisitDate = (IIF(@nextVisitDate is not null, @nextVisitDate, [Equipment].CalculatedNextVisitDate))
--			--	WHERE 
--			--		[Equipment].Id = @EquipmentId;
--	END

--	EXEC sp_recompile P_UpdateEquipmentNextVisit_FromOrderEquipment

--END