CREATE OR ALTER PROCEDURE [dbo].[P_CollectOrderTotals]
(
    @OrderId INT = NULL,
    @DaysBackInTime INT = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    /* =========================================================
       1. Order Id Collection  (identical logic to original)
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
       2. Pre-Aggregations  (all filters identical to original)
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
    )

    /* =========================================================
       3. MERGE
    ========================================================= */

    MERGE INTO WRepOrderTotals AS TargetTable
    USING (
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

            ISNULL(IIF(O.IsFixedPriceOrder = 1, ISNULL(FP.FixedPrice, 0) + ISNULL(OA.FixedToInvoiceAddon, 0), ISNULL(OA.NormalToInvoice, 0)), 0) AS ToInvoice,

            ISNULL(IIF(O.IsFixedPriceOrder = 1, ISNULL(FP.FixedCost, 0), ISNULL(OA.NormalCalculatedCost, 0)), 0) AS CalculatedCost,

            IIF(O.IsFixedPriceOrder = 1, ISNULL(OA.Addon,     0), 0) AS Addon,
            IIF(O.IsFixedPriceOrder = 1, ISNULL(OA.AddonCost, 0), 0) AS AddonCost,

            IIF(O.IsFixedPriceOrder = 1, ISNULL(EX_FP.ExcludedFixedVal, 0), ISNULL(OA.Excluded, 0)) AS Excluded,

            ISNULL(OA.Akonto, 0) AS Akonto,

            ISNULL(IA.Invoiced, 0) + ISNULL(BA.BalanceSale, 0) AS Invoiced,
            ISNULL(IA.CreditedAmount, 0) AS CreditedAmount,

            ISNULL(IA.Invoiced, 0)
              + ISNULL(BA.BalanceSale, 0)
              + ISNULL(IA.CreditedAmount, 0) AS TotalInvoiced,

            IIF(O.IsFixedPriceOrder = 1,
                (ISNULL(FP.FixedPrice, 0)  + ISNULL(OA.Addon,     0))
                  - ISNULL(FP.FixedCost,   0)
                  - ISNULL(OA.AddonCost,   0),
                /* non-fixed: AddonCost is 0 per original logic */
                ISNULL(OA.NormalToInvoice, 0)
                  - ISNULL(OA.NormalCalculatedCost, 0)
                  - 0
            )                                               AS DB,

            IIF(O.IsFixedPriceOrder = 1,
                IIF((ISNULL(FP.FixedPrice, 0) + ISNULL(OA.Addon, 0)) <> 0,
                    ROUND(
                        ((ISNULL(FP.FixedPrice, 0) + ISNULL(OA.Addon,    0))
                          - ISNULL(FP.FixedCost,   0)
                          - ISNULL(OA.AddonCost,   0))
                        / (ISNULL(FP.FixedPrice, 0) + ISNULL(OA.Addon,   0)) * 100, 2),
                    100),
                /* non-fixed: AddonCost=0 per original */
                IIF(ISNULL(OA.NormalToInvoice, 0) <> 0,
                    ROUND(
                        (ISNULL(OA.NormalToInvoice,       0)
                          - ISNULL(OA.NormalCalculatedCost, 0)
                          - 0)
                        / ISNULL(OA.NormalToInvoice, 0) * 100, 2),
                    100)
            )                                               AS DG,

            IIF(O.IsFixedPriceOrder = 1,
                IIF((ISNULL(FP.FixedPrice, 0) + ISNULL(OA.Addon, 0)) <> 0,
                    ROUND(
                        IIF((ISNULL(IA.Invoiced, 0) + ISNULL(BA.BalanceSale, 0) + ISNULL(IA.CreditedAmount, 0)) < 0, 0,
                             ISNULL(IA.Invoiced, 0) + ISNULL(BA.BalanceSale, 0) + ISNULL(IA.CreditedAmount, 0))
                        / (ISNULL(FP.FixedPrice, 0) + ISNULL(OA.Addon, 0)) * 100, 2),
                    100),
                IIF(ISNULL(OA.NormalToInvoice, 0) <> 0,
                    ROUND(
                        IIF((ISNULL(IA.Invoiced, 0) + ISNULL(BA.BalanceSale, 0) + ISNULL(IA.CreditedAmount, 0)) < 0, 0,
                             ISNULL(IA.Invoiced, 0) + ISNULL(BA.BalanceSale, 0) + ISNULL(IA.CreditedAmount, 0))
                        / ISNULL(OA.NormalToInvoice, 0) * 100, 2),
                    100)
            ) AS InvoicedPST,

            ISNULL(HA.LoggedHours,    0)                    AS LoggedHours,
            ISNULL(HA.HoursToInvoice, 0)                    AS HoursToInvoice,

            C.CustomerName,

            U.UserId,
            U.EmployeeName,

            OSL.OrderStatusLabel,

            ISNULL((SELECT Name FROM Department       D   WHERE D.Id   = O.DepartmentId),              0) AS DepartmentName,

            ISNULL((SELECT Name FROM PowerOfficeDepartmentCode POD WHERE POD.Id = O.PowerOfficeDepartmentCodeId), 0) AS PODepartmentName,

            ISNULL(CL.Id,   '')     AS CurrencyId,
            ISNULL(CL.Name, 'NOK')  AS CurrencyName,

            /* ExchangeRate — identical to original */
            ISNULL(CR.ExchangeRate, 1) AS ExchangeRate,

            GETDATE() AS UpdatedOn

        FROM [Order] O
        JOIN #OrderIds I ON I.Order_Id = O.Id

        /* Fixed-price headline row */
        OUTER APPLY (
            SELECT TOP(1)
                Sum_Ex_Vat AS FixedPrice,
                Cost       AS FixedCost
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

        LEFT JOIN (SELECT Id AS StatusId, Name AS OrderStatusLabel FROM [OrderStatusList]) OSL ON OSL.StatusId = O.Status

        LEFT JOIN (SELECT Id, Name FROM CurrencyList) CL  ON CL.Id = O.InvoiceCurrencyId

        OUTER APPLY (
            SELECT TOP(1) ExchangeRate
            FROM [Currency]
            WHERE CurrencyId = O.InvoiceCurrencyId
              AND ValidFrom  <= ISNULL(O.StartDate, GETDATE())
            ORDER BY ValidFrom DESC
        ) CR

    ) AS SourceTable
    ON TargetTable.Id = SourceTable.Id

    WHEN MATCHED THEN UPDATE SET
        TargetTable.[CustomerId] = SourceTable.[CustomerId],
        TargetTable.[UserId] = SourceTable.[UserId],
        TargetTable.[EmployeeName] = SourceTable.[EmployeeName],
        TargetTable.[Number] = SourceTable.[Number],
        TargetTable.[OrderName] = SourceTable.[OrderName],
        TargetTable.[CustomerName] = SourceTable.[CustomerName],
        TargetTable.[StartDate] = SourceTable.[StartDate],
        TargetTable.[EndDate] = SourceTable.[EndDate],
        TargetTable.[OrderDate] = SourceTable.[OrderDate],
        TargetTable.[CreatedOn] = SourceTable.[CreatedOn],
        TargetTable.[OrderStatus] = SourceTable.[OrderStatus],
        TargetTable.[OrderStatusLabel] = SourceTable.[OrderStatusLabel],
        TargetTable.[FixedPriceOrder] = SourceTable.[FixedPriceOrder],
        TargetTable.[BudgetOrFixedPrice] = SourceTable.[BudgetFixedPrice],
        TargetTable.[BudgetFixedCost] = SourceTable.[BudgetFixedCost],
        TargetTable.[ToInvoice] = SourceTable.[ToInvoice],
        TargetTable.[CalculatedCost] = SourceTable.[CalculatedCost],
        TargetTable.[Invoiced] = SourceTable.[Invoiced],
        TargetTable.[CreditedAmount] = SourceTable.[CreditedAmount],
        TargetTable.[Akonto] = SourceTable.[Akonto],
        TargetTable.[Addon] = SourceTable.[Addon],
        TargetTable.[AddonCost] = SourceTable.[AddonCost],
        TargetTable.[Excluded] = SourceTable.[Excluded],
        TargetTable.[TotalInvoiced] = SourceTable.[TotalInvoiced],
        TargetTable.[CurrencyId] = SourceTable.[CurrencyId],
        TargetTable.[CurrencyName] = SourceTable.[CurrencyName],
        TargetTable.[ExchangeRate] = SourceTable.[ExchangeRate],
        TargetTable.[DB] = SourceTable.[DB],
        TargetTable.[DG] = SourceTable.[DG],
        TargetTable.[InvoicedPst] = SourceTable.[InvoicedPST],
        TargetTable.[LoggedHours] = SourceTable.[LoggedHours],
        TargetTable.[HoursToInvoice] = SourceTable.[HoursToInvoice],
        TargetTable.[Dep_Id] = SourceTable.[DepartmentId],
        TargetTable.[DepartmentName] = SourceTable.[DepartmentName],
        TargetTable.[PODep_Id] = SourceTable.[PowerOfficeDepartmentCodeId],
        TargetTable.[PODepartmentName] = SourceTable.[PODepartmentName],
        TargetTable.[UpdatedOn] = SourceTable.[UpdatedOn]

    WHEN NOT MATCHED BY TARGET THEN
        INSERT (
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
        VALUES (
             SourceTable.[Id]
            ,SourceTable.[CustomerId]
            ,SourceTable.[UserId]
            ,SourceTable.[EmployeeName]
            ,SourceTable.[Number]
            ,SourceTable.[OrderName]
            ,SourceTable.[CustomerName]
            ,SourceTable.[StartDate]
            ,SourceTable.[EndDate]
            ,SourceTable.[OrderDate]
            ,SourceTable.[CreatedOn]
            ,SourceTable.[OrderStatus]
            ,SourceTable.[OrderStatusLabel]
            ,SourceTable.[FixedPriceOrder]
            ,SourceTable.[BudgetFixedPrice]
            ,SourceTable.[ToInvoice]
            ,SourceTable.[CalculatedCost]
            ,SourceTable.[Invoiced]
            ,SourceTable.[CreditedAmount]
            ,SourceTable.[Akonto]
            ,SourceTable.[Addon]
            ,SourceTable.[AddonCost]
            ,SourceTable.[Excluded]
            ,SourceTable.[TotalInvoiced]
            ,SourceTable.[CurrencyId]
            ,SourceTable.[CurrencyName]
            ,SourceTable.[ExchangeRate]
            ,SourceTable.[DB]
            ,SourceTable.[DG]
            ,SourceTable.[InvoicedPST]
            ,SourceTable.[LoggedHours]
            ,SourceTable.[HoursToInvoice]
            ,SourceTable.[DepartmentId]
            ,SourceTable.[DepartmentName]
            ,SourceTable.[PowerOfficeDepartmentCodeId]
            ,SourceTable.[PODepartmentName]
            ,SourceTable.[UpdatedOn]
        );

    DROP TABLE #OrderIds;

END