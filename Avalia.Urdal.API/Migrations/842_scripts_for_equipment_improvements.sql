--queries adding for equipment pagination improvement:


IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'idx_equipment_fabricateid' AND object_id = OBJECT_ID('Equipment'))
BEGIN
    CREATE INDEX idx_equipment_fabricateid ON Equipment (Fabricate_Id);
    PRINT 'Index idx_equipment_fabricateid created successfully.';
END
ELSE
BEGIN
    PRINT 'Index idx_equipment_fabricateid already exists.';
END

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'idx_equipment_modelid' AND object_id = OBJECT_ID('Equipment'))
BEGIN
    CREATE INDEX idx_equipment_modelid ON Equipment (Fabricate_Id);
    PRINT 'Index idx_equipment_modelid created successfully.';
END
ELSE
BEGIN
    PRINT 'Index idx_equipment_modelid already exists.';
END

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'idx_equipment_customerid' AND object_id = OBJECT_ID('Equipment'))
BEGIN
    CREATE INDEX idx_equipment_customerid ON Equipment (Fabricate_Id);
    PRINT 'Index idx_equipment_customerid created successfully.';
END
ELSE
BEGIN
    PRINT 'Index idx_equipment_customerid already exists.';
END

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'idx_equipment_categoryid' AND object_id = OBJECT_ID('Equipment'))
BEGIN
    CREATE INDEX idx_equipment_categoryid ON Equipment (Fabricate_Id);
    PRINT 'Index idx_equipment_categoryid created successfully.';
END
ELSE
BEGIN
    PRINT 'Index idx_equipment_categoryid already exists.';
END

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'idx_equipment_refreigerantid' AND object_id = OBJECT_ID('Equipment'))
BEGIN
    CREATE INDEX idx_equipment_refreigerantid ON Equipment (Fabricate_Id);
    PRINT 'Index idx_equipment_refreigerantid created successfully.';
END
ELSE
BEGIN
    PRINT 'Index idx_equipment_refreigerantid already exists.';
END

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'idx_equipment_typeid' AND object_id = OBJECT_ID('Equipment'))
BEGIN
    CREATE INDEX idx_equipment_typeid ON Equipment (Fabricate_Id);
    PRINT 'Index idx_equipment_typeid created successfully.';
END
ELSE
BEGIN
    PRINT 'Index idx_equipment_typeid already exists.';
END

--Offer

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'idx_offerequipment_offerid' AND object_id = OBJECT_ID('OfferEquipment'))
BEGIN
    CREATE INDEX idx_offerequipment_offerid ON OfferEquipment (Offer_Id);
    PRINT 'Index idx_offerequipment_offerid created successfully.';
END
ELSE
BEGIN
    PRINT 'Index idx_offerequipment_offerid already exists.';
END

--OrderRentalEquipment
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'idx_orderrentalequipment_equipmentid' AND object_id = OBJECT_ID('OrderRentalEquipment'))
BEGIN
    CREATE INDEX idx_orderrentalequipment_equipmentid ON OrderRentalEquipment (EquipmentId);
    PRINT 'Index idx_orderrentalequipment_equipmentid created successfully.';
END
ELSE
BEGIN
    PRINT 'Index idx_orderrentalequipment_equipmentid already exists.';
END

GO

--add new fields in Equipment

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
               WHERE TABLE_NAME = 'Equipment' AND COLUMN_NAME = 'CalculatedLastVisitDate')
BEGIN
    ALTER TABLE Equipment
    ADD CalculatedLastVisitDate datetime;
    PRINT 'Column CalculatedLastVisitDate added successfully.';
END
ELSE
BEGIN
    PRINT 'Column CalculatedLastVisitDate already exists.';
END

GO


IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
               WHERE TABLE_NAME = 'Equipment' AND COLUMN_NAME = 'CalculatedNextVisitDate')
BEGIN
    ALTER TABLE Equipment
    ADD CalculatedNextVisitDate datetime;
    PRINT 'Column CalculatedNextVisitDate added successfully.';
END
ELSE
BEGIN
    PRINT 'Column CalculatedNextVisitDate already exists.';
END

GO



--Update date values for newly added fields in all existing equipments

--Update CalculatedLastVisitDate on all Equipments

Update Equipment SET CalculatedLastVisitDate = (Case 
		When (Select SystemConfiguration.InspectionBy From SystemConfiguration where SystemConfiguration.Id != 0) = 'inspection_by_order'
			Then 
				(Select TOP(1) [Order].StartDate FROM [Order] 
					WHERE
						([Order].Status = 3 OR [Order].Status = 4 OR [Order].Status = 5)
						AND [Order].Id IN (SELECT OrderEquipment.Order_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id = Equipment.Id)
						AND [Order].Type_Id IN (SELECT OrderType.Id FROM OrderType WHERE OrderType.Id = [Order].Type_Id AND OrderType.IsServiceType = 1 AND OrderType.HasNextServiceCalculation = 1)
								Order By [Order].StartDate DESC)
		When (Select SystemConfiguration.InspectionBy From SystemConfiguration where SystemConfiguration.Id != 0) = 'default_inspection'
		Then 
		(Select TOP(1) [Inspection].[Date] FROM [Inspection] 
            WHERE
                ([Inspection].Status = 'approved' OR [Inspection].[Status] = 'not_approved' OR [Inspection].Status = 'repaired_approved')
                AND [Inspection].EquipmentId = Equipment.Id
                        Order By [Inspection].[Date] DESC)
		Else (Null)
	END)
GO

--Update CalculatedNextVisitDate on all Equipments

Update Equipment SET CalculatedNextVisitDate = (Case 
		When (Select SystemConfiguration.InspectionBy From SystemConfiguration where SystemConfiguration.Id != 0) = 'inspection_by_order'
			Then
				(SELECT TOP(1) [Order].StartDate FROM [Order] 
					WHERE
							[Order].StartDate IS NOT NULL AND [Order].Status != 3 AND [Order].Status != 4 AND [Order].Status != 5
							AND [Order].Id IN (SELECT OrderEquipment.Order_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id = Equipment.Id)
							AND [Order].Type_Id IN (SELECT OrderType.Id FROM OrderType WHERE OrderType.Id = [Order].Type_Id AND OrderType.IsServiceType = 1 AND OrderType.HasNextServiceCalculation = 1)
									Order By [Order].StartDate ASC)
		When (Select SystemConfiguration.InspectionBy From SystemConfiguration where SystemConfiguration.Id != 0) = 'default_inspection'
		Then 
		(Select TOP(1) IIF([Inspection].[Status] = 'approved' OR [Inspection].[Status] = 'not_approved' OR [Inspection].[Status] = 'repaired_approved',
		IIF([Inspection].NextInspection IS NOT NULL, [Inspection].NextInspection, DATEADD(MONTH, IIF(Equipment.ServiceInterval IS NULL, 0, Equipment.ServiceInterval), [Inspection].[Date]))
		, [Inspection].[Date])
			AS NextInspectionDate FROM [Inspection] 
            WHERE [Inspection].EquipmentId = Equipment.Id
                        Order By NextInspectionDate ASC)
		Else (Null)
	End)
	
GO

--Create trigger on Inspection to Update next Visit
CREATE OR ALTER TRIGGER T_UpdateEquipmentNextVisit
ON [Inspection]
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
	SET NOCOUNT ON;
    DECLARE @sql VARCHAR(MAX);
    DECLARE @EquipmentId int = 0;
	IF EXISTS (Select * From SystemConfiguration where SystemConfiguration.Id != 0 AND SystemConfiguration.InspectionBy = 'default_inspection')
	BEGIN
	-- Trigger actions go here
		IF EXISTS (SELECT * FROM INSERTED) OR UPDATE([Date]) OR UPDATE([Status]) OR UPDATE([NextInspection])
		BEGIN
			SET @EquipmentId = (SELECT TOP 1 EquipmentId FROM INSERTED);

			SET @sql = 'Update dbo.[Equipment] SET CalculatedNextVisitDate = (Select TOP(1) IIF([Inspection].[Status] = ''approved'' OR [Inspection].[Status] = ''not_approved'' OR [Inspection].[Status] = ''repaired_approved'',
			IIF([Inspection].NextInspection IS NOT NULL, [Inspection].NextInspection, DATEADD(MONTH, IIF(Equipment.ServiceInterval IS NULL, 0, Equipment.ServiceInterval), [Inspection].[Date]))
			, [Inspection].[Date])
				AS NextInspectionDate FROM [Inspection] 
				WHERE [Inspection].EquipmentId = '+ CAST (@EquipmentId AS VARCHAR) + '
							Order By NextInspectionDate ASC) WHERE [Equipment].Id = '+ CAST (@EquipmentId AS VARCHAR)
			EXEC(@sql);
		END
		ELSE IF EXISTS (SELECT * FROM DELETED)
		BEGIN
			SET @EquipmentId = (SELECT TOP 1 EquipmentId FROM DELETED);
			SET @sql = 'Update dbo.[Equipment] SET CalculatedNextVisitDate = (Select TOP(1) IIF([Inspection].[Status] = ''approved'' OR [Inspection].[Status] = ''not_approved'' OR [Inspection].[Status] = ''repaired_approved'',
			IIF([Inspection].NextInspection IS NOT NULL, [Inspection].NextInspection, DATEADD(MONTH, IIF(Equipment.ServiceInterval IS NULL, 0, Equipment.ServiceInterval), [Inspection].[Date]))
			, [Inspection].[Date])
				AS NextInspectionDate FROM [Inspection] 
				WHERE [Inspection].EquipmentId = '+ CAST (@EquipmentId AS VARCHAR) + '
							Order By NextInspectionDate ASC) WHERE [Equipment].Id = '+ CAST (@EquipmentId AS VARCHAR)
			EXEC(@sql);
		END
	END
END

GO

--Enable the trigger
ALTER TABLE [dbo].Inspection ENABLE TRIGGER [T_UpdateEquipmentNextVisit]
GO


--Create trigger on Inspection to update Last Visit
CREATE OR ALTER TRIGGER [dbo].[T_UpdateEquipmentLastVisit]
ON [dbo].[Inspection]
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
	SET NOCOUNT ON;
    DECLARE @sql VARCHAR(MAX);
    DECLARE @EquipmentId int = 0;

	IF EXISTS (Select * From SystemConfiguration where SystemConfiguration.Id != 0 AND SystemConfiguration.InspectionBy = 'default_inspection')
	BEGIN
		-- Trigger actions go here
		IF EXISTS (SELECT * FROM INSERTED) OR UPDATE([Date]) OR UPDATE([Status])
		BEGIN
			SET @EquipmentId = (SELECT TOP 1 EquipmentId FROM INSERTED);

			SET @sql = 'Update dbo.[Equipment] SET CalculatedLastVisitDate = (Select TOP(1) [Inspection].[Date] FROM [Inspection] 
				WHERE
					([Inspection].Status = ''approved'' OR [Inspection].[Status] = ''not_approved'' OR [Inspection].Status = ''repaired_approved'')
					AND [Inspection].EquipmentId = '+ CAST (@EquipmentId AS VARCHAR) + '
							Order By [Inspection].[Date] DESC) WHERE [Equipment].Id = '+ CAST (@EquipmentId AS VARCHAR)
			EXEC(@sql);
		END
		ELSE IF EXISTS (SELECT * FROM DELETED)
		BEGIN
			SET @EquipmentId = (SELECT TOP 1 EquipmentId FROM DELETED);
			SET @sql = 'Update dbo.[Equipment] SET CalculatedLastVisitDate = (Select TOP(1) [Inspection].[Date] FROM [Inspection] 
				WHERE
					([Inspection].Status = ''approved'' OR [Inspection].[Status] = ''not_approved'' OR [Inspection].Status = ''repaired_approved'')
					AND [Inspection].EquipmentId = '+ CAST (@EquipmentId AS VARCHAR) + '
							Order By [Inspection].[Date] DESC) WHERE [Equipment].Id = '+ CAST (@EquipmentId AS VARCHAR)
			EXEC(@sql);
		END
	END
END

GO

--Enable the trigger
ALTER TABLE [dbo].Inspection ENABLE TRIGGER [T_UpdateEquipmentLastVisit]
GO



--Create trigger on OrderEquipment to update Last Visit
CREATE OR ALTER TRIGGER TRIGGER T_UpdateEquipmentLastVisit_FromOrderEquipment
   ON  [dbo].[OrderEquipment]
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
	DECLARE @sql VARCHAR(MAX);
    DECLARE @EquipmentId int = 0;
    -- Insert statements for trigger here
	IF EXISTS (Select * From SystemConfiguration where SystemConfiguration.Id != 0 AND SystemConfiguration.InspectionBy = 'inspection_by_order')
	BEGIN
		-- Trigger actions go here
		IF EXISTS (SELECT * FROM INSERTED)
		BEGIN
			SET @EquipmentId = (SELECT TOP 1 Equipment_Id FROM INSERTED);

			SET @sql = 'Update dbo.[Equipment] SET CalculatedLastVisitDate = (Select TOP(1) [Order].StartDate FROM [Order] 
					WHERE
						([Order].Status = 3 OR [Order].Status = 4 OR [Order].Status = 5)
						AND [Order].Id IN (SELECT OrderEquipment.Order_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id = '+ CAST (@EquipmentId AS VARCHAR) + ')
						AND [Order].Type_Id IN (SELECT OrderType.Id FROM OrderType WHERE OrderType.Id = [Order].Type_Id AND OrderType.IsServiceType = 1 AND OrderType.HasNextServiceCalculation = 1)
								Order By [Order].StartDate DESC) WHERE [Equipment].Id = '+ CAST (@EquipmentId AS VARCHAR)
			EXEC(@sql);
		END
		ELSE IF EXISTS (SELECT * FROM DELETED)
		BEGIN
			SET @EquipmentId = (SELECT TOP 1 Equipment_Id FROM DELETED);
			SET @sql = 'Update dbo.[Equipment] SET CalculatedLastVisitDate = (Select TOP(1) [Order].StartDate FROM [Order] 
					WHERE
						([Order].Status = 3 OR [Order].Status = 4 OR [Order].Status = 5)
						AND [Order].Id IN (SELECT OrderEquipment.Order_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id = '+ CAST (@EquipmentId AS VARCHAR) + ')
						AND [Order].Type_Id IN (SELECT OrderType.Id FROM OrderType WHERE OrderType.Id = [Order].Type_Id AND OrderType.IsServiceType = 1 AND OrderType.HasNextServiceCalculation = 1)
								Order By [Order].StartDate DESC) WHERE [Equipment].Id = '+ CAST (@EquipmentId AS VARCHAR)
			EXEC(@sql);
		END
	END

END
GO

--Enable the trigger
ALTER TABLE [dbo].OrderEquipment ENABLE TRIGGER [T_UpdateEquipmentLastVisit_FromOrderEquipment]
GO


--Create trigger on OrderEquipment to Update Next visit
CREATE OR ALTER TRIGGER T_UpdateEquipmentNextVisit_FromOrderEquipment
   ON  [dbo].[OrderEquipment]
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
	DECLARE @sql VARCHAR(MAX);
    DECLARE @EquipmentId int = 0;
    -- Insert statements for trigger here
	IF EXISTS (Select * From SystemConfiguration where SystemConfiguration.Id != 0 AND SystemConfiguration.InspectionBy = 'inspection_by_order')
	BEGIN
		-- Trigger actions go here
		IF EXISTS (SELECT * FROM INSERTED)
		BEGIN
			SET @EquipmentId = (SELECT TOP 1 Equipment_Id FROM INSERTED);

			SET @sql = 'Update dbo.[Equipment] SET CalculatedNextVisitDate = (SELECT TOP(1) [Order].StartDate FROM [Order] 
					WHERE
							[Order].StartDate IS NOT NULL AND [Order].Status != 3 AND [Order].Status != 4 AND [Order].Status != 5
							AND [Order].Id IN (SELECT OrderEquipment.Order_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id = '+ CAST (@EquipmentId AS VARCHAR) + ')
							AND [Order].Type_Id IN (SELECT OrderType.Id FROM OrderType WHERE OrderType.Id = [Order].Type_Id AND OrderType.IsServiceType = 1 AND OrderType.HasNextServiceCalculation = 1)
									Order By [Order].StartDate ASC) WHERE [Equipment].Id = '+ CAST (@EquipmentId AS VARCHAR)
			EXEC(@sql);
		END
		ELSE IF EXISTS (SELECT * FROM DELETED)
		BEGIN
			SET @EquipmentId = (SELECT TOP 1 Equipment_Id FROM DELETED);
			SET @sql = 'Update dbo.[Equipment] SET CalculatedNextVisitDate = (SELECT TOP(1) [Order].StartDate FROM [Order] 
					WHERE
							[Order].StartDate IS NOT NULL AND [Order].Status != 3 AND [Order].Status != 4 AND [Order].Status != 5
							AND [Order].Id IN (SELECT OrderEquipment.Order_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id = '+ CAST (@EquipmentId AS VARCHAR) + ')
							AND [Order].Type_Id IN (SELECT OrderType.Id FROM OrderType WHERE OrderType.Id = [Order].Type_Id AND OrderType.IsServiceType = 1 AND OrderType.HasNextServiceCalculation = 1)
									Order By [Order].StartDate ASC) WHERE [Equipment].Id = '+ CAST (@EquipmentId AS VARCHAR)
			EXEC(@sql);
		END
	END

END
GO

--Enable the trigger
ALTER TABLE [dbo].OrderEquipment ENABLE TRIGGER [T_UpdateEquipmentNextVisit_FromOrderEquipment]
GO


--Create trigger on Order to Update next visit
CREATE OR ALTER TRIGGER T_UpdateEquipmentNextVisit_FromOrder
   ON  [dbo].[Order]
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
	DECLARE @sql VARCHAR(MAX);
    DECLARE @OrderId int = 0;
    -- Insert statements for trigger here
	IF EXISTS (Select * From SystemConfiguration where SystemConfiguration.Id != 0 AND SystemConfiguration.InspectionBy = 'inspection_by_order')
	BEGIN
		-- Trigger actions go here
		IF UPDATE([StartDate]) OR UPDATE([Status]) OR UPDATE([Type_Id])
		BEGIN
			SET @OrderId = (SELECT TOP 1 Id FROM INSERTED);

			SET @sql = 'Update dbo.[Equipment] SET CalculatedNextVisitDate = (SELECT TOP(1) [Order].StartDate FROM [Order] 
					WHERE
							[Order].StartDate IS NOT NULL AND [Order].Status != 3 AND [Order].Status != 4 AND [Order].Status != 5
							AND [Order].Id IN (SELECT OrderEquipment.Order_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id IN (Select OrderEquipment.Equipment_Id FROm OrderEquipment WHERE OrderEquipment.Order_Id = '+ CAST (@OrderId AS VARCHAR) + '))
							AND [Order].Type_Id IN (SELECT OrderType.Id FROM OrderType WHERE OrderType.Id = [Order].Type_Id AND OrderType.IsServiceType = 1 AND OrderType.HasNextServiceCalculation = 1)
									Order By [Order].StartDate ASC) WHERE [Equipment].Id IN (Select OrderEquipment.Equipment_Id FROM OrderEquipment WHERE OrderEquipment.Order_Id = '+ CAST (@OrderId AS VARCHAR) + ')'
			EXEC(@sql);
		END
		ELSE IF EXISTS (SELECT * FROM DELETED)
		BEGIN
			SET @OrderId = (SELECT TOP 1 Id FROM DELETED);
			SET @sql = 'Update dbo.[Equipment] SET CalculatedNextVisitDate = (SELECT TOP(1) [Order].StartDate FROM [Order] 
					WHERE
							[Order].StartDate IS NOT NULL AND [Order].Status != 3 AND [Order].Status != 4 AND [Order].Status != 5
							AND [Order].Id IN (SELECT OrderEquipment.Order_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id IN (Select OrderEquipment.Equipment_Id FROm OrderEquipment WHERE OrderEquipment.Order_Id = '+ CAST (@OrderId AS VARCHAR) + '))
							AND [Order].Type_Id IN (SELECT OrderType.Id FROM OrderType WHERE OrderType.Id = [Order].Type_Id AND OrderType.IsServiceType = 1 AND OrderType.HasNextServiceCalculation = 1)
									Order By [Order].StartDate ASC) WHERE [Equipment].Id IN (Select OrderEquipment.Equipment_Id FROM OrderEquipment WHERE OrderEquipment.Order_Id = '+ CAST (@OrderId AS VARCHAR) + ')'
			EXEC(@sql);
		END
	END

END
GO


--Enable the trigger
ALTER TABLE [dbo].[Order] ENABLE TRIGGER [T_UpdateEquipmentNextVisit_FromOrder]
GO

--Create trigger on Order to update Last Visit
CREATE OR ALTER TRIGGER T_UpdateEquipmentLastVisit_FromOrder
   ON  [dbo].[Order]
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
	DECLARE @sql VARCHAR(MAX);
    DECLARE @OrderId int = 0;
    -- Insert statements for trigger here
	IF EXISTS (Select * From SystemConfiguration where SystemConfiguration.Id != 0 AND SystemConfiguration.InspectionBy = 'inspection_by_order')
	BEGIN
		-- Trigger actions go here
		IF UPDATE([StartDate]) OR UPDATE([Status]) OR UPDATE([Type_Id])
		BEGIN
			SET @OrderId = (SELECT TOP 1 Id FROM INSERTED);
			SET @sql = 'Update dbo.[Equipment] SET CalculatedLastVisitDate = (Select TOP(1) [Order].StartDate FROM [Order] 
					WHERE
						([Order].Status = 3 OR [Order].Status = 4 OR [Order].Status = 5)
						AND [Order].Id IN (SELECT OrderEquipment.Order_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id IN (Select OrderEquipment.Equipment_Id FROM OrderEquipment WHERE OrderEquipment.Order_Id = '+ CAST (@OrderId AS VARCHAR) + '))
						AND [Order].Type_Id IN (SELECT OrderType.Id FROM OrderType WHERE OrderType.Id = [Order].Type_Id AND OrderType.IsServiceType = 1 AND OrderType.HasNextServiceCalculation = 1)
								Order By [Order].StartDate DESC) WHERE [Equipment].Id IN (Select OrderEquipment.Equipment_Id FROM OrderEquipment WHERE OrderEquipment.Order_Id = '+ CAST (@OrderId AS VARCHAR) + ')'
			EXEC(@sql);
		END
		ELSE IF EXISTS (SELECT * FROM DELETED)
		BEGIN
			SET @OrderId = (SELECT TOP 1 Id FROM DELETED);
			SET @sql = 'Update dbo.[Equipment] SET CalculatedLastVisitDate = (Select TOP(1) [Order].StartDate FROM [Order] 
					WHERE
						([Order].Status = 3 OR [Order].Status = 4 OR [Order].Status = 5)
						AND [Order].Id IN (SELECT OrderEquipment.Order_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id IN (Select OrderEquipment.Equipment_Id FROM OrderEquipment WHERE OrderEquipment.Order_Id = '+ CAST (@OrderId AS VARCHAR) + '))
						AND [Order].Type_Id IN (SELECT OrderType.Id FROM OrderType WHERE OrderType.Id = [Order].Type_Id AND OrderType.IsServiceType = 1 AND OrderType.HasNextServiceCalculation = 1)
								Order By [Order].StartDate DESC) WHERE [Equipment].Id IN (Select OrderEquipment.Equipment_Id FROM OrderEquipment WHERE OrderEquipment.Order_Id = '+ CAST (@OrderId AS VARCHAR) + ')'
			EXEC(@sql);
		END
	END

END
GO


--Enable the trigger
ALTER TABLE [dbo].[Order] ENABLE TRIGGER [T_UpdateEquipmentLastVisit_FromOrder]
GO