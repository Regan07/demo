CREATE OR ALTER PROCEDURE [dbo].[P_UpdateOfferPaginationView]
AS
BEGIN
    
    -- Declare a temporary table to hold changes to be processed
    DECLARE @Changes TABLE (
        ChangeID INT,
        TableName NVARCHAR(255),
        OperationType CHAR(1),
        PrimaryKeyValue INT,
        ChangeTimestamp DATETIME
    );

    -- Insert relevant changes from ChangeLog into the temporary table
    INSERT INTO @Changes
    SELECT ChangeID, TableName, OperationType, PrimaryKeyValue, ChangeTimestamp
    FROM ChangeLog
    WHERE Processed = 0 AND Purpose = 'offer_pagination' AND
        (TableName = 'Offer' 
        OR TableName = 'Customer' 
        OR TableName = 'User' 
        OR TableName = 'Lead'
        OR TableName = 'OfferType' 
        OR TableName = 'OfferStatusList'
        OR TableName = 'Order'
        OR TableName = 'Equipment'
        OR TableName = 'EquipmentFabricate'
        OR TableName = 'EquipmentModel'
        OR TableName = 'OfferEquipment'
        OR TableName = 'OfferOrderOverview'
        OR TableName = 'Building'
        OR TableName = 'OfferBuilding'
        );

    -- Mark processed changes
    UPDATE ChangeLog
    SET Processed = 1
    WHERE Processed = 0 AND Purpose = 'offer_pagination';

    -- Declare temporary tables to hold changes to be processed
    DECLARE @UpdateChanges TABLE (
        ChangeID INT,
        TableName NVARCHAR(255),
        OperationType CHAR(1),
        PrimaryKeyValue INT,
        ChangeTimestamp DATETIME
    );

    DECLARE @DeleteChanges TABLE (
        ChangeID INT,
        TableName NVARCHAR(255),
        OperationType CHAR(1),
        PrimaryKeyValue INT,
        ChangeTimestamp DATETIME
    );

    -- Insert relevant changes into temporary tables
    INSERT INTO @UpdateChanges
    SELECT ChangeID, TableName, OperationType, PrimaryKeyValue, ChangeTimestamp
    FROM @Changes
    WHERE OperationType IN ('U', 'I');

    INSERT INTO @DeleteChanges
    SELECT ChangeID, TableName, OperationType, PrimaryKeyValue, ChangeTimestamp
    FROM @Changes
    WHERE OperationType = 'D';

    -- Deduplicate and process insertions and updates for Offer table changes
    ;WITH DeduplicatedOfferChanges AS (
        SELECT 
            [Offer].Id AS OfferId,
            [Offer].Number,
            [Offer].Name,
            [Offer].StartDate,
            [Offer].EndDate,
            [Offer].Customer_Id,
            CP.Name AS CustomerName,
            [Offer].LeadId,
            LD.Name as LeadName,
            [Offer].ProjectLead_Id,
            Emp.Name AS ProjectLead_Name,
            [Offer].Our_Reference AS OurReference_Id,
            OurReference.Name as OurReference_Name,
            [Offer].Description,
            [Offer].Status,
            OfferStatusList.Name As Status_Name,
            OfferStatusList.Color As Status_Color,
            [Offer].Type,
            OfferType.Name As Type_Name,
            [Offer].ParentOrderId,
            ParentOrder.Number As Parent_OrderNumber,
            [Offer].ChildOrderId,
            ChildOrder.Number As Child_OrderNumber,
            [Offer].DeliveryTime,
            [Offer].DeliveryTerm,
            [Offer].InvoiceCurrencyId,
            [Offer].ServiceContractId,
            Equipment.Id As Equipment_Id,
            Equipment.Fabricate_Id AS Equipment_Fabricate_Id,
            Equipment.Model_Id AS Equipment_Model_Id,
            Equipment.Serial_Number AS Equipment_Serial_Number,
            EF.Name As Equipment_Fabricate_Name,
            EM.Name As Equipment_Model_Name,
            (Select TOP (1) Building.Address, Building.Short_Name FROM Building Where Building.Id 
                IN (Select OfferBuilding.Building_Id FROM OfferBuilding Where OfferBuilding.Offer_Id = [Offer].Id) FOR JSON AUTO
            ) AS Buildings,
            (SELECT ISNULL(SUM(Sum_Ex_Vat), 0) FROM  [OfferOrderOverview] 
                WHERE Offer_Id = [Offer].Id 
                AND ([OfferOrderOverview].Is_Excluded is null OR [OfferOrderOverview].Is_Excluded = 0)
                AND ([OfferOrderOverview].Parent_Row is null OR [OfferOrderOverview].Parent_Row = 0) 
                AND ([OfferOrderOverview].PackageId is null OR [OfferOrderOverview].PackageId = 0) 
                AND ([OfferOrderOverview].MainPackageId is null OR [OfferOrderOverview].MainPackageId = 0)) AS Total_Ex_Vat,
            (SELECT ISNULL(SUM(Price), 0) FROM  [OfferOrderOverview] 
                WHERE Offer_Id = [Offer].Id 
                AND ([OfferOrderOverview].Is_Excluded is null OR [OfferOrderOverview].Is_Excluded = 0)
                AND ([OfferOrderOverview].Parent_Row is null OR [OfferOrderOverview].Parent_Row = 0) 
                AND ([OfferOrderOverview].PackageId is null OR [OfferOrderOverview].PackageId = 0) 
                AND ([OfferOrderOverview].MainPackageId is null OR [OfferOrderOverview].MainPackageId = 0)) AS Total_Incl_Vat,
            (SELECT ISNULL(SUM(Cost), 0) FROM  [OfferOrderOverview]
                WHERE Offer_Id = [Offer].Id 
                AND ([OfferOrderOverview].Is_Excluded is null OR [OfferOrderOverview].Is_Excluded = 0)
                AND ([OfferOrderOverview].Parent_Row is null OR [OfferOrderOverview].Parent_Row = 0) 
                AND ([OfferOrderOverview].PackageId is null OR [OfferOrderOverview].PackageId = 0) 
                AND ([OfferOrderOverview].MainPackageId is null OR [OfferOrderOverview].MainPackageId = 0)) AS Total_Cost,
            (SELECT ISNULL(SUM(Cost), 0) FROM  [OfferOrderOverview] 
                WHERE Offer_Id = [Offer].Id 
                AND ([OfferOrderOverview].Is_Excluded is null OR [OfferOrderOverview].Is_Excluded = 0)
                AND ([OfferOrderOverview].Parent_Row is null OR [OfferOrderOverview].Parent_Row = 0)
                AND ([OfferOrderOverview].PackageId is null OR [OfferOrderOverview].PackageId = 0)
                AND ([OfferOrderOverview].MainPackageId is null OR [OfferOrderOverview].MainPackageId = 0) 
                AND ([OfferOrderOverview].Invoice_Id is not null AND [OfferOrderOverview].Invoice_Id != 0)) AS Total_Invoiced_Cost,
            cl.OperationType,
            [Offer].Created_On,
            ROW_NUMBER() OVER (PARTITION BY [Offer].Id ORDER BY cl.ChangeTimestamp DESC) AS RowNum
        FROM [Offer]
        JOIN @UpdateChanges cl ON [Offer].Id = cl.PrimaryKeyValue
        LEFT JOIN [dbo].[Customer] CP ON CP.Id = [Offer].Customer_Id  
        LEFT JOIN [dbo].[Lead] LD ON LD.Id = [Offer].LeadId  
        LEFT JOIN [dbo].[User] Emp ON Emp.Id = [Offer].ProjectLead_Id
        LEFT JOIN [dbo].[User] OurReference ON OurReference.Id = [Offer].Our_Reference
        LEFT JOIN [dbo].[OfferType] OfferType ON OfferType.Id = [Offer].Type
        LEFT JOIN [dbo].[OfferStatusList] OfferStatusList ON OfferStatusList.Status = [Offer].Status
        LEFT JOIN [dbo].[Order] ParentOrder ON ParentOrder.Id = [Offer].ParentOrderId
        LEFT JOIN [dbo].[Order] ChildOrder ON ChildOrder.Id = [Offer].ChildOrderId
        LEFT JOIN [dbo].Equipment ON 
            Equipment.Id = (
                SELECT TOP(1) Equipment_Id 
                FROM OfferEquipment 
                WHERE OfferEquipment.Offer_Id = [Offer].Id
            )
        LEFT JOIN [dbo].EquipmentFabricate EF ON EF.Id = Equipment.Fabricate_Id
        LEFT JOIN [dbo].EquipmentModel EM ON EM.Id = Equipment.Model_Id
        WHERE cl.TableName = 'Offer'
    )
    -- MERGE statement for Offer updates and inserts
    MERGE OfferPaginationView AS Target
    USING (
        SELECT *
        FROM DeduplicatedOfferChanges
        WHERE RowNum = 1
    ) AS Source
    ON Target.OfferId = Source.OfferId
    WHEN MATCHED AND Source.OperationType IN ('U', 'I')
        THEN UPDATE SET 
            Target.Number = Source.Number,
            Target.Name = Source.Name,
            Target.StartDate = Source.StartDate,
            Target.EndDate = Source.EndDate,
            Target.Customer_Id = Source.Customer_Id,
            Target.CustomerName = Source.CustomerName,
            Target.LeadId = Source.LeadId,
            Target.LeadName = Source.LeadName,
            Target.ProjectLead_Id = Source.ProjectLead_Id,
            Target.ProjectLead_Name = Source.ProjectLead_Name,
            Target.OurReference_Id = Source.OurReference_Id,
            Target.OurReference_Name = Source.OurReference_Name,
            Target.Description = Source.Description,
            Target.Status = Source.Status,
            Target.Status_Name = Source.Status_Name,
            Target.Status_Color = Source.Status_Color,
            Target.Type = Source.Type,
            Target.Type_Name = Source.Type_Name,
            Target.ParentOrderId = Source.ParentOrderId,
            Target.Parent_OrderNumber = Source.Parent_OrderNumber,
            Target.ChildOrderId = Source.ChildOrderId,
            Target.Child_OrderNumber = Source.Child_OrderNumber,
            Target.DeliveryTime = Source.DeliveryTime,
            Target.DeliveryTerm = Source.DeliveryTerm,
            Target.InvoiceCurrencyId = Source.InvoiceCurrencyId,
            Target.ServiceContractId = Source.ServiceContractId,
            Target.Equipment_Id = Source.Equipment_Id,
            Target.Equipment_Fabricate_Id = Source.Equipment_Fabricate_Id,
            Target.Equipment_Model_Id = Source.Equipment_Model_Id,
            Target.Equipment_Serial_Number = Source.Equipment_Serial_Number,
            Target.Equipment_Fabricate_Name = Source.Equipment_Fabricate_Name,
            Target.Equipment_Model_Name = Source.Equipment_Model_Name,
            Target.Buildings = Source.Buildings,
            Target.Total_Ex_Vat = Source.Total_Ex_Vat,
            Target.Total_Incl_Vat = Source.Total_Incl_Vat,
            Target.Total_Cost = Source.Total_Cost,
            Target.Total_Invoiced_Cost = Source.Total_Invoiced_Cost,
            Target.UpdatedAt = GETDATE()
    WHEN NOT MATCHED BY TARGET AND Source.OperationType IN ('U', 'I')
        THEN INSERT (
            OfferId, Number, Name, StartDate, EndDate, Customer_Id, CustomerName,
            LeadId, LeadName, ProjectLead_Id, ProjectLead_Name, OurReference_Id, OurReference_Name,
            Description, Status, Status_Name, Status_Color, Type, Type_Name,
            ParentOrderId, Parent_OrderNumber, ChildOrderId, Child_OrderNumber,
            DeliveryTime, DeliveryTerm, InvoiceCurrencyId, ServiceContractId,
            Equipment_Id, Equipment_Fabricate_Id, Equipment_Model_Id, Equipment_Serial_Number,
            Equipment_Fabricate_Name, Equipment_Model_Name, Buildings,
            Total_Ex_Vat, Total_Incl_Vat, Total_Cost, Total_Invoiced_Cost, Created_On,
            CreatedAt, UpdatedAt
        )
        VALUES (
            Source.OfferId, Source.Number, Source.Name, Source.StartDate, Source.EndDate,
            Source.Customer_Id, Source.CustomerName, Source.LeadId, Source.LeadName,
            Source.ProjectLead_Id, Source.ProjectLead_Name, Source.OurReference_Id, Source.OurReference_Name,
            Source.Description, Source.Status, Source.Status_Name, Source.Status_Color,
            Source.Type, Source.Type_Name, Source.ParentOrderId, Source.Parent_OrderNumber,
            Source.ChildOrderId, Source.Child_OrderNumber, Source.DeliveryTime, Source.DeliveryTerm,
            Source.InvoiceCurrencyId, Source.ServiceContractId, Source.Equipment_Id,
            Source.Equipment_Fabricate_Id, Source.Equipment_Model_Id, Source.Equipment_Serial_Number,
            Source.Equipment_Fabricate_Name, Source.Equipment_Model_Name, Source.Buildings,
            Source.Total_Ex_Vat, Source.Total_Incl_Vat, Source.Total_Cost, Source.Total_Invoiced_Cost,
            Source.Created_On, GETDATE(), GETDATE()
        );

    -- Handle Offer deletions
    MERGE OfferPaginationView AS Target
    USING (
        SELECT 
            cl.PrimaryKeyValue AS OfferId,
            cl.OperationType AS OperationType
        FROM @DeleteChanges cl
        WHERE cl.TableName = 'Offer'
    ) AS Source
    ON Target.OfferId = Source.OfferId
    WHEN MATCHED AND Source.OperationType = 'D'
        THEN DELETE;

    -- Update materialized view based on changes in Customer
    UPDATE target
    SET target.CustomerName = CASE 
                                WHEN source.OperationType IN ('U', 'I') THEN source.CustomerName 
                                ELSE ''
                              END,
        target.UpdatedAt = GETDATE()
    FROM OfferPaginationView AS target
    JOIN (
        SELECT DISTINCT
            [Offer].Customer_Id AS CustomerId,
            Customer.Name AS CustomerName,
            'U' as OperationType
        FROM @UpdateChanges cl
        JOIN [Offer] ON [Offer].Id = cl.PrimaryKeyValue
        JOIN Customer ON Customer.Id = [Offer].Customer_Id
        WHERE cl.TableName IN ('Customer', 'Offer')
    ) AS source ON target.Customer_Id = source.CustomerId;

    -- Update materialized view based on changes in User (for ProjectLead, OurReference)
    UPDATE target
    SET target.ProjectLead_Name = CASE 
                                    WHEN source.OperationType IN ('U', 'I') AND target.ProjectLead_Id = source.UserId THEN source.UserName 
                                    ELSE target.ProjectLead_Name
                                  END,
        target.OurReference_Name = CASE 
                                     WHEN source.OperationType IN ('U', 'I') AND target.OurReference_Id = source.UserId THEN source.UserName 
                                     ELSE target.OurReference_Name
                                   END,
        target.UpdatedAt = GETDATE()
    FROM OfferPaginationView AS target
    JOIN (
        SELECT DISTINCT
            [User].Id AS UserId,
            [User].Name AS UserName,
            'U' as OperationType
        FROM @UpdateChanges cl
        JOIN [Offer] ON [Offer].Id = cl.PrimaryKeyValue
        JOIN [User] ON ([User].Id = [Offer].ProjectLead_Id OR [User].Id = [Offer].Our_Reference)
        WHERE cl.TableName IN ('User', 'Offer')
    ) AS source ON (target.ProjectLead_Id = source.UserId OR target.OurReference_Id = source.UserId);

    -- Update materialized view based on changes in Lead
    UPDATE target
    SET target.LeadName = CASE 
                            WHEN source.OperationType IN ('U', 'I') THEN source.LeadName 
                            ELSE ''
                          END,
        target.UpdatedAt = GETDATE()
    FROM OfferPaginationView AS target
    JOIN (
        SELECT DISTINCT
            [Offer].LeadId AS LeadId,
            Lead.Name AS LeadName,
            'U' as OperationType
        FROM @UpdateChanges cl
        JOIN [Offer] ON [Offer].Id = cl.PrimaryKeyValue
        JOIN Lead ON Lead.Id = [Offer].LeadId
        WHERE cl.TableName IN ('Lead', 'Offer')
    ) AS source ON target.LeadId = source.LeadId;

    -- Update materialized view based on changes in OfferType
    UPDATE target
    SET target.Type_Name = CASE 
                             WHEN source.OperationType IN ('U', 'I') THEN source.TypeName 
                             ELSE ''
                           END,
        target.UpdatedAt = GETDATE()
    FROM OfferPaginationView AS target
    JOIN (
        SELECT DISTINCT
            [Offer].Type AS TypeId,
            OfferType.Name AS TypeName,
            'U' as OperationType
        FROM @UpdateChanges cl
        JOIN [Offer] ON [Offer].Id = cl.PrimaryKeyValue
        JOIN OfferType ON OfferType.Id = [Offer].Type
        WHERE cl.TableName IN ('OfferType', 'Offer')
    ) AS source ON target.Type = source.TypeId;

    -- Update materialized view based on changes in OfferStatusList
    UPDATE target
    SET target.Status_Name = CASE 
                               WHEN source.OperationType IN ('U', 'I') THEN source.StatusName 
                               ELSE ''
                             END,
        target.Status_Color = CASE 
                                WHEN source.OperationType IN ('U', 'I') THEN source.StatusColor 
                                ELSE ''
                              END,
        target.UpdatedAt = GETDATE()
    FROM OfferPaginationView AS target
    JOIN (
        SELECT DISTINCT
            [Offer].Status AS StatusValue,
            OfferStatusList.Name AS StatusName,
            OfferStatusList.Color AS StatusColor,
            'U' as OperationType
        FROM @UpdateChanges cl
        JOIN [Offer] ON [Offer].Id = cl.PrimaryKeyValue
        JOIN OfferStatusList ON OfferStatusList.Status = [Offer].Status
        WHERE cl.TableName IN ('OfferStatusList', 'Offer')
    ) AS source ON target.Status = source.StatusValue;

    -- Update materialized view based on changes in Equipment
    UPDATE target
    SET target.Equipment_Serial_Number = CASE 
                                           WHEN source.OperationType IN ('U', 'I') THEN source.EquipmentSerialNumber 
                                           ELSE ''
                                         END,
        target.Equipment_Fabricate_Id = CASE 
                                          WHEN source.OperationType IN ('U', 'I') THEN source.EquipmentFabricateId 
                                          ELSE NULL
                                        END,
        target.Equipment_Model_Id = CASE 
                                      WHEN source.OperationType IN ('U', 'I') THEN source.EquipmentModelId 
                                      ELSE NULL
                                    END,
        target.Equipment_Fabricate_Name = CASE 
                                            WHEN source.OperationType IN ('U', 'I') THEN source.EquipmentFabricateName 
                                            ELSE ''
                                          END,
        target.Equipment_Model_Name = CASE 
                                        WHEN source.OperationType IN ('U', 'I') THEN source.EquipmentModelName 
                                        ELSE ''
                                      END,
        target.UpdatedAt = GETDATE()
    FROM OfferPaginationView AS target
    JOIN (
        SELECT DISTINCT
            Equipment.Id AS EquipmentId,
            Equipment.Serial_Number AS EquipmentSerialNumber,
            Equipment.Fabricate_Id AS EquipmentFabricateId,
            Equipment.Model_Id AS EquipmentModelId,
            EF.Name AS EquipmentFabricateName,
            EM.Name AS EquipmentModelName,
            'U' as OperationType
        FROM @UpdateChanges cl
        JOIN [Offer] ON [Offer].Id = cl.PrimaryKeyValue
        JOIN OfferEquipment ON OfferEquipment.Offer_Id = [Offer].Id
        JOIN Equipment ON Equipment.Id = OfferEquipment.Equipment_Id
        LEFT JOIN EquipmentFabricate EF ON EF.Id = Equipment.Fabricate_Id
        LEFT JOIN EquipmentModel EM ON EM.Id = Equipment.Model_Id
        WHERE cl.TableName IN ('Equipment', 'OfferEquipment', 'Offer')
    ) AS source ON target.Equipment_Id = source.EquipmentId;

    -- Update materialized view based on changes in EquipmentFabricate
    UPDATE target
    SET target.Equipment_Fabricate_Name = CASE 
                                            WHEN source.OperationType IN ('U', 'I') THEN source.FabricateName 
                                            ELSE ''
                                          END,
        target.UpdatedAt = GETDATE()
    FROM OfferPaginationView AS target
    JOIN (
        SELECT DISTINCT
            EquipmentFabricate.Id AS FabricateId,
            EquipmentFabricate.Name AS FabricateName,
            'U' as OperationType
        FROM @UpdateChanges cl
        JOIN [Offer] ON [Offer].Id = cl.PrimaryKeyValue
        JOIN OfferEquipment ON OfferEquipment.Offer_Id = [Offer].Id
        JOIN Equipment ON Equipment.Id = OfferEquipment.Equipment_Id
        JOIN EquipmentFabricate ON EquipmentFabricate.Id = Equipment.Fabricate_Id
        WHERE cl.TableName IN ('EquipmentFabricate', 'Equipment', 'OfferEquipment', 'Offer')
    ) AS source ON target.Equipment_Fabricate_Id = source.FabricateId;

    -- Update materialized view based on changes in EquipmentModel
    UPDATE target
    SET target.Equipment_Model_Name = CASE 
                                        WHEN source.OperationType IN ('U', 'I') THEN source.ModelName 
                                        ELSE ''
                                      END,
        target.UpdatedAt = GETDATE()
    FROM OfferPaginationView AS target
    JOIN (
        SELECT DISTINCT
            EquipmentModel.Id AS ModelId,
            EquipmentModel.Name AS ModelName,
            'U' as OperationType
        FROM @UpdateChanges cl
        JOIN [Offer] ON [Offer].Id = cl.PrimaryKeyValue
        JOIN OfferEquipment ON OfferEquipment.Offer_Id = [Offer].Id
        JOIN Equipment ON Equipment.Id = OfferEquipment.Equipment_Id
        JOIN EquipmentModel ON EquipmentModel.Id = Equipment.Model_Id
        WHERE cl.TableName IN ('EquipmentModel', 'Equipment', 'OfferEquipment', 'Offer')
    ) AS source ON target.Equipment_Model_Id = source.ModelId;

    -- Update materialized view based on changes in OfferOrderOverview (recalculate totals)
    UPDATE target
    SET target.Total_Ex_Vat = (
            SELECT ISNULL(SUM(Sum_Ex_Vat), 0) 
            FROM [OfferOrderOverview] 
            WHERE Offer_Id = target.OfferId 
                AND ([OfferOrderOverview].Is_Excluded is null OR [OfferOrderOverview].Is_Excluded = 0)
                AND ([OfferOrderOverview].Parent_Row is null OR [OfferOrderOverview].Parent_Row = 0) 
                AND ([OfferOrderOverview].PackageId is null OR [OfferOrderOverview].PackageId = 0) 
                AND ([OfferOrderOverview].MainPackageId is null OR [OfferOrderOverview].MainPackageId = 0)
        ),
        target.Total_Incl_Vat = (
            SELECT ISNULL(SUM(Price), 0) 
            FROM [OfferOrderOverview] 
            WHERE Offer_Id = target.OfferId
                AND ([OfferOrderOverview].Is_Excluded is null OR [OfferOrderOverview].Is_Excluded = 0)
                AND ([OfferOrderOverview].Parent_Row is null OR [OfferOrderOverview].Parent_Row = 0) 
                AND ([OfferOrderOverview].PackageId is null OR [OfferOrderOverview].PackageId = 0) 
                AND ([OfferOrderOverview].MainPackageId is null OR [OfferOrderOverview].MainPackageId = 0)
        ),
        target.Total_Cost = (
            SELECT ISNULL(SUM(Cost), 0) 
            FROM [OfferOrderOverview] 
            WHERE Offer_Id = target.OfferId 
                AND ([OfferOrderOverview].Is_Excluded is null OR [OfferOrderOverview].Is_Excluded = 0)
                AND ([OfferOrderOverview].Parent_Row is null OR [OfferOrderOverview].Parent_Row = 0) 
                AND ([OfferOrderOverview].PackageId is null OR [OfferOrderOverview].PackageId = 0) 
                AND ([OfferOrderOverview].MainPackageId is null OR [OfferOrderOverview].MainPackageId = 0)
        ),
        target.Total_Invoiced_Cost = (
            SELECT ISNULL(SUM(Cost), 0) 
            FROM [OfferOrderOverview] 
            WHERE Offer_Id = target.OfferId
                AND ([OfferOrderOverview].Is_Excluded is null OR [OfferOrderOverview].Is_Excluded = 0)
                AND ([OfferOrderOverview].Parent_Row is null OR [OfferOrderOverview].Parent_Row = 0) 
                AND ([OfferOrderOverview].PackageId is null OR [OfferOrderOverview].PackageId = 0) 
                AND ([OfferOrderOverview].MainPackageId is null OR [OfferOrderOverview].MainPackageId = 0) 
                AND ([OfferOrderOverview].Invoice_Id is not null AND [OfferOrderOverview].Invoice_Id != 0)
        ),
        target.UpdatedAt = GETDATE()
    FROM OfferPaginationView AS target
    WHERE target.OfferId IN (
        SELECT DISTINCT oo.Offer_Id 
        FROM @UpdateChanges cl
        JOIN OfferOrderOverview oo ON oo.Offer_Id = cl.PrimaryKeyValue
        WHERE cl.TableName IN ('OfferOrderOverview', 'Offer')
    );

    -- Update Buildings information when OfferBuilding or Building changes
    UPDATE target
    SET target.Buildings = (
            SELECT Building.Address, Building.Short_Name 
            FROM Building 
            WHERE Building.Id IN (
                SELECT OfferBuilding.Building_Id 
                FROM OfferBuilding 
                WHERE OfferBuilding.Offer_Id = target.OfferId
            ) 
            FOR JSON AUTO
        ),
        target.UpdatedAt = GETDATE()
    FROM OfferPaginationView AS target
    WHERE target.OfferId IN (
        SELECT DISTINCT cl.PrimaryKeyValue
        FROM @UpdateChanges cl
        WHERE cl.TableName IN ('OfferBuilding', 'Building', 'Offer')
    );

    -- Update Equipment fields when OfferEquipment changes
    UPDATE opv
    SET 
        Equipment_Id = eq_data.Equipment_Id,
        Equipment_Fabricate_Id = eq_data.Equipment_Fabricate_Id,
        Equipment_Model_Id = eq_data.Equipment_Model_Id,
        Equipment_Serial_Number = eq_data.Equipment_Serial_Number,
        Equipment_Fabricate_Name = eq_data.Equipment_Fabricate_Name,
        Equipment_Model_Name = eq_data.Equipment_Model_Name,
        UpdatedAt = GETDATE()
    FROM OfferPaginationView opv
    LEFT JOIN (
        SELECT 
            oe.Offer_Id,
            Equipment.Id As Equipment_Id,
            Equipment.Fabricate_Id AS Equipment_Fabricate_Id,
            Equipment.Model_Id AS Equipment_Model_Id,
            Equipment.Serial_Number AS Equipment_Serial_Number,
            EF.Name As Equipment_Fabricate_Name,
            EM.Name As Equipment_Model_Name,
            ROW_NUMBER() OVER (PARTITION BY oe.Offer_Id ORDER BY oe.Id) as rn
        FROM OfferEquipment oe
        LEFT JOIN Equipment ON Equipment.Id = oe.Equipment_Id
        LEFT JOIN EquipmentFabricate EF ON EF.Id = Equipment.Fabricate_Id
        LEFT JOIN EquipmentModel EM ON EM.Id = Equipment.Model_Id
    ) eq_data ON opv.OfferId = eq_data.Offer_Id AND eq_data.rn = 1
    WHERE EXISTS (
        SELECT 1 FROM @UpdateChanges uc 
        WHERE uc.TableName IN ('OfferEquipment', 'Equipment') 
          AND uc.PrimaryKeyValue = opv.OfferId
    );

    -- Update Parent/Child Order information when Order changes
    UPDATE target
    SET target.Parent_OrderNumber = CASE 
                                      WHEN source.OperationType IN ('U', 'I') AND target.ParentOrderId = source.OrderId THEN source.OrderNumber 
                                      ELSE target.Parent_OrderNumber
                                    END,
        target.Child_OrderNumber = CASE 
                                     WHEN source.OperationType IN ('U', 'I') AND target.ChildOrderId = source.OrderId THEN source.OrderNumber 
                                     ELSE target.Child_OrderNumber
                                   END,
        target.UpdatedAt = GETDATE()
    FROM OfferPaginationView AS target
    JOIN (
        SELECT DISTINCT
            [Order].Id AS OrderId,
            [Order].Number AS OrderNumber,
            'U' as OperationType
        FROM @UpdateChanges cl
        JOIN [Offer] ON [Offer].Id = cl.PrimaryKeyValue
        JOIN [Order] ON ([Order].Id = [Offer].ParentOrderId OR [Order].Id = [Offer].ChildOrderId)
        WHERE cl.TableName IN ('Order', 'Offer')
    ) AS source ON (target.ParentOrderId = source.OrderId OR target.ChildOrderId = source.OrderId);

END
