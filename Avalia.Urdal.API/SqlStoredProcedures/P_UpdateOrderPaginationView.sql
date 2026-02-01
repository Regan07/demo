CREATE OR ALTER PROCEDURE [dbo].[P_UpdateOrderPaginationView]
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
    WHERE Processed = 0 AND Purpose = 'order_pagination' AND
        (TableName = 'Order' 
        OR TableName = 'Customer' 
        OR TableName = 'Contact'
        OR TableName = 'User' 
        OR TableName = 'OrderType' 
        OR TableName = 'Department'
        OR TableName = 'OrderStatusList'
        OR TableName = 'CustomerAddress'
        OR TableName = 'OrderStandard'
        OR TableName = 'Project'
        OR TableName = 'Equipment'
        OR TableName = 'EquipmentFabricate'
        OR TableName = 'EquipmentModel'
        OR TableName = 'OrderEquipment'
        OR TableName = 'CustomerBooking'
        OR TableName = 'Booking'
        OR TableName = 'OrderHistory'
        OR TableName = 'SmsSentTrack'
        OR TableName = 'MailSentHistory'
        OR TableName = 'ToDo'
        OR TableName = 'OrderOverview'
        OR TableName = 'Building'
        OR TableName = 'OrderBuilding'
        OR TableName = 'TripletexSupplierInvoice'
        OR TableName = 'OrderIntegrationReference'
        OR TableName = 'OrderOverviewIntegrationReference'
        OR TableName = 'SystemConfiguration'
        OR TableName = 'DeliveryTerm'
        );

    -- Mark processed changes
    UPDATE ChangeLog
    SET Processed = 1
    WHERE Processed = 0 AND Purpose = 'order_pagination';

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

    -- Insert relevant changes from ChangeLog into temporary tables
    INSERT INTO @UpdateChanges
    SELECT ChangeID, TableName, OperationType, PrimaryKeyValue, ChangeTimestamp
    FROM @Changes
    WHERE OperationType IN ('U', 'I');

    INSERT INTO @DeleteChanges
    SELECT ChangeID, TableName, OperationType , PrimaryKeyValue, ChangeTimestamp
    FROM @Changes
    WHERE OperationType = 'D';

    -- Create temporary tables for order-specific data
    IF OBJECT_ID('tempdb..#OrdersWithSupplierInoviceCount') IS NOT NULL DROP TABLE #OrdersWithSupplierInoviceCount;
    CREATE TABLE #OrdersWithSupplierInoviceCount(OrderId INT, [TotalCount] int);

    INSERT INTO #OrdersWithSupplierInoviceCount (OrderId, TotalCount)
    SELECT 
        OrderId, 
        COUNT(*)  as TotalCount
    FROM TripletexSupplierInvoice 
    WHERE 
        TripletexSupplierInvoice.IsImported = 0 
        AND (TripletexSupplierInvoice.IsDeleted is null OR TripletexSupplierInvoice.IsDeleted = 0)
        AND OrderId > 0
    Group By TripletexSupplierInvoice.OrderId;

    -- Deduplicate and process insertions and updates for Order table changes
    ;WITH DeduplicatedOrderChanges AS (
        SELECT 
            [Order].Id AS OrderId,
            [Order].Number,
            [Order].Name,
            [Order].CustomerId,
            [Customer].Name AS CustomerName,
            [Contact].FirstName As Contact_FirstName,
            [Contact].LastName As Contact_LastName,
            [Order].ProjectLead_Id,
            ProjectLead.Name AS ProjectLead_Name,
            OurReference.Name as OurReference_Name,
            [Order].DepartmentId,
            [Order].Responsible_Id,
            Responsible.Initial AS ResponsibleName,
            [Order].SharePoint_Id,
            [Order].Heading,
            [Order].Progress,
            [Order].StartDate,
            [Order].EndDate,
            [Order].ProjectAddressId,
            [Order].ServiceContractId,
            [Order].StartAt,
            [Order].EndAt,
            [Order].Type_Id,
            [Order].OrderDate,
            [Order].DeliveryDate,
            [Order].DeliveryTime,
            [Order].DeliveryTerm,
            [Order].DeliveryTerms_Id,
            DT.Name As DeliveryTerms_Name,
            [Order].VismaBusiness_Id,
            [Order].InvoiceCurrencyId,
            [Order].VatChoice,
            OrderType.Name AS Type,
            [OrderStandard].Name AS Standard,
            [Department].Name AS DepartmentName,
            [Order].Description,
            [Order].Tasks_Performed,
            [Order].Internal_Comments,
            [Order].Participant,
            OrdersWithSupplierInoviceCount.TotalCount as NewSupplierInvoicesCount,
            (Select TOP(1) [User].Initial FROM [User] WHERE [User].Id IN (Select * FROM SplitString(SUBSTRING([Order].Participant, 2, LEN([Order].Participant) - 2), ',')) FOR JSON AUTO) AS Participant_Name,
            [Order].Status,
            OrderStatusList.Name AS Status_Name,
            OrderStatusList.Color AS Status_Color,
            (TRY_CAST(ProjectAddress.PostCode as int)) AS ProjectAddress_Zip,
            (SELECT CONCAT_WS(', ', IIF (ProjectAddress.Address1 = '', NULL, ProjectAddress.Address1), 
                                IIF (ProjectAddress.Address2 = '', NULL, ProjectAddress.Address2), 
                                IIF (ProjectAddress.City = '', NULL, ProjectAddress.City),
                                IIF (ProjectAddress.PostCode = '', NULL, ProjectAddress.PostCode)
                                )) AS ProjectAddress_Info,
            Equipment.Fabricate_Id AS Equipment_Fabricate_Id,
            Equipment.Model_Id AS Equipment_Model_Id,
            Equipment.Serial_Number AS Equipment_Serial_Number,
            EF.Name As Equipment_Fabricate_Name,
            EM.Name As Equipment_Model_Name,
            Equipment.Id As Equipment_Id,
            -- User-specific fields will be calculated at runtime
            NULL As ResponsibleStatus_UserId,
            NULL As ResponsibleStatus_State,
            [Order].Project_Id,
            [Order].InvoiceReference,
            [Order].Your_Reference,
            [Order].CustomerPhone_Dialcode,
            [Order].CustomerPhone,
            [Order].CustomerEmail,
            Project.Number as ProjectNumber,
            Project.Name as ProjectName,
            -- User-specific calculated fields will be determined at runtime
            IIF([Order].Status = 1, 1, 0) AS Is_UnAssigned,
            0 AS ParticipantCount, -- Will be calculated differently in view queries
            IIF([Order].Responsible_Id IS NOT NULL, [Order].Responsible_Id, 0) AS ResponsibleFilter,
            IIF([Order].Status IS NOT NULL, [Order].Status, 0) AS StatusFilter,
            Booking.Id As BookingId,
            LastCustomerBooking.Id As CustomerBookingId,
            IIF(Booking.Id is not null and LastCustomerBooking.Id is not null, (
                Case
                    When LastCustomerBooking.Accepted is null Then 1
                    When LastCustomerBooking.Accepted = 1 Then 2
                    When LastCustomerBooking.Accepted = 0 Then 3
                    When LastCustomerBooking.Accepted = 2 Then 4
                End
            ), 0) As LatestBookingStatus,
            -- Calculate financial totals
            (SELECT COUNT(*) FROM [OrderOverview] 
                LEFT JOIN OrderOverviewIntegrationReference ON OrderOverviewIntegrationReference.OrderOverviewId = [OrderOverview].Id
                WHERE Order_Id = [Order].Id 
                AND ([OrderOverview].Invoice_Id is null OR [OrderOverview].Invoice_Id = 0)
                AND (OrderOverviewIntegrationReference.PowerOfficeId is null)
                AND (([OrderOverview].Is_Excluded is null OR [OrderOverview].Is_Excluded = 0) 
                AND ([OrderOverview].Is_Excluded_From_Invoice is null OR [OrderOverview].Is_Excluded_From_Invoice = 0))
                AND ([OrderOverview].Parent_Row is null OR [OrderOverview].Parent_Row = 0) 
                AND ([OrderOverview].PackageId is null OR [OrderOverview].PackageId = 0) 
                AND ([OrderOverview].MainPackageId is null OR [OrderOverview].MainPackageId = 0)) AS Total_UninvoicedRows_Count,

            (SELECT SUM(ISNULL(Sum_Ex_Vat, 0)) FROM [OrderOverview] 
                WHERE Order_Id = [Order].Id 
                AND (([OrderOverview].Is_Excluded is null OR [OrderOverview].Is_Excluded = 0) 
                AND ([OrderOverview].Is_Excluded_From_Invoice is null OR [OrderOverview].Is_Excluded_From_Invoice = 0))
                AND ([OrderOverview].Parent_Row is null OR [OrderOverview].Parent_Row = 0) 
                AND ([OrderOverview].PackageId is null OR [OrderOverview].PackageId = 0) 
                AND ([OrderOverview].MainPackageId is null OR [OrderOverview].MainPackageId = 0)) AS Total_Ex_Vat,
            
            (SELECT SUM(ISNULL(DB, 0)) FROM [OrderOverview] 
                WHERE Order_Id = [Order].Id 
                AND (([OrderOverview].Is_Excluded is null OR [OrderOverview].Is_Excluded = 0) 
                AND ([OrderOverview].Is_Excluded_From_Invoice is null OR [OrderOverview].Is_Excluded_From_Invoice = 0))
                AND ([OrderOverview].Parent_Row is null OR [OrderOverview].Parent_Row = 0) 
                AND ([OrderOverview].PackageId is null OR [OrderOverview].PackageId = 0) 
                AND ([OrderOverview].MainPackageId is null OR [OrderOverview].MainPackageId = 0)) AS Total_DB,
            
            (SELECT SUM(ISNULL(Price, 0)) FROM [OrderOverview] 
                WHERE Order_Id = [Order].Id
                AND (([OrderOverview].Is_Excluded is null OR [OrderOverview].Is_Excluded = 0) 
                AND ([OrderOverview].Is_Excluded_From_Invoice is null OR [OrderOverview].Is_Excluded_From_Invoice = 0))
                AND ([OrderOverview].Parent_Row is null OR [OrderOverview].Parent_Row = 0) 
                AND ([OrderOverview].PackageId is null OR [OrderOverview].PackageId = 0) 
                AND ([OrderOverview].MainPackageId is null OR [OrderOverview].MainPackageId = 0)) AS Total_Incl_Vat,

            (SELECT SUM(ISNULL(Sum_Ex_Vat, 0)) FROM [OrderOverview] 
                WHERE Order_Id = [Order].Id 
                AND ([OrderOverview].Invoice_Id is null OR [OrderOverview].Invoice_Id = 0)
                AND (([OrderOverview].Is_Excluded is null OR [OrderOverview].Is_Excluded = 0) 
                AND ([OrderOverview].Is_Excluded_From_Invoice is null OR [OrderOverview].Is_Excluded_From_Invoice = 0))
                AND ([OrderOverview].IsInformation IS NULL OR [OrderOverview].IsInformation = 0) 
                AND ([OrderOverview].Parent_Row is null OR [OrderOverview].Parent_Row = 0) 
                AND ([OrderOverview].PackageId is null OR [OrderOverview].PackageId = 0) 
                AND ([OrderOverview].MainPackageId is null OR [OrderOverview].MainPackageId = 0)) AS Uninvoiced_Total_Ex_Vat,

            (SELECT SUM(ISNULL(Price, 0)) FROM [OrderOverview] 
                WHERE Order_Id = [Order].Id
                AND ([OrderOverview].Invoice_Id is null OR [OrderOverview].Invoice_Id = 0)
                AND (([OrderOverview].Is_Excluded is null OR [OrderOverview].Is_Excluded = 0) 
                AND ([OrderOverview].Is_Excluded_From_Invoice is null OR [OrderOverview].Is_Excluded_From_Invoice = 0))
                AND ([OrderOverview].IsInformation IS NULL OR [OrderOverview].IsInformation = 0) 
                AND ([OrderOverview].Parent_Row is null OR [OrderOverview].Parent_Row = 0) 
                AND ([OrderOverview].PackageId is null OR [OrderOverview].PackageId = 0) 
                AND ([OrderOverview].MainPackageId is null OR [OrderOverview].MainPackageId = 0)) AS Uninvoiced_Total_Incl_Vat,

                
            (SELECT SUM(ISNULL(Cost, 0)) FROM [OrderOverview] 
                WHERE Order_Id = [Order].Id 
                AND (([OrderOverview].Is_Excluded is null OR [OrderOverview].Is_Excluded = 0) 
                AND ([OrderOverview].Is_Excluded_From_Invoice is null OR [OrderOverview].Is_Excluded_From_Invoice = 0))
                AND ([OrderOverview].Parent_Row is null OR [OrderOverview].Parent_Row = 0) 
                AND ([OrderOverview].PackageId is null OR [OrderOverview].PackageId = 0) 
                AND ([OrderOverview].MainPackageId is null OR [OrderOverview].MainPackageId = 0)) AS Total_Cost,
            
            (SELECT SUM(ISNULL(Cost, 0)) FROM [OrderOverview] 
                WHERE Order_Id = [Order].Id
                AND (([OrderOverview].Is_Excluded is null OR [OrderOverview].Is_Excluded = 0) 
                AND ([OrderOverview].Is_Excluded_From_Invoice is null OR [OrderOverview].Is_Excluded_From_Invoice = 0))
                AND ([OrderOverview].Parent_Row is null OR [OrderOverview].Parent_Row = 0) 
                AND ([OrderOverview].PackageId is null OR [OrderOverview].PackageId = 0) 
                AND ([OrderOverview].MainPackageId is null OR [OrderOverview].MainPackageId = 0) 
                AND ([OrderOverview].Invoice_Id is not null AND [OrderOverview].Invoice_Id != 0)) AS Total_Invoiced_Cost,
            
            -- Calculate Total_DG (Gross Margin %)
            (SELECT 
                CASE 
                    WHEN SUM(ISNULL(Sum_Ex_Vat, 0)) = 0 THEN 0
                    ELSE (SUM(ISNULL(DB, 0)) * 100) / SUM(ISNULL(Sum_Ex_Vat, 1))
                END
            FROM [OrderOverview] 
            WHERE Order_Id = [Order].Id 
                AND (([OrderOverview].Is_Excluded is null OR [OrderOverview].Is_Excluded = 0) 
                AND ([OrderOverview].Is_Excluded_From_Invoice is null OR [OrderOverview].Is_Excluded_From_Invoice = 0))
                AND ([OrderOverview].Parent_Row is null OR [OrderOverview].Parent_Row = 0) 
                AND ([OrderOverview].PackageId is null OR [OrderOverview].PackageId = 0) 
                AND ([OrderOverview].MainPackageId is null OR [OrderOverview].MainPackageId = 0)) AS Total_DG,
            
            -- Buildings information
            (SELECT Building.Address, Building.Short_Name, Building.Zip, Building.City 
            FROM Building 
            WHERE Building.Id IN (
                SELECT OrderBuilding.Building_Id 
                FROM OrderBuilding 
                WHERE OrderBuilding.Order_Id = [Order].Id
            ) 
            FOR JSON AUTO) AS Buildings,
            
            -- Upcoming task information
            (SELECT TOP(1) t.Id 
            FROM ToDo t
            WHERE t.ProjectId = [Order].Id 
                AND t.DueDate >= CAST(GETDATE() AS DATE)
            ORDER BY t.DueDate ASC) AS UpcomoingTaskId,
            
            (SELECT TOP(1) t.DueDate 
            FROM ToDo t
            WHERE t.ProjectId = [Order].Id 
                AND t.DueDate >= CAST(GETDATE() AS DATE)
            ORDER BY t.DueDate ASC) AS UpcomoingTaskDueDate,
            
            -- Last SMS sent
            (SELECT TOP(1) sst.DateOn 
            FROM SmsSentTrack sst
            WHERE sst.RecordId = [Order].Id AND sst.ModuleId = 1
            ORDER BY sst.Id DESC) AS LastSmsSent,
            
            -- Last mail sent
            (SELECT TOP(1) msh.SentOn 
            FROM MailSentHistory msh
            WHERE msh.RecordId = [Order].Id AND msh.ModuleId = 1
            ORDER BY msh.Id DESC) AS LastMailSent,
            
            -- Duett Order Number (first match from OrderIntegrationReference)
            (SELECT TOP(1) oir.Duett_Order_Reference
            FROM OrderIntegrationReference oir
            WHERE oir.OrderNumber = [Order].Number
            ORDER BY oir.Id ASC) AS DuettOrderNumber,
            
            cl.OperationType,
            [Order].Created_On,
            [Order].CustomerWantServiceContract,
            [Order].ServiceContractMonth,
            [Order].RentalInvoiceType,
            
            ROW_NUMBER() OVER (PARTITION BY [Order].Id ORDER BY cl.ChangeTimestamp DESC) AS RowNum
        FROM [Order]
        JOIN @UpdateChanges cl ON [Order].Id = cl.PrimaryKeyValue
        LEFT JOIN [dbo].[Customer] ON [Customer].Id = [Order].CustomerId
        LEFT JOIN [dbo].[Contact] ON [Contact].Id = [Order].Contact_Id
        LEFT JOIN [dbo].[User] Responsible ON Responsible.Id = [Order].Responsible_Id
        LEFT JOIN [dbo].[User] OurReference ON OurReference.Id = [Order].Our_Reference
        LEFT JOIN [dbo].[User] ProjectLead ON ProjectLead.Id = [Order].ProjectLead_Id
        LEFT JOIN [dbo].[OrderType] ON [OrderType].Id = [Order].Type_Id
        LEFT JOIN [dbo].[Department] ON [Department].Id = [Order].DepartmentId
        LEFT JOIN OrderStatusList ON OrderStatusList.Status = [Order].Status
        LEFT JOIN [dbo].CustomerAddress As ProjectAddress ON ProjectAddress.Id = [Order].ProjectAddressId
        LEFT JOIN [dbo].[OrderStandard] ON [OrderStandard].Id = [Order].Standard_Id
        LEFT JOIN [dbo].Project ON Project.Id = [Order].Project_Id
        LEFT JOIN #OrdersWithSupplierInoviceCount as OrdersWithSupplierInoviceCount ON OrdersWithSupplierInoviceCount.OrderId = [Order].Id
        LEFT JOIN  [dbo].Equipment ON 
            Equipment.Id = (
                SELECT TOP(1) Equipment_Id 
                FROM OrderEquipment 
                WHERE OrderEquipment.Order_Id = [Order].Id
            )
        LEFT JOIN [dbo].EquipmentFabricate EF ON EF.Id = Equipment.Fabricate_Id
        LEFT JOIN [dbo].EquipmentModel EM ON EM.Id = Equipment.Model_Id
        LEFT JOIN CustomerBooking as LastCustomerBooking ON LastCustomerBooking.Id = (
            Select TOP(1) [CustomerBooking].Id 
            FROM [CustomerBooking]
            JOIN [Booking] ON [Booking].Id = [CustomerBooking].MainBookingId
            WHERE [CustomerBooking].RecordId = [Order].Id
                AND [Booking].ModuleId = 1 -- 1 = Order
                AND [Booking].BookingStatus = 1 -- 1 = Open
                AND (CAST([Booking].BookingEnd AS DATETIME) + CAST([Booking].WorkHoursEnd AS DATETIME)) > GETDATE()
            ORDER BY [CustomerBooking].Id DESC
        )
        LEFT JOIN Booking ON Booking.Id = LastCustomerBooking.MainBookingId
        LEFT JOIN [dbo].DeliveryTerm DT ON DT.Id = [Order].DeliveryTerms_Id
        WHERE cl.TableName = 'Order'
    )
    -- MERGE statement for Order updates and inserts
    MERGE OrderPaginationView AS Target
    USING (
        SELECT *
        FROM DeduplicatedOrderChanges
        WHERE RowNum = 1
    ) AS Source
    ON Target.OrderId = Source.OrderId
    WHEN MATCHED AND Source.OperationType IN ('U', 'I')
        THEN UPDATE SET 
            Target.Number = Source.Number,
            Target.Name = Source.Name,
            Target.CustomerId = Source.CustomerId,
            Target.CustomerName = Source.CustomerName,
            Target.Contact_FirstName = Source.Contact_FirstName,
            Target.Contact_LastName = Source.Contact_LastName,
            Target.ProjectLead_Id = Source.ProjectLead_Id,
            Target.ProjectLead_Name = Source.ProjectLead_Name,
            Target.OurReference_Name = Source.OurReference_Name,
            Target.DepartmentId = Source.DepartmentId,
            Target.Responsible_Id = Source.Responsible_Id,
            Target.ResponsibleName = Source.ResponsibleName,
            Target.SharePoint_Id = Source.SharePoint_Id,
            Target.Heading = Source.Heading,
            Target.Progress = Source.Progress,
            Target.StartDate = Source.StartDate,
            Target.EndDate = Source.EndDate,
            Target.ProjectAddressId = Source.ProjectAddressId,
            Target.ServiceContractId = Source.ServiceContractId,
            Target.StartAt = Source.StartAt,
            Target.EndAt = Source.EndAt,
            Target.Type_Id = Source.Type_Id,
            Target.OrderDate = Source.OrderDate,
            Target.DeliveryDate = Source.DeliveryDate,
            Target.DeliveryTime = Source.DeliveryTime,
            Target.DeliveryTerm = Source.DeliveryTerm,
            Target.DeliveryTerms_Id = Source.DeliveryTerms_Id,
            Target.DeliveryTerms_Name = Source.DeliveryTerms_Name,
            Target.VismaBusiness_Id = Source.VismaBusiness_Id,
            Target.InvoiceCurrencyId = Source.InvoiceCurrencyId,
            Target.VatChoice = Source.VatChoice,
            Target.Type = Source.Type,
            Target.Standard = Source.Standard,
            Target.DepartmentName = Source.DepartmentName,
            Target.Description = Source.Description,
            Target.Tasks_Performed = Source.Tasks_Performed,
            Target.Internal_Comments = Source.Internal_Comments,
            Target.Participant = Source.Participant,
            Target.NewSupplierInvoicesCount = Source.NewSupplierInvoicesCount,
            Target.Participant_Name = Source.Participant_Name,
            Target.Status = Source.Status,
            Target.Status_Name = Source.Status_Name,
            Target.Status_Color = Source.Status_Color,
            Target.ProjectAddress_Zip = Source.ProjectAddress_Zip,
            Target.ProjectAddress_Info = Source.ProjectAddress_Info,
            Target.Equipment_Fabricate_Id = Source.Equipment_Fabricate_Id,
            Target.Equipment_Model_Id = Source.Equipment_Model_Id,
            Target.Equipment_Serial_Number = Source.Equipment_Serial_Number,
            Target.Equipment_Fabricate_Name = Source.Equipment_Fabricate_Name,
            Target.Equipment_Model_Name = Source.Equipment_Model_Name,
            Target.Equipment_Id = Source.Equipment_Id,
            Target.ResponsibleStatus_UserId = Source.ResponsibleStatus_UserId,
            Target.ResponsibleStatus_State = Source.ResponsibleStatus_State,
            Target.Project_Id = Source.Project_Id,
            Target.InvoiceReference = Source.InvoiceReference,
            Target.Your_Reference = Source.Your_Reference,
            Target.CustomerPhone_Dialcode = Source.CustomerPhone_Dialcode,
            Target.CustomerPhone = Source.CustomerPhone,
            Target.CustomerEmail = Source.CustomerEmail,
            Target.ProjectNumber = Source.ProjectNumber,
            Target.ProjectName = Source.ProjectName,
            Target.Is_UnAssigned = Source.Is_UnAssigned,
            Target.ParticipantCount = Source.ParticipantCount,
            Target.ResponsibleFilter = Source.ResponsibleFilter,
            Target.StatusFilter = Source.StatusFilter,
            Target.BookingId = Source.BookingId,
            Target.CustomerBookingId = Source.CustomerBookingId,
            Target.LatestBookingStatus = Source.LatestBookingStatus,
            Target.Total_UninvoicedRows_Count = Source.Total_UninvoicedRows_Count,
            Target.Total_Ex_Vat = Source.Total_Ex_Vat,
            Target.Total_DB = Source.Total_DB,
            Target.Total_Incl_Vat = Source.Total_Incl_Vat,
            Target.Uninvoiced_Total_Ex_Vat = Source.Uninvoiced_Total_Ex_Vat,
            Target.Uninvoiced_Total_Incl_Vat = Source.Uninvoiced_Total_Incl_Vat,
            Target.Total_Cost = Source.Total_Cost,
            Target.Total_Invoiced_Cost = Source.Total_Invoiced_Cost,
            Target.Total_DG = Source.Total_DG,
            Target.Buildings = Source.Buildings,
            Target.UpcomoingTaskId = Source.UpcomoingTaskId,
            Target.UpcomoingTaskDueDate = Source.UpcomoingTaskDueDate,
            Target.LastSmsSent = Source.LastSmsSent,
            Target.LastMailSent = Source.LastMailSent,
            Target.DuettOrderNumber = Source.DuettOrderNumber,
            Target.UpdatedAt = GETDATE(),
            Target.CustomerWantServiceContract = Source.CustomerWantServiceContract,
            Target.ServiceContractMonth = Source.ServiceContractMonth,
            Target.RentalInvoiceType = Source.RentalInvoiceType
    WHEN NOT MATCHED BY TARGET AND Source.OperationType IN ('U', 'I')
        THEN INSERT (
            OrderId, Number, Name, CustomerId, CustomerName, Contact_FirstName, Contact_LastName,
            ProjectLead_Id, ProjectLead_Name, OurReference_Name, DepartmentId, Responsible_Id,
            ResponsibleName, SharePoint_Id, Heading, Progress, StartDate, EndDate, ProjectAddressId,
            ServiceContractId, StartAt, EndAt, Type_Id, OrderDate, DeliveryDate,
            DeliveryTime, DeliveryTerm, DeliveryTerms_Id, DeliveryTerms_Name, VismaBusiness_Id, InvoiceCurrencyId, Type, Standard,
            DepartmentName, Description, Tasks_Performed, Internal_Comments, Participant,
            NewSupplierInvoicesCount, Participant_Name, Status, Status_Name, Status_Color, 
            ProjectAddress_Zip, ProjectAddress_Info, Equipment_Fabricate_Id, Equipment_Model_Id, 
            Equipment_Serial_Number, Equipment_Fabricate_Name, Equipment_Model_Name, Equipment_Id, 
            ResponsibleStatus_UserId, ResponsibleStatus_State, Project_Id, InvoiceReference, Your_Reference, 
            CustomerPhone_Dialcode, CustomerPhone, CustomerEmail, ProjectNumber, ProjectName,
            Is_UnAssigned, ParticipantCount, ResponsibleFilter,
            StatusFilter, BookingId, CustomerBookingId, LatestBookingStatus, 
            Total_UninvoicedRows_Count, Total_Ex_Vat, Total_DB, Total_Incl_Vat, 
            Uninvoiced_Total_Ex_Vat, Uninvoiced_Total_Incl_Vat, Total_Cost, 
            Total_Invoiced_Cost, Total_DG, Buildings, UpcomoingTaskId, UpcomoingTaskDueDate, 
            LastSmsSent, LastMailSent, DuettOrderNumber, CreatedAt, UpdatedAt, CustomerWantServiceContract, ServiceContractMonth, RentalInvoiceType
        )
        VALUES (
            Source.OrderId, Source.Number, Source.Name, Source.CustomerId, Source.CustomerName,
            Source.Contact_FirstName, Source.Contact_LastName, Source.ProjectLead_Id, Source.ProjectLead_Name,
            Source.OurReference_Name, Source.DepartmentId, Source.Responsible_Id, Source.ResponsibleName,
            Source.SharePoint_Id, Source.Heading, Source.Progress, Source.StartDate, Source.EndDate,
            Source.ProjectAddressId, Source.ServiceContractId, Source.StartAt,
            Source.EndAt, Source.Type_Id, Source.OrderDate, Source.DeliveryDate, Source.DeliveryTime,
            Source.DeliveryTerm, Source.DeliveryTerms_Id, Source.DeliveryTerms_Name, Source.VismaBusiness_Id, Source.InvoiceCurrencyId, Source.Type,
            Source.Standard, Source.DepartmentName, Source.Description, Source.Tasks_Performed,
            Source.Internal_Comments, Source.Participant, Source.NewSupplierInvoicesCount, 
            Source.Participant_Name, Source.Status, Source.Status_Name, Source.Status_Color, 
            Source.ProjectAddress_Zip, Source.ProjectAddress_Info, Source.Equipment_Fabricate_Id, 
            Source.Equipment_Model_Id, Source.Equipment_Serial_Number, Source.Equipment_Fabricate_Name, 
            Source.Equipment_Model_Name, Source.Equipment_Id, Source.ResponsibleStatus_UserId, 
            Source.ResponsibleStatus_State, Source.Project_Id, Source.InvoiceReference, 
            Source.Your_Reference, Source.CustomerPhone_Dialcode, Source.CustomerPhone, 
            Source.CustomerEmail, Source.ProjectNumber, Source.ProjectName, 
            Source.Is_UnAssigned, Source.ParticipantCount, Source.ResponsibleFilter,
            Source.StatusFilter, Source.BookingId, Source.CustomerBookingId, Source.LatestBookingStatus,
            Source.Total_UninvoicedRows_Count, Source.Total_Ex_Vat, Source.Total_DB, Source.Total_Incl_Vat, 
            Source.Uninvoiced_Total_Ex_Vat, Source.Uninvoiced_Total_Incl_Vat,
            Source.Total_Cost, Source.Total_Invoiced_Cost, Source.Total_DG, Source.Buildings, 
            Source.UpcomoingTaskId, Source.UpcomoingTaskDueDate, Source.LastSmsSent, Source.LastMailSent,
            Source.DuettOrderNumber, Source.Created_On, GETDATE(), Source.CustomerWantServiceContract, Source.ServiceContractMonth, Source.RentalInvoiceType
        );

    -- Handle Order deletions
    MERGE OrderPaginationView AS Target
    USING (
        SELECT 
            cl.PrimaryKeyValue AS OrderId,
            cl.OperationType AS OperationType
        FROM @DeleteChanges cl
        WHERE cl.TableName = 'Order'
    ) AS Source
    ON Target.OrderId = Source.OrderId
    WHEN MATCHED AND Source.OperationType = 'D'
        THEN DELETE;

    -- Update materialized view based on changes in Customer
    UPDATE target
    SET target.CustomerName = CASE 
                                WHEN source.OperationType IN ('U', 'I') THEN source.CustomerName 
                                ELSE ''
                              END,
        target.UpdatedAt = GETDATE()
    FROM OrderPaginationView AS target
    JOIN (
        SELECT 
            cl.PrimaryKeyValue AS CustomerId,
            Customer.Name AS CustomerName,
            cl.OperationType
        FROM @UpdateChanges cl
        JOIN Customer ON Customer.Id = cl.PrimaryKeyValue
        WHERE cl.TableName = 'Customer'
    ) AS source ON target.CustomerId = source.CustomerId;

    -- Update materialized view based on changes in Contact
    UPDATE target
    SET target.Contact_FirstName = CASE 
                                     WHEN source.OperationType IN ('U', 'I') THEN source.ContactFirstName 
                                     ELSE ''
                                   END,
        target.Contact_LastName = CASE 
                                    WHEN source.OperationType IN ('U', 'I') THEN source.ContactLastName 
                                    ELSE ''
                                  END,
        target.UpdatedAt = GETDATE()
    FROM OrderPaginationView AS target
    JOIN (
        SELECT 
            cl.PrimaryKeyValue AS ContactId,
            Contact.FirstName AS ContactFirstName,
            Contact.LastName AS ContactLastName,
            cl.OperationType
        FROM @UpdateChanges cl
        JOIN Contact ON Contact.Id = cl.PrimaryKeyValue
        WHERE cl.TableName = 'Contact'
    ) AS source ON EXISTS(SELECT 1 FROM [Order] WHERE [Order].Id = target.OrderId AND [Order].Contact_Id = source.ContactId);

    -- Update materialized view based on changes in User (for Responsible, ProjectLead, OurReference)
    UPDATE target
    SET target.ResponsibleName = CASE 
                                   WHEN source.OperationType IN ('U', 'I') AND target.Responsible_Id = source.UserId THEN source.UserInitial 
                                   ELSE target.ResponsibleName
                                 END,
        target.ProjectLead_Name = CASE 
                                    WHEN source.OperationType IN ('U', 'I') AND target.ProjectLead_Id = source.UserId THEN source.UserName 
                                    ELSE target.ProjectLead_Name
                                  END,
        target.OurReference_Name = CASE 
                                     WHEN source.OperationType IN ('U', 'I') AND EXISTS(
                                       SELECT 1 FROM [Order] o WHERE o.Id = target.OrderId AND o.Our_Reference = source.UserId
                                     ) THEN source.UserName 
                                     ELSE target.OurReference_Name
                                   END,
        target.UpdatedAt = GETDATE()
    FROM OrderPaginationView AS target
    JOIN (
        SELECT 
            cl.PrimaryKeyValue AS UserId,
            [User].Initial AS UserInitial,
            [User].Name AS UserName,
            cl.OperationType
        FROM @UpdateChanges cl
        JOIN [User] ON [User].Id = cl.PrimaryKeyValue
        WHERE cl.TableName = 'User'
    ) AS source ON (
        target.Responsible_Id = source.UserId 
        OR target.ProjectLead_Id = source.UserId 
        OR EXISTS(SELECT 1 FROM [Order] o WHERE o.Id = target.OrderId AND o.Our_Reference = source.UserId)
    );

    -- Update Participant_Name when User changes affect participants
    UPDATE target
    SET target.Participant_Name = (
            Select TOP(1) [User].Initial 
            FROM [User] 
            WHERE [User].Id IN (
                Select * FROM SplitString(SUBSTRING(o.Participant, 2, LEN(o.Participant) - 2), ',')
            ) 
            FOR JSON AUTO
        ),
        target.UpdatedAt = GETDATE()
    FROM OrderPaginationView AS target
    JOIN [Order] o ON o.Id = target.OrderId
    WHERE EXISTS (
        SELECT 1 FROM @UpdateChanges cl
        WHERE cl.TableName = 'User' 
          AND cl.PrimaryKeyValue IN (
              Select * FROM SplitString(SUBSTRING(o.Participant, 2, LEN(o.Participant) - 2), ',')
          )
    );

    -- Update materialized view based on changes in Department
    UPDATE target
    SET target.DepartmentName = CASE 
                                  WHEN source.OperationType IN ('U', 'I') THEN source.DepartmentName 
                                  ELSE ''
                                END,
        target.UpdatedAt = GETDATE()
    FROM OrderPaginationView AS target
    JOIN (
        SELECT 
            cl.PrimaryKeyValue AS DepartmentId,
            Department.Name AS DepartmentName,
            cl.OperationType
        FROM @UpdateChanges cl
        JOIN Department ON Department.Id = cl.PrimaryKeyValue
        WHERE cl.TableName = 'Department'
    ) AS source ON target.DepartmentId = source.DepartmentId;

    -- Update materialized view based on changes in OrderType
    UPDATE target
    SET target.Type = CASE 
                        WHEN source.OperationType IN ('U', 'I') THEN source.TypeName 
                        ELSE ''
                      END,
        target.UpdatedAt = GETDATE()
    FROM OrderPaginationView AS target
    JOIN (
        SELECT 
            cl.PrimaryKeyValue AS TypeId,
            OrderType.Name AS TypeName,
            cl.OperationType
        FROM @UpdateChanges cl
        JOIN OrderType ON OrderType.Id = cl.PrimaryKeyValue
        WHERE cl.TableName = 'OrderType'
    ) AS source ON target.Type_Id = source.TypeId;

    -- Update materialized view based on changes in Project
    UPDATE target
    SET target.ProjectNumber = CASE 
                                 WHEN source.OperationType IN ('U', 'I') THEN source.ProjectNumber 
                                 ELSE ''
                               END,
        target.ProjectName = CASE 
                               WHEN source.OperationType IN ('U', 'I') THEN source.ProjectName 
                               ELSE ''
                             END,
        target.UpdatedAt = GETDATE()
    FROM OrderPaginationView AS target
    JOIN (
        SELECT 
            cl.PrimaryKeyValue AS ProjectId,
            Project.Number AS ProjectNumber,
            Project.Name AS ProjectName,
            cl.OperationType
        FROM @UpdateChanges cl
        JOIN Project ON Project.Id = cl.PrimaryKeyValue
        WHERE cl.TableName = 'Project'
    ) AS source ON target.Project_Id = source.ProjectId;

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
     FROM OrderPaginationView AS target
     JOIN (
         SELECT 
             cl.PrimaryKeyValue AS EquipmentId,
             Equipment.Serial_Number AS EquipmentSerialNumber,
             Equipment.Fabricate_Id AS EquipmentFabricateId,
             Equipment.Model_Id AS EquipmentModelId,
             EF.Name AS EquipmentFabricateName,
             EM.Name AS EquipmentModelName,
             cl.OperationType
         FROM @UpdateChanges cl
         JOIN Equipment ON Equipment.Id = cl.PrimaryKeyValue
         LEFT JOIN EquipmentFabricate EF ON EF.Id = Equipment.Fabricate_Id
         LEFT JOIN EquipmentModel EM ON EM.Id = Equipment.Model_Id
         WHERE cl.TableName = 'Equipment'
     ) AS source ON target.Equipment_Id = source.EquipmentId;

     -- Update materialized view based on changes in EquipmentFabricate
     UPDATE target
     SET target.Equipment_Fabricate_Name = CASE 
                                             WHEN source.OperationType IN ('U', 'I') THEN source.FabricateName 
                                             ELSE ''
                                           END,
         target.UpdatedAt = GETDATE()
     FROM OrderPaginationView AS target
     JOIN (
         SELECT 
             cl.PrimaryKeyValue AS FabricateId,
             EquipmentFabricate.Name AS FabricateName,
             cl.OperationType
         FROM @UpdateChanges cl
         JOIN EquipmentFabricate ON EquipmentFabricate.Id = cl.PrimaryKeyValue
         WHERE cl.TableName = 'EquipmentFabricate'
     ) AS source ON target.Equipment_Fabricate_Id = source.FabricateId;

     -- Update materialized view based on changes in EquipmentModel
     UPDATE target
     SET target.Equipment_Model_Name = CASE 
                                         WHEN source.OperationType IN ('U', 'I') THEN source.ModelName 
                                         ELSE ''
                                       END,
         target.UpdatedAt = GETDATE()
     FROM OrderPaginationView AS target
     JOIN (
         SELECT 
             cl.PrimaryKeyValue AS ModelId,
             EquipmentModel.Name AS ModelName,
             cl.OperationType
         FROM @UpdateChanges cl
         JOIN EquipmentModel ON EquipmentModel.Id = cl.PrimaryKeyValue
         WHERE cl.TableName = 'EquipmentModel'
     ) AS source ON target.Equipment_Model_Id = source.ModelId;

    -- Update materialized view based on changes in OrderStandard
    UPDATE target
    SET target.Standard = CASE 
                            WHEN source.OperationType IN ('U', 'I') THEN source.StandardName 
                            ELSE ''
                          END,
        target.UpdatedAt = GETDATE()
    FROM OrderPaginationView AS target
    JOIN (
        SELECT 
            cl.PrimaryKeyValue AS StandardId,
            OrderStandard.Name AS StandardName,
            cl.OperationType
        FROM @UpdateChanges cl
        JOIN OrderStandard ON OrderStandard.Id = cl.PrimaryKeyValue
        WHERE cl.TableName = 'OrderStandard'
    ) AS source ON EXISTS(SELECT 1 FROM [Order] WHERE [Order].Id = target.OrderId AND [Order].Standard_Id = source.StandardId);

    -- Update materialized view based on changes in CustomerAddress (Project Address)
    UPDATE target
    SET target.ProjectAddress_Zip = CASE 
                                      WHEN source.OperationType IN ('U', 'I') THEN TRY_CAST(source.PostCode as int)
                                      ELSE NULL
                                    END,
        target.ProjectAddress_Info = CASE 
                                       WHEN source.OperationType IN ('U', 'I') THEN 
                                         (SELECT CONCAT_WS(', ', IIF (source.Address1 = '', NULL, source.Address1), 
                                                             IIF (source.Address2 = '', NULL, source.Address2), 
                                                             IIF (source.City = '', NULL, source.City),
                                                             IIF (source.PostCode = '', NULL, source.PostCode)))
                                       ELSE ''
                                     END,
        target.UpdatedAt = GETDATE()
    FROM OrderPaginationView AS target
    JOIN (
        SELECT 
            cl.PrimaryKeyValue AS AddressId,
            CustomerAddress.Address1,
            CustomerAddress.Address2,
            CustomerAddress.City,
            CustomerAddress.PostCode,
            cl.OperationType
        FROM @UpdateChanges cl
        JOIN CustomerAddress ON CustomerAddress.Id = cl.PrimaryKeyValue
        WHERE cl.TableName = 'CustomerAddress'
    ) AS source ON target.ProjectAddressId = source.AddressId;

    -- Update materialized view based on changes in OrderStatusList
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
    FROM OrderPaginationView AS target
    JOIN (
        SELECT 
            cl.PrimaryKeyValue AS StatusValue,
            OrderStatusList.Name AS StatusName,
            OrderStatusList.Color AS StatusColor,
            cl.OperationType
        FROM @UpdateChanges cl
        JOIN OrderStatusList ON OrderStatusList.Status = cl.PrimaryKeyValue
        WHERE cl.TableName = 'OrderStatusList'
    ) AS source ON target.Status = source.StatusValue;

    -- Update materialized view based on changes in OrderOverview (recalculate totals)
    UPDATE target
    SET target.Total_UninvoicedRows_Count = (
            SELECT COUNT(*) 
            FROM [OrderOverview] 
            LEFT JOIN OrderOverviewIntegrationReference ON OrderOverviewIntegrationReference.OrderOverviewId = [OrderOverview].Id
            WHERE Order_Id = target.OrderId 
                AND ([OrderOverview].Invoice_Id is null OR [OrderOverview].Invoice_Id = 0)
                AND (OrderOverviewIntegrationReference.PowerOfficeId is null)
                AND (([OrderOverview].Is_Excluded is null OR [OrderOverview].Is_Excluded = 0) 
                AND ([OrderOverview].Is_Excluded_From_Invoice is null OR [OrderOverview].Is_Excluded_From_Invoice = 0))
                AND ([OrderOverview].Parent_Row is null OR [OrderOverview].Parent_Row = 0) 
                AND ([OrderOverview].PackageId is null OR [OrderOverview].PackageId = 0) 
                AND ([OrderOverview].MainPackageId is null OR [OrderOverview].MainPackageId = 0)
        ),
        target.Total_Ex_Vat = (
            SELECT SUM(ISNULL(Sum_Ex_Vat, 0)) 
            FROM [OrderOverview] 
            WHERE Order_Id = target.OrderId 
                AND (([OrderOverview].Is_Excluded is null OR [OrderOverview].Is_Excluded = 0) 
                AND ([OrderOverview].Is_Excluded_From_Invoice is null OR [OrderOverview].Is_Excluded_From_Invoice = 0))
                AND ([OrderOverview].Parent_Row is null OR [OrderOverview].Parent_Row = 0) 
                AND ([OrderOverview].PackageId is null OR [OrderOverview].PackageId = 0) 
                AND ([OrderOverview].MainPackageId is null OR [OrderOverview].MainPackageId = 0)
        ),
        target.Total_DB = (
            SELECT SUM(ISNULL(DB, 0)) 
            FROM [OrderOverview] 
            WHERE Order_Id = target.OrderId 
                AND (([OrderOverview].Is_Excluded is null OR [OrderOverview].Is_Excluded = 0) 
                AND ([OrderOverview].Is_Excluded_From_Invoice is null OR [OrderOverview].Is_Excluded_From_Invoice = 0))
                AND ([OrderOverview].Parent_Row is null OR [OrderOverview].Parent_Row = 0) 
                AND ([OrderOverview].PackageId is null OR [OrderOverview].PackageId = 0) 
                AND ([OrderOverview].MainPackageId is null OR [OrderOverview].MainPackageId = 0)
        ),
        target.Total_Incl_Vat = (
            SELECT SUM(ISNULL(Price, 0)) 
            FROM [OrderOverview] 
            WHERE Order_Id = target.OrderId
                AND (([OrderOverview].Is_Excluded is null OR [OrderOverview].Is_Excluded = 0) 
                AND ([OrderOverview].Is_Excluded_From_Invoice is null OR [OrderOverview].Is_Excluded_From_Invoice = 0))
                AND ([OrderOverview].Parent_Row is null OR [OrderOverview].Parent_Row = 0) 
                AND ([OrderOverview].PackageId is null OR [OrderOverview].PackageId = 0) 
                AND ([OrderOverview].MainPackageId is null OR [OrderOverview].MainPackageId = 0)
        ),
        target.Uninvoiced_Total_Ex_Vat = (
            SELECT SUM(ISNULL(Sum_Ex_Vat, 0)) 
            FROM [OrderOverview] 
            WHERE Order_Id = target.OrderId 
                AND ([OrderOverview].Invoice_Id is null OR [OrderOverview].Invoice_Id = 0)
                AND (([OrderOverview].Is_Excluded is null OR [OrderOverview].Is_Excluded = 0) 
                AND ([OrderOverview].Is_Excluded_From_Invoice is null OR [OrderOverview].Is_Excluded_From_Invoice = 0))
                AND ([OrderOverview].IsInformation IS NULL OR [OrderOverview].IsInformation = 0)
                AND ([OrderOverview].Parent_Row is null OR [OrderOverview].Parent_Row = 0) 
                AND ([OrderOverview].PackageId is null OR [OrderOverview].PackageId = 0) 
                AND ([OrderOverview].MainPackageId is null OR [OrderOverview].MainPackageId = 0)
        ),
        target.Uninvoiced_Total_Incl_Vat = (
            SELECT SUM(ISNULL(Price, 0)) 
            FROM [OrderOverview] 
            WHERE Order_Id = target.OrderId
                AND ([OrderOverview].Invoice_Id is null OR [OrderOverview].Invoice_Id = 0)
                AND (([OrderOverview].Is_Excluded is null OR [OrderOverview].Is_Excluded = 0) 
                AND ([OrderOverview].Is_Excluded_From_Invoice is null OR [OrderOverview].Is_Excluded_From_Invoice = 0))
                AND ([OrderOverview].IsInformation IS NULL OR [OrderOverview].IsInformation = 0)
                AND ([OrderOverview].Parent_Row is null OR [OrderOverview].Parent_Row = 0) 
                AND ([OrderOverview].PackageId is null OR [OrderOverview].PackageId = 0) 
                AND ([OrderOverview].MainPackageId is null OR [OrderOverview].MainPackageId = 0)
        ),
        target.Total_Cost = (
            SELECT SUM(ISNULL(Cost, 0)) 
            FROM [OrderOverview] 
            WHERE Order_Id = target.OrderId 
                AND (([OrderOverview].Is_Excluded is null OR [OrderOverview].Is_Excluded = 0) 
                AND ([OrderOverview].Is_Excluded_From_Invoice is null OR [OrderOverview].Is_Excluded_From_Invoice = 0))
                AND ([OrderOverview].Parent_Row is null OR [OrderOverview].Parent_Row = 0) 
                AND ([OrderOverview].PackageId is null OR [OrderOverview].PackageId = 0) 
                AND ([OrderOverview].MainPackageId is null OR [OrderOverview].MainPackageId = 0)
        ),
        target.Total_Invoiced_Cost = (
            SELECT SUM(ISNULL(Cost, 0)) 
            FROM [OrderOverview] 
            WHERE Order_Id = target.OrderId
                AND (([OrderOverview].Is_Excluded is null OR [OrderOverview].Is_Excluded = 0) 
                AND ([OrderOverview].Is_Excluded_From_Invoice is null OR [OrderOverview].Is_Excluded_From_Invoice = 0))
                AND ([OrderOverview].Parent_Row is null OR [OrderOverview].Parent_Row = 0) 
                AND ([OrderOverview].PackageId is null OR [OrderOverview].PackageId = 0) 
                AND ([OrderOverview].MainPackageId is null OR [OrderOverview].MainPackageId = 0) 
                AND ([OrderOverview].Invoice_Id is not null OR [OrderOverview].Invoice_Id != 0)
        ),
        target.UpdatedAt = GETDATE()
    FROM OrderPaginationView AS target
    WHERE target.OrderId IN (
        SELECT DISTINCT oo.Order_Id 
        FROM @UpdateChanges cl
        JOIN OrderOverview oo ON oo.Id = cl.PrimaryKeyValue
        WHERE cl.TableName = 'OrderOverview'
    );

    -- Calculate Total_DG (Gross Margin %) for affected orders
    UPDATE OrderPaginationView
    SET Total_DG = ((Total_DB * 100) / CASE WHEN Total_Ex_Vat = 0 THEN 1 ELSE Total_Ex_Vat END)
    WHERE OrderId IN (
        SELECT DISTINCT oo.Order_Id 
        FROM @UpdateChanges cl
        JOIN OrderOverview oo ON oo.Id = cl.PrimaryKeyValue
        WHERE cl.TableName = 'OrderOverview'
    );

    -- Update Buildings information when OrderBuilding or Building changes
    UPDATE target
    SET target.Buildings = (
            SELECT Building.Address, Building.Short_Name, Building.Zip, Building.City 
            FROM Building 
            WHERE Building.Id IN (
                SELECT OrderBuilding.Building_Id 
                FROM OrderBuilding 
                WHERE OrderBuilding.Order_Id = target.OrderId
            ) 
            FOR JSON AUTO
        ),
        target.UpdatedAt = GETDATE()
    FROM OrderPaginationView AS target
    WHERE target.OrderId IN (
        SELECT DISTINCT 
            CASE 
                WHEN cl.TableName = 'OrderBuilding' THEN ob.Order_Id
                WHEN cl.TableName = 'Building' THEN ob2.Order_Id
                ELSE NULL
            END
        FROM @UpdateChanges cl
        LEFT JOIN OrderBuilding ob ON ob.Id = cl.PrimaryKeyValue AND cl.TableName = 'OrderBuilding'
        LEFT JOIN OrderBuilding ob2 ON ob2.Building_Id = cl.PrimaryKeyValue AND cl.TableName = 'Building'
        WHERE cl.TableName IN ('OrderBuilding', 'Building')
          AND (ob.Order_Id IS NOT NULL OR ob2.Order_Id IS NOT NULL)
    );

    -- Update upcoming task fields when ToDo changes (single update handles both cases)
    UPDATE opv
    SET 
        UpcomoingTaskId = ut.Id,
        UpcomoingTaskDueDate = ut.DueDate,
        UpdatedAt = GETDATE()
    FROM OrderPaginationView opv
    LEFT JOIN (
        SELECT 
            t.ProjectId,
            t.Id,
            t.DueDate,
            ROW_NUMBER() OVER (PARTITION BY t.ProjectId ORDER BY t.DueDate ASC) as rn
        FROM ToDo t
        WHERE t.DueDate >= CAST(GETDATE() AS DATE)
    ) ut ON opv.OrderId = ut.ProjectId AND ut.rn = 1
    WHERE EXISTS (
        SELECT 1 FROM @UpdateChanges uc 
        WHERE uc.TableName = 'ToDo' 
          AND (uc.PrimaryKeyValue IN (
              SELECT t2.Id FROM ToDo t2 WHERE t2.ProjectId = opv.OrderId
          ) OR uc.PrimaryKeyValue = opv.OrderId)
    );

    -- Update booking fields when CustomerBooking or Booking changes
    UPDATE opv
    SET 
        BookingId = booking_data.BookingId,
        CustomerBookingId = booking_data.CustomerBookingId,
        LatestBookingStatus = booking_data.LatestBookingStatus,
        UpdatedAt = GETDATE()
    FROM OrderPaginationView opv
    INNER JOIN (
        SELECT 
            o.Id as OrderId,
            Booking.Id As BookingId,
            LastCustomerBooking.Id As CustomerBookingId,
            IIF(Booking.Id is not null and LastCustomerBooking.Id is not null, (
                Case
                    When LastCustomerBooking.Accepted is null Then 1
                    When LastCustomerBooking.Accepted = 1 Then 2
                    When LastCustomerBooking.Accepted = 0 Then 3
                    When LastCustomerBooking.Accepted = 2 Then 4
                End
            ), 0) As LatestBookingStatus
        FROM [Order] o
        LEFT JOIN CustomerBooking as LastCustomerBooking ON LastCustomerBooking.Id = (
            Select TOP(1) [CustomerBooking].Id 
            FROM [CustomerBooking]
            JOIN [Booking] ON [Booking].Id = [CustomerBooking].MainBookingId
            WHERE [CustomerBooking].RecordId = o.Id
                AND [Booking].ModuleId = 1 -- 1 = Order
                AND [Booking].BookingStatus = 1 -- 1 = Open
                AND (CAST([Booking].BookingEnd AS DATETIME) + CAST([Booking].WorkHoursEnd AS DATETIME)) > GETDATE()
            ORDER BY [CustomerBooking].Id DESC
        )
        LEFT JOIN Booking ON Booking.Id = LastCustomerBooking.MainBookingId
        WHERE EXISTS (
            SELECT 1 FROM @UpdateChanges uc 
            WHERE (uc.TableName = 'CustomerBooking' AND uc.PrimaryKeyValue IN (
                SELECT cb.Id FROM CustomerBooking cb WHERE cb.RecordId = o.Id
            ))
            OR (uc.TableName = 'Booking' AND uc.PrimaryKeyValue IN (
                SELECT b.Id FROM Booking b 
                JOIN CustomerBooking cb ON cb.MainBookingId = b.Id
                WHERE cb.RecordId = o.Id
            ))
        )
    ) booking_data ON opv.OrderId = booking_data.OrderId;

    -- Update LastSmsSent when SmsSentTrack changes
    UPDATE opv
    SET 
        LastSmsSent = sst.DateOn,
        UpdatedAt = GETDATE()
    FROM OrderPaginationView opv
    INNER JOIN (
        SELECT 
            sst.RecordId,
            sst.DateOn,
            ROW_NUMBER() OVER (PARTITION BY sst.RecordId ORDER BY sst.Id DESC) as rn
        FROM SmsSentTrack sst
        WHERE sst.ModuleId = 1
          AND EXISTS (
              SELECT 1 FROM @UpdateChanges uc 
              WHERE uc.TableName = 'SmsSentTrack' 
                AND (uc.PrimaryKeyValue = sst.Id OR uc.PrimaryKeyValue = sst.RecordId)
          )
    ) sst ON opv.OrderId = sst.RecordId AND sst.rn = 1;

    -- Update LastMailSent when MailSentHistory changes
    UPDATE opv
    SET 
        LastMailSent = msh.SentOn,
        UpdatedAt = GETDATE()
    FROM OrderPaginationView opv
    INNER JOIN (
        SELECT 
            msh.RecordId,
            msh.SentOn,
            ROW_NUMBER() OVER (PARTITION BY msh.RecordId ORDER BY msh.Id DESC) as rn
        FROM MailSentHistory msh
        WHERE msh.ModuleId = 1
          AND EXISTS (
              SELECT 1 FROM @UpdateChanges uc 
              WHERE uc.TableName = 'MailSentHistory' 
                AND (uc.PrimaryKeyValue = msh.Id OR uc.PrimaryKeyValue = msh.RecordId)
          )
    ) msh ON opv.OrderId = msh.RecordId AND msh.rn = 1;

    -- Update NewSupplierInvoicesCount when TripletexSupplierInvoice changes
    UPDATE opv
    SET 
        NewSupplierInvoicesCount = ISNULL(tsi_counts.TotalCount, 0),
        UpdatedAt = GETDATE()
    FROM OrderPaginationView opv
    LEFT JOIN (
        SELECT 
            tsi.OrderId,
            COUNT(*) as TotalCount
        FROM TripletexSupplierInvoice tsi
        WHERE tsi.IsImported = 0 
          AND (tsi.IsDeleted is null OR tsi.IsDeleted = 0)
          AND tsi.OrderId > 0
        GROUP BY tsi.OrderId
    ) tsi_counts ON opv.OrderId = tsi_counts.OrderId
    WHERE EXISTS (
        SELECT 1 FROM @UpdateChanges uc 
        WHERE uc.TableName = 'TripletexSupplierInvoice' 
          AND uc.PrimaryKeyValue IN (
              SELECT tsi2.Id FROM TripletexSupplierInvoice tsi2 WHERE tsi2.OrderId = opv.OrderId
          )
    );

    -- Update Equipment fields when OrderEquipment changes
    -- we can't use this columns, because one order can have multiple equipments
    -- equipment's order list we always show the respective equipment on the order details page
    -- so commenting out this part of the code
     UPDATE opv
     SET 
         Equipment_Id = eq_data.Equipment_Id,
         Equipment_Fabricate_Id = eq_data.Equipment_Fabricate_Id,
         Equipment_Model_Id = eq_data.Equipment_Model_Id,
         Equipment_Serial_Number = eq_data.Equipment_Serial_Number,
         Equipment_Fabricate_Name = eq_data.Equipment_Fabricate_Name,
         Equipment_Model_Name = eq_data.Equipment_Model_Name,
         UpdatedAt = GETDATE()
     FROM OrderPaginationView opv
     LEFT JOIN (
         SELECT 
             oe.Order_Id,
             Equipment.Id As Equipment_Id,
             Equipment.Fabricate_Id AS Equipment_Fabricate_Id,
             Equipment.Model_Id AS Equipment_Model_Id,
             Equipment.Serial_Number AS Equipment_Serial_Number,
             EF.Name As Equipment_Fabricate_Name,
             EM.Name As Equipment_Model_Name,
             ROW_NUMBER() OVER (PARTITION BY oe.Order_Id ORDER BY oe.Id) as rn
         FROM OrderEquipment oe
         LEFT JOIN Equipment ON Equipment.Id = oe.Equipment_Id
         LEFT JOIN EquipmentFabricate EF ON EF.Id = Equipment.Fabricate_Id
         LEFT JOIN EquipmentModel EM ON EM.Id = Equipment.Model_Id
     ) eq_data ON opv.OrderId = eq_data.Order_Id AND eq_data.rn = 1
     WHERE EXISTS (
         SELECT 1 FROM @UpdateChanges uc 
         WHERE uc.TableName = 'OrderEquipment' 
           AND uc.PrimaryKeyValue IN (
               SELECT oe2.Id FROM OrderEquipment oe2 WHERE oe2.Order_Id = opv.OrderId
           )
     );

    -- Update DuettOrderNumber when OrderIntegrationReference changes
    UPDATE opv
    SET 
        DuettOrderNumber = oir_data.Duett_Order_Reference,
        UpdatedAt = GETDATE()
    FROM OrderPaginationView opv
    INNER JOIN (
        SELECT 
            oir.OrderNumber,
            oir.Duett_Order_Reference,
            ROW_NUMBER() OVER (PARTITION BY oir.OrderNumber ORDER BY oir.Id ASC) as rn
        FROM OrderIntegrationReference oir
        WHERE EXISTS (
            SELECT 1 FROM @UpdateChanges uc 
            WHERE uc.TableName = 'OrderIntegrationReference' 
              AND uc.PrimaryKeyValue = oir.Id
        )
    ) oir_data ON TRY_CAST(opv.Number AS INT) = oir_data.OrderNumber AND oir_data.rn = 1;

    -- Update Total_UninvoicedRows_Count when OrderOverviewIntegrationReference changes
    UPDATE opv
    SET 
        Total_UninvoicedRows_Count = (
            SELECT COUNT(*) 
            FROM [OrderOverview] 
            LEFT JOIN OrderOverviewIntegrationReference ON OrderOverviewIntegrationReference.OrderOverviewId = [OrderOverview].Id
            WHERE Order_Id = opv.OrderId 
                AND ([OrderOverview].Invoice_Id is null OR [OrderOverview].Invoice_Id = 0)
                AND (OrderOverviewIntegrationReference.PowerOfficeId is null)
                AND (([OrderOverview].Is_Excluded is null OR [OrderOverview].Is_Excluded = 0) 
                AND ([OrderOverview].Is_Excluded_From_Invoice is null OR [OrderOverview].Is_Excluded_From_Invoice = 0))
                AND ([OrderOverview].Parent_Row is null OR [OrderOverview].Parent_Row = 0) 
                AND ([OrderOverview].PackageId is null OR [OrderOverview].PackageId = 0) 
                AND ([OrderOverview].MainPackageId is null OR [OrderOverview].MainPackageId = 0)
        ),
        UpdatedAt = GETDATE()
    FROM OrderPaginationView opv
    WHERE EXISTS (
        SELECT 1 FROM @UpdateChanges uc 
        WHERE uc.TableName = 'OrderOverviewIntegrationReference' 
          AND uc.PrimaryKeyValue IN (
              SELECT ooir.Id 
              FROM OrderOverviewIntegrationReference ooir
              JOIN OrderOverview oo ON oo.Id = ooir.OrderOverviewId
              WHERE oo.Order_Id = opv.OrderId
          )
    );

    -- Update materialized view based on changes in DeliveryTerm
    UPDATE target
    SET target.DeliveryTerms_Name = CASE 
                                        WHEN source.OperationType IN ('U', 'I') THEN source.DeliveryTerms_Name 
                                        ELSE ''
                                      END,
        target.UpdatedAt = GETDATE()
    FROM OrderPaginationView AS target
    JOIN (
        SELECT 
            cl.PrimaryKeyValue AS DeliveryTerms_Id,
            DeliveryTerm.Name AS DeliveryTerms_Name,
            cl.OperationType
        FROM @UpdateChanges cl
        JOIN DeliveryTerm ON DeliveryTerm.Id = cl.PrimaryKeyValue
        WHERE cl.TableName = 'DeliveryTerm'
    ) AS source ON target.DeliveryTerms_Id = source.DeliveryTerms_Id;

    -- Clean up processed changes older than 5 minutes
    DELETE FROM ChangeLog WHERE ChangeTimestamp < DATEADD(MINUTE, -5, GETDATE()) AND Processed = 1;

    -- Clean up temporary tables
    IF OBJECT_ID('tempdb..#OrdersWithSupplierInoviceCount') IS NOT NULL DROP TABLE #OrdersWithSupplierInoviceCount;
END;
