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
		END
		ELSE IF EXISTS (SELECT * FROM DELETED)
		BEGIN
			SET @EquipmentId = (SELECT TOP 1 Equipment_Id FROM DELETED);
		END
	END

	IF (@EquipmentId > 0)
	BEGIN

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

GO


ALTER   TRIGGER [dbo].[T_UpdateEquipmentLastVisit_FromOrderEquipment]
   ON  [dbo].[OrderEquipment]
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
	DECLARE @sql VARCHAR(MAX);
    DECLARE @EquipmentId int = 0;
	DECLARE @lastVisitDate datetime = null;

    -- Insert statements for trigger here
	IF EXISTS (Select * From SystemConfiguration where SystemConfiguration.Id != 0 AND SystemConfiguration.InspectionBy = 'inspection_by_order')
	BEGIN
		-- Trigger actions go here
		IF EXISTS (SELECT * FROM INSERTED)
		BEGIN
			SET @EquipmentId = (SELECT TOP 1 Equipment_Id FROM INSERTED);
		END
		ELSE IF EXISTS (SELECT * FROM DELETED)
		BEGIN
			SET @EquipmentId = (SELECT TOP 1 Equipment_Id FROM DELETED);
		END
	END


	IF (@EquipmentId > 0)
	BEGIN

		SET @lastVisitDate = (Select TOP(1) [Order].StartDate FROM [Order] 
					WHERE
					([Order].Status = 3 OR [Order].Status = 4 OR [Order].Status = 5)
					AND [Order].Id IN (SELECT OrderEquipment.Order_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id = @EquipmentId)
					AND [Order].Type_Id IN (SELECT OrderType.Id FROM OrderType WHERE OrderType.Id = [Order].Type_Id AND OrderType.IsServiceType = 1 AND OrderType.HasNextServiceCalculation = 1)
							Order By [Order].StartDate DESC);

		Update dbo.[Equipment] SET CalculatedLastVisitDate = @lastVisitDate
									WHERE [Equipment].Id = @equipmentId;
	END

END

GO

ALTER   TRIGGER [dbo].[T_UpdateEquipmentLastVisit_FromOrder]
   ON  [dbo].[Order]
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
	DECLARE @sql VARCHAR(MAX);
    DECLARE @OrderId int = 0;
	DECLARE @equipmentId int = 0;
	DECLARE @lastVisitDate datetime = null;
    
	-- Insert statements for trigger here
	IF EXISTS (Select * From SystemConfiguration where SystemConfiguration.Id != 0 AND SystemConfiguration.InspectionBy = 'inspection_by_order')
	BEGIN
		-- Trigger actions go here
		IF UPDATE([StartDate]) OR UPDATE([Status]) OR UPDATE([Type_Id])
		BEGIN
			SET @OrderId = (SELECT TOP 1 Id FROM INSERTED);
		END
		ELSE IF EXISTS (SELECT * FROM DELETED)
		BEGIN
			SET @OrderId = (SELECT TOP 1 Id FROM DELETED);
		END
	END



	IF (@OrderId > 0)
	BEGIN
		SET @equipmentId = (SELECT TOP(1) OrderEquipment.Equipment_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id IN (Select OrderEquipment.Equipment_Id FROm OrderEquipment WHERE OrderEquipment.Order_Id = @OrderId));

		SET @lastVisitDate = (Select TOP(1) [Order].StartDate FROM [Order] 
				WHERE
					([Order].Status = 3 OR [Order].Status = 4 OR [Order].Status = 5)
					AND [Order].Id IN (SELECT OrderEquipment.Order_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id = @equipmentId)
					AND [Order].Type_Id IN (SELECT OrderType.Id FROM OrderType WHERE OrderType.Id = [Order].Type_Id AND OrderType.IsServiceType = 1 AND OrderType.HasNextServiceCalculation = 1)
							Order By [Order].StartDate DESC);

		Update dbo.[Equipment] SET CalculatedLastVisitDate = @lastVisitDate
									WHERE [Equipment].Id = @equipmentId;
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
	DECLARE @equipmentId int = 0;

    -- Insert statements for trigger here
	IF EXISTS (Select * From SystemConfiguration where SystemConfiguration.Id != 0 AND SystemConfiguration.InspectionBy = 'inspection_by_order')
	BEGIN
		-- Trigger actions go here
		IF UPDATE([StartDate]) OR UPDATE([Status]) OR UPDATE([Type_Id])
		BEGIN
			
			SET @OrderId = (SELECT TOP 1 Id FROM INSERTED);
		END
		ELSE IF EXISTS (SELECT * FROM DELETED)
		BEGIN
			SET @OrderId = (SELECT TOP 1 Id FROM DELETED);
		END
	END

	IF (@OrderId > 0)
	BEGIN
		SET @equipmentId = (SELECT TOP(1) OrderEquipment.Equipment_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id IN (Select OrderEquipment.Equipment_Id FROm OrderEquipment WHERE OrderEquipment.Order_Id = @OrderId));
			
		SET @nextVisitDate = (SELECT TOP(1) [Order].StartDate FROM [Order] 
						WHERE
						[Order].StartDate IS NOT NULL 
						AND [Order].Status != 3 AND [Order].Status != 4 AND [Order].Status != 5
						AND [Order].Id IN (SELECT OrderEquipment.Order_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id = @equipmentId)
						AND [Order].Type_Id IN (SELECT OrderType.Id FROM OrderType WHERE OrderType.Id = [Order].Type_Id AND OrderType.IsServiceType = 1 AND OrderType.HasNextServiceCalculation = 1)
								Order By [Order].StartDate ASC);

		
		Update dbo.[Equipment] SET CalculatedNextVisitDate = @nextVisitDate
									WHERE [Equipment].Id = @equipmentId;
	END

END