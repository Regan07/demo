CREATE OR ALTER PROCEDURE [dbo].[P_CollectOrderTotals]
(
    @OrderId INT = NULL,
    @DaysBackInTime INT = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    /* =========================================================
       1. Order Id Collection
    ========================================================= */

    CREATE TABLE #OrderIds (Order_Id INT PRIMARY KEY);

    IF @OrderId IS NULL
    BEGIN
        IF @DaysBackInTime IS NULL
            INSERT INTO #OrderIds SELECT Id FROM [Order];
        ELSE
            INSERT INTO #OrderIds
            SELECT Id FROM [Order]
            WHERE Updated_On >= DATEADD(DAY, -@DaysBackInTime, GETDATE())
            UNION
            SELECT Order_Id FROM [dbo].[OrderOverview]
            WHERE Modified_On >= DATEADD(DAY, -@DaysBackInTime, GETDATE());
    END
    ELSE
        INSERT INTO #OrderIds VALUES (@OrderId);


    /* =========================================================
       2. Pre-Aggregations
    ========================================================= */

    ;WITH InvoiceAgg AS (
        SELECT
            Order_Id,
            SUM(CASE WHEN Type = 1 THEN Total_sum ELSE 0 END) AS Invoiced,
            SUM(CASE WHEN Type = 2 THEN Total_sum ELSE 0 END) AS CreditedAmount
        FROM Invoice
        WHERE Order_Id IN (SELECT Order_Id FROM #OrderIds)
        GROUP BY Order_Id
    ),

    BalanceAgg AS (
        SELECT OrderId, SUM(Sale) AS BalanceSale
        FROM [OrderBalance]
        WHERE OrderId IN (SELECT Order_Id FROM #OrderIds)
        GROUP BY OrderId
    ),

    HourAgg AS (
        SELECT
            Order_Id,
            SUM(Amount)     AS LoggedHours,
            SUM(To_Invoice) AS HoursToInvoice
        FROM [Hour]
        WHERE State <> 'not_delivered'
          AND Order_Id IN (SELECT Order_Id FROM #OrderIds)
        GROUP BY Order_Id
    ),

    OrderOverviewAgg AS (
        SELECT
            Order_Id,

            SUM(CASE
                    WHEN (Is_Excluded = 0 OR Is_Excluded IS NULL)
                     AND (Is_Excluded_From_Invoice = 0 OR Is_Excluded_From_Invoice IS NULL)
                     AND (Is_Akonto = 0 OR Is_Akonto IS NULL)
                     AND ISNULL(Parent_Row, 0) = 0
                    THEN Sum_Ex_Vat ELSE 0 END) AS NormalToInvoice,

            SUM(CASE
                    WHEN (Is_Excluded = 0 OR Is_Excluded IS NULL)
                     AND ISNULL(Parent_Row, 0) = 0
                    THEN Cost ELSE 0 END) AS NormalCalculatedCost,

            SUM(CASE
                    WHEN (IsFixedPriceRow = 0 OR IsFixedPriceRow IS NULL)
                     AND (AddToFixedPriceRow = 0 OR AddToFixedPriceRow IS NULL)
                     AND (PackageId = 0 OR PackageId IS NULL)
                     AND ISNULL(Parent_Row, 0) = 0
                    THEN Sum_Ex_Vat ELSE 0 END) AS FixedToInvoiceAddon,

            SUM(CASE
                    WHEN (IsFixedPriceRow = 0 OR IsFixedPriceRow IS NULL)
                     AND (AddToFixedPriceRow = 0 OR AddToFixedPriceRow IS NULL)
                     AND Parent_Row IS NULL
                     AND ISNULL(Is_Akonto, 0) <> 1
                     AND (PackageId = 0 OR PackageId IS NULL)
                    THEN Sum_Ex_Vat ELSE 0 END) AS Addon,

            SUM(CASE
                    WHEN (IsFixedPriceRow = 0 OR IsFixedPriceRow IS NULL)
                     AND (AddToFixedPriceRow = 0 OR AddToFixedPriceRow IS NULL)
                     AND Parent_Row IS NULL
                     AND (PackageId = 0 OR PackageId IS NULL)
                    THEN Cost ELSE 0 END) AS AddonCost,

            SUM(CASE
                    WHEN (Is_Excluded = 1 OR Is_Excluded_From_Invoice = 1)
                    THEN Sum_Ex_Vat ELSE 0 END) AS Excluded,

            SUM(CASE
                    WHEN Invoice_Id IS NOT NULL AND Is_Akonto = 1
                    THEN -Sum_Ex_Vat ELSE 0 END) AS Akonto

        FROM [OrderOverview]
        WHERE Order_Id IN (SELECT Order_Id FROM #OrderIds)
        GROUP BY Order_Id
    ),

    /* =========================================================
       3. Final Source CTE  (replaces the USING (...) block)
    ========================================================= */

    SourceData AS (
        SELECT
            O.Id,
            O.CustomerId,
            O.DepartmentId,
            O.PowerOfficeDepartmentCodeId,
            O.ProjectLead_Id,
            O.Number,
            O.Status AS OrderStatus,
            ISNULL(O.Name, '') AS OrderName,
            ISNULL(CAST(O.StartDate AS DATE), '') AS StartDate,
            ISNULL(CAST(O.EndDate AS DATE), '') AS EndDate,
            ISNULL(CAST(O.OrderDate AS DATETIME), '') AS OrderDate,
            ISNULL(CAST(O.Created_On AS DATETIME), '') AS CreatedOn,
            ISNULL(O.InvoiceCurrencyId, '') AS InvoiceCurrencyId,
            IIF(O.IsFixedPriceOrder = 1, 1, 0) AS FixedPriceOrder,

            IIF(O.IsFixedPriceOrder = 1, ISNULL(FP.FixedPrice, 0), ISNULL(O.ExpectedSale, 0)) AS BudgetFixedPrice,
            IIF(O.IsFixedPriceOrder = 1, ISNULL(FP.FixedCost, 0), ISNULL(O.ExpectedCost, 0)) AS BudgetFixedCost,

            ISNULL(IIF(O.IsFixedPriceOrder = 1,
                ISNULL(FP.FixedPrice, 0) + ISNULL(OA.FixedToInvoiceAddon, 0),
                ISNULL(OA.NormalToInvoice, 0)), 0) AS ToInvoice,

            ISNULL(IIF(O.IsFixedPriceOrder = 1,
                ISNULL(FP.FixedCost, 0),
                ISNULL(OA.NormalCalculatedCost, 0)), 0) AS CalculatedCost,

            IIF(O.IsFixedPriceOrder = 1, ISNULL(OA.Addon,     0), 0) AS Addon,
            IIF(O.IsFixedPriceOrder = 1, ISNULL(OA.AddonCost, 0), 0) AS AddonCost,

            IIF(O.IsFixedPriceOrder = 1,
                ISNULL(EX_FP.ExcludedFixedVal, 0),
                ISNULL(OA.Excluded, 0)) AS Excluded,

            ISNULL(OA.Akonto, 0) AS Akonto,

            ISNULL(IA.Invoiced, 0) + ISNULL(BA.BalanceSale, 0) AS Invoiced,
            ISNULL(IA.CreditedAmount, 0) AS CreditedAmount,

            ISNULL(IA.Invoiced, 0)
              + ISNULL(BA.BalanceSale, 0)
              + ISNULL(IA.CreditedAmount, 0) AS TotalInvoiced,

            IIF(O.IsFixedPriceOrder = 1,
                (ISNULL(FP.FixedPrice, 0) + ISNULL(OA.Addon, 0))
                  - ISNULL(FP.FixedCost, 0)
                  - ISNULL(OA.AddonCost, 0),
                ISNULL(OA.NormalToInvoice, 0)
                  - ISNULL(OA.NormalCalculatedCost, 0)) AS DB,

            IIF(O.IsFixedPriceOrder = 1,
                IIF((ISNULL(FP.FixedPrice, 0) + ISNULL(OA.Addon, 0)) <> 0,
                    ROUND(((ISNULL(FP.FixedPrice, 0) + ISNULL(OA.Addon,   0))
                            - ISNULL(FP.FixedCost,  0)
                            - ISNULL(OA.AddonCost,  0))
                          / (ISNULL(FP.FixedPrice, 0) + ISNULL(OA.Addon,  0)) * 100, 2),
                    100),
                IIF(ISNULL(OA.NormalToInvoice, 0) <> 0,
                    ROUND((ISNULL(OA.NormalToInvoice,       0)
                            - ISNULL(OA.NormalCalculatedCost, 0))
                          / ISNULL(OA.NormalToInvoice, 0) * 100, 2),
                    100)) AS DG,

            IIF(O.IsFixedPriceOrder = 1,
                IIF((ISNULL(FP.FixedPrice, 0) + ISNULL(OA.Addon, 0)) <> 0,
                    ROUND(IIF((ISNULL(IA.Invoiced, 0) + ISNULL(BA.BalanceSale, 0) + ISNULL(IA.CreditedAmount, 0)) < 0, 0,
                               ISNULL(IA.Invoiced, 0) + ISNULL(BA.BalanceSale, 0) + ISNULL(IA.CreditedAmount, 0))
                          / (ISNULL(FP.FixedPrice, 0) + ISNULL(OA.Addon, 0)) * 100, 2),
                    100),
                IIF(ISNULL(OA.NormalToInvoice, 0) <> 0,
                    ROUND(IIF((ISNULL(IA.Invoiced, 0) + ISNULL(BA.BalanceSale, 0) + ISNULL(IA.CreditedAmount, 0)) < 0, 0,
                               ISNULL(IA.Invoiced, 0) + ISNULL(BA.BalanceSale, 0) + ISNULL(IA.CreditedAmount, 0))
                          / ISNULL(OA.NormalToInvoice, 0) * 100, 2),
                    100)) AS InvoicedPST,

            ISNULL(HA.LoggedHours, 0) AS LoggedHours,
            ISNULL(HA.HoursToInvoice, 0) AS HoursToInvoice,

            C.CustomerName,
            U.UserId,
            U.EmployeeName,
            OSL.OrderStatusLabel,

            ISNULL((SELECT Name FROM Department D WHERE D.Id = O.DepartmentId), 0) AS DepartmentName,
            ISNULL((SELECT Name FROM PowerOfficeDepartmentCode POD WHERE POD.Id = O.PowerOfficeDepartmentCodeId), 0) AS PODepartmentName,

            ISNULL(CL.Id, '') AS CurrencyId,
            ISNULL(CL.Name, 'NOK') AS CurrencyName,

            ISNULL(CR.ExchangeRate, 1) AS ExchangeRate,

            GETDATE() AS UpdatedOn

        FROM [Order] O
        JOIN #OrderIds I ON I.Order_Id = O.Id

        OUTER APPLY (
            SELECT TOP(1) Sum_Ex_Vat AS FixedPrice, Cost AS FixedCost
            FROM [OrderOverview]
            WHERE IsFixedPriceRow = 1
              AND Order_Id = O.Id
        ) FP

        OUTER APPLY (
            SELECT TOP(1) Sum_Ex_Vat AS ExcludedFixedVal
            FROM [OrderOverview]
            WHERE (Is_Excluded = 1 OR Is_Excluded_From_Invoice = 1)
              AND Order_Id = O.Id
        ) EX_FP

        LEFT JOIN OrderOverviewAgg OA  ON OA.Order_Id = O.Id
        LEFT JOIN InvoiceAgg IA  ON IA.Order_Id = O.Id
        LEFT JOIN BalanceAgg BA  ON BA.OrderId  = O.Id
        LEFT JOIN HourAgg HA  ON HA.Order_Id = O.Id

        LEFT JOIN (SELECT Id AS CustId, Name AS CustomerName FROM Customer) C ON C.CustId = O.CustomerId
        LEFT JOIN (SELECT Id AS UserId, Name AS EmployeeName FROM [User]) U ON U.UserId = O.ProjectLead_Id
        LEFT JOIN (SELECT Id AS StatusId, Name AS OrderStatusLabel FROM OrderStatusList) OSL ON OSL.StatusId = O.Status
        LEFT JOIN (SELECT Id, Name FROM CurrencyList) CL  ON CL.Id = O.InvoiceCurrencyId

        OUTER APPLY (
            SELECT TOP(1) ExchangeRate
            FROM [Currency]
            WHERE CurrencyId = O.InvoiceCurrencyId
              AND ValidFrom  <= ISNULL(O.StartDate, GETDATE())
            ORDER BY ValidFrom DESC
        ) CR
    )

    /* =========================================================
       4a. UPDATE existing rows
    ========================================================= */

    UPDATE T
    SET
         T.[CustomerId]               = S.[CustomerId]
        ,T.[UserId]                   = S.[UserId]
        ,T.[EmployeeName]             = S.[EmployeeName]
        ,T.[Number]                   = S.[Number]
        ,T.[OrderName]                = S.[OrderName]
        ,T.[CustomerName]             = S.[CustomerName]
        ,T.[StartDate]                = S.[StartDate]
        ,T.[EndDate]                  = S.[EndDate]
        ,T.[OrderDate]                = S.[OrderDate]
        ,T.[CreatedOn]                = S.[CreatedOn]
        ,T.[OrderStatus]              = S.[OrderStatus]
        ,T.[OrderStatusLabel]         = S.[OrderStatusLabel]
        ,T.[FixedPriceOrder]          = S.[FixedPriceOrder]
        ,T.[BudgetOrFixedPrice]       = S.[BudgetFixedPrice]
        ,T.[BudgetFixedCost]          = S.[BudgetFixedCost]
        ,T.[ToInvoice]                = S.[ToInvoice]
        ,T.[CalculatedCost]           = S.[CalculatedCost]
        ,T.[Invoiced]                 = S.[Invoiced]
        ,T.[CreditedAmount]           = S.[CreditedAmount]
        ,T.[Akonto]                   = S.[Akonto]
        ,T.[Addon]                    = S.[Addon]
        ,T.[AddonCost]                = S.[AddonCost]
        ,T.[Excluded]                 = S.[Excluded]
        ,T.[TotalInvoiced]            = S.[TotalInvoiced]
        ,T.[CurrencyId]               = S.[CurrencyId]
        ,T.[CurrencyName]             = S.[CurrencyName]
        ,T.[ExchangeRate]             = S.[ExchangeRate]
        ,T.[DB]                       = S.[DB]
        ,T.[DG]                       = S.[DG]
        ,T.[InvoicedPst]              = S.[InvoicedPST]
        ,T.[LoggedHours]              = S.[LoggedHours]
        ,T.[HoursToInvoice]           = S.[HoursToInvoice]
        ,T.[Dep_Id]                   = S.[DepartmentId]
        ,T.[DepartmentName]           = S.[DepartmentName]
        ,T.[PODep_Id]                 = S.[PowerOfficeDepartmentCodeId]
        ,T.[PODepartmentName]         = S.[PODepartmentName]
        ,T.[UpdatedOn]                = S.[UpdatedOn]
    FROM WRepOrderTotals T
    INNER JOIN SourceData S ON S.Id = T.Id;

    /* =========================================================
       4b. INSERT new rows (not yet in target)
    ========================================================= */

    INSERT INTO WRepOrderTotals
        (
             Id
            ,[CustomerId]
            ,[UserId]
            ,[EmployeeName]
            ,[Number]
            ,[OrderName]
            ,[CustomerName]
            ,[StartDate]
            ,[EndDate]
            ,[OrderDate]
            ,[CreatedOn]
            ,[OrderStatus]
            ,[OrderStatusLabel]
            ,[FixedPriceOrder]
            ,[BudgetOrFixedPrice]
            ,[ToInvoice]
            ,[CalculatedCost]
            ,[Invoiced]
            ,[CreditedAmount]
            ,[Akonto]
            ,[Addon]
            ,[AddonCost]
            ,[Excluded]
            ,[TotalInvoiced]
            ,[CurrencyId]
            ,[CurrencyName]
            ,[ExchangeRate]
            ,[DB]
            ,[DG]
            ,[InvoicedPst]
            ,[LoggedHours]
            ,[HoursToInvoice]
            ,[Dep_Id]
            ,[DepartmentName]
            ,[PODep_Id]
            ,[PODepartmentName]
            ,[UpdatedOn]
        )
    SELECT
         S.[Id]
        ,S.[CustomerId]
        ,S.[UserId]
        ,S.[EmployeeName]
        ,S.[Number]
        ,S.[OrderName]
        ,S.[CustomerName]
        ,S.[StartDate]
        ,S.[EndDate]
        ,S.[OrderDate]
        ,S.[CreatedOn]
        ,S.[OrderStatus]
        ,S.[OrderStatusLabel]
        ,S.[FixedPriceOrder]
        ,S.[BudgetFixedPrice]
        ,S.[ToInvoice]
        ,S.[CalculatedCost]
        ,S.[Invoiced]
        ,S.[CreditedAmount]
        ,S.[Akonto]
        ,S.[Addon]
        ,S.[AddonCost]
        ,S.[Excluded]
        ,S.[TotalInvoiced]
        ,S.[CurrencyId]
        ,S.[CurrencyName]
        ,S.[ExchangeRate]
        ,S.[DB]
        ,S.[DG]
        ,S.[InvoicedPST]
        ,S.[LoggedHours]
        ,S.[HoursToInvoice]
        ,S.[DepartmentId]
        ,S.[DepartmentName]
        ,S.[PowerOfficeDepartmentCodeId]
        ,S.[PODepartmentName]
        ,S.[UpdatedOn]
    FROM SourceData S
    WHERE NOT EXISTS (
        SELECT 1 FROM WRepOrderTotals T WHERE T.Id = S.Id
    );

    DROP TABLE #OrderIds;

END;