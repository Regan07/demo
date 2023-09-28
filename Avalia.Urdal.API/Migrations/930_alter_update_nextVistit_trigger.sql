ALTER   TRIGGER [dbo].[T_UpdateEquipmentNextVisit_FromOrderEquipment]
   ON  [dbo].[OrderEquipment]
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
	DECLARE @sql NVARCHAR(MAX);
    DECLARE @EquipmentId int = 0;
	DECLARE @nextVisitDate datetime = null;
    -- Insert statements for trigger here
	IF EXISTS (Select * From SystemConfiguration where SystemConfiguration.Id != 0 AND SystemConfiguration.InspectionBy = 'inspection_by_order')
	BEGIN
		-- Trigger actions go here
		IF EXISTS (SELECT * FROM INSERTED)
		BEGIN
			SET @EquipmentId = (SELECT TOP 1 Equipment_Id FROM INSERTED);

			SET @nextVisitDate = (SELECT TOP(1) [Order].StartDate FROM [Order] 
					WHERE
							[Order].StartDate IS NOT NULL AND [Order].Status != 3 AND [Order].Status != 4 AND [Order].Status != 5
							AND [Order].Id IN (SELECT OrderEquipment.Order_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id = @EquipmentId)
							AND [Order].Type_Id IN (SELECT OrderType.Id FROM OrderType WHERE OrderType.Id = [Order].Type_Id AND OrderType.IsServiceType = 1 AND OrderType.HasNextServiceCalculation = 1)
									Order By [Order].StartDate ASC);

			SET @sql = 'Update dbo.[Equipment] SET 
										CalculatedNextVisitDate = (IIF(@nextVisitDate is not null, @nextVisitDate, [Equipment].CalculatedNextVisitDate))
										WHERE [Equipment].Id = @EquipmentId'

			EXEC sp_executesql @sql, 
								N'@nextVisitDate datetime, @EquipmentId INT',
								@nextVisitDate, @EquipmentId;
		END
		ELSE IF EXISTS (SELECT * FROM DELETED)
		BEGIN
			SET @EquipmentId = (SELECT TOP 1 Equipment_Id FROM DELETED);

			SET @nextVisitDate = (SELECT TOP(1) [Order].StartDate FROM [Order] 
					WHERE
							[Order].StartDate IS NOT NULL AND [Order].Status != 3 AND [Order].Status != 4 AND [Order].Status != 5
							AND [Order].Id IN (SELECT OrderEquipment.Order_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id = @EquipmentId)
							AND [Order].Type_Id IN (SELECT OrderType.Id FROM OrderType WHERE OrderType.Id = [Order].Type_Id AND OrderType.IsServiceType = 1 AND OrderType.HasNextServiceCalculation = 1)
									Order By [Order].StartDate ASC);

			SET @sql = 'Update dbo.[Equipment] SET 
										CalculatedNextVisitDate = (IIF(@nextVisitDate is not null, @nextVisitDate, [Equipment].CalculatedNextVisitDate))
										WHERE [Equipment].Id = @EquipmentId'

			EXEC sp_executesql @sql, 
								N'@nextVisitDate datetime, @EquipmentId INT',
								@nextVisitDate, @EquipmentId;
		END
	END

END


GO

ALTER   TRIGGER [dbo].[T_UpdateEquipmentNextVisit_FromOrder]
   ON  [dbo].[Order]
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
	DECLARE @sql NVARCHAR(MAX);
	DECLARE @nextVisitDate datetime = null;
    DECLARE @OrderId int = 0;
    -- Insert statements for trigger here
	IF EXISTS (Select * From SystemConfiguration where SystemConfiguration.Id != 0 AND SystemConfiguration.InspectionBy = 'inspection_by_order')
	BEGIN
		-- Trigger actions go here
		IF UPDATE([StartDate]) OR UPDATE([Status]) OR UPDATE([Type_Id])
		BEGIN
			SET @OrderId = (SELECT TOP 1 Id FROM INSERTED);

			SET @nextVisitDate = (SELECT TOP(1) [Order].StartDate FROM [Order] 
							WHERE
							[Order].StartDate IS NOT NULL AND [Order].Status != 3 AND [Order].Status != 4 AND [Order].Status != 5
							AND [Order].Id IN (SELECT OrderEquipment.Order_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id IN (Select OrderEquipment.Equipment_Id FROm OrderEquipment WHERE OrderEquipment.Order_Id = @OrderId))
							AND [Order].Type_Id IN (SELECT OrderType.Id FROM OrderType WHERE OrderType.Id = [Order].Type_Id AND OrderType.IsServiceType = 1 AND OrderType.HasNextServiceCalculation = 1)
									Order By [Order].StartDate ASC);

			SET @sql = 'Update dbo.[Equipment] SET 
									CalculatedNextVisitDate = (IIF(@nextVisitDate is not null, @nextVisitDate, [Equipment].CalculatedNextVisitDate))
									WHERE [Equipment].Id IN (Select OrderEquipment.Equipment_Id FROM OrderEquipment WHERE OrderEquipment.Order_Id = @OrderId)'
			EXEC sp_executesql @sql, 
								N'@nextVisitDate datetime, @OrderId INT',
								@nextVisitDate, @OrderId;
		END
		ELSE IF EXISTS (SELECT * FROM DELETED)
		BEGIN
			SET @OrderId = (SELECT TOP 1 Id FROM DELETED);
			SET @nextVisitDate = (SELECT TOP(1) [Order].StartDate FROM [Order] 
							WHERE
							[Order].StartDate IS NOT NULL AND [Order].Status != 3 AND [Order].Status != 4 AND [Order].Status != 5
							AND [Order].Id IN (SELECT OrderEquipment.Order_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id IN (Select OrderEquipment.Equipment_Id FROm OrderEquipment WHERE OrderEquipment.Order_Id = @OrderId))
							AND [Order].Type_Id IN (SELECT OrderType.Id FROM OrderType WHERE OrderType.Id = [Order].Type_Id AND OrderType.IsServiceType = 1 AND OrderType.HasNextServiceCalculation = 1)
									Order By [Order].StartDate ASC);

			SET @sql = 'Update dbo.[Equipment] SET 
									CalculatedNextVisitDate = (IIF(@nextVisitDate is not null, @nextVisitDate, [Equipment].CalculatedNextVisitDate))
									WHERE [Equipment].Id IN (Select OrderEquipment.Equipment_Id FROM OrderEquipment WHERE OrderEquipment.Order_Id = @OrderId)'
			EXEC sp_executesql @sql, 
								N'@nextVisitDate datetime, @OrderId INT',
								@nextVisitDate, @OrderId;
		END
	END

END