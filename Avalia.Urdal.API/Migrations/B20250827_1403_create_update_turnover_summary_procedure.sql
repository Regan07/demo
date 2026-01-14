-- Create stored procedure to update InvoiceTurnoverSummary for a specific invoice
-- This procedure is called by the background job when Invoice or InvoiceItem changes

CREATE OR ALTER PROCEDURE [dbo].[UpdateInvoiceTurnoverSummaryForInvoice]
    @InvoiceId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Delete existing summary record for this invoice
    DELETE FROM InvoiceTurnoverSummary WHERE InvoiceId = @InvoiceId;
    
    -- Insert/Update the turnover summary record for this invoice
    INSERT INTO InvoiceTurnoverSummary (
        InvoiceId, InvoiceNumber, CustomerId, CustomerName, CustomerGroupId, CustomerGroupName,
        CustomerIndustryId, CustomerIndustryName, InvoiceDate, InvoiceYear, InvoiceMonth,
        Currency, CurrencyRate, SumExVat, SumExVatNOK, Vat, VatRef, TotalNOK, RoundDown,
        InvoiceType, DG, TotalCostNOK, TotalDBNOK, TotalDB, InvoiceStatus, IsCompleted, CreatedAt, UpdatedAt
    )
    SELECT 
        I.Id AS InvoiceId,
        I.Number AS InvoiceNumber,
        I.Customer_Id AS CustomerId,
        ISNULL(C.Name, '') AS CustomerName,
        ISNULL(CP.Id, 0) AS CustomerGroupId,
        ISNULL(CP.Name, '') AS CustomerGroupName,
        ISNULL(C.Customer_Industry, 0) AS CustomerIndustryId,
        ISNULL(CI.Name, '') AS CustomerIndustryName,
        I.Invoice_Date AS InvoiceDate,
        YEAR(I.Invoice_Date) AS InvoiceYear,
        MONTH(I.Invoice_Date) AS InvoiceMonth,
        ISNULL(CL.Name, 'NOK') AS Currency,
        ISNULL(I.CurrencyRate, 1.0) AS CurrencyRate,
        ISNULL(I.Total_Sum, 0) AS SumExVat,
        ISNULL(I.Total_Sum, 0) * ISNULL(I.CurrencyRate, 1.0) AS SumExVatNOK,
        ((ISNULL(I.Grand_Total, 0) + ISNULL(I.Rounding_Value, 0)) * ISNULL(I.CurrencyRate, 1.0)) - (ISNULL(I.Total_Sum, 0) * ISNULL(I.CurrencyRate, 1.0)) AS Vat,
        ABS(((ISNULL(I.Grand_Total, 0) + ISNULL(I.Rounding_Value, 0)) * ISNULL(I.CurrencyRate, 1.0)) - (ISNULL(I.Total_Sum, 0) * ISNULL(I.CurrencyRate, 1.0))) AS VatRef,
        FLOOR((ISNULL(I.Grand_Total, 0) + ISNULL(I.Rounding_Value, 0)) * ISNULL(I.CurrencyRate, 1.0)) AS TotalNOK,
        ISNULL(I.Rounding_Value, 0) AS RoundDown,
        CASE WHEN I.Invoice_Ref IS NOT NULL THEN 1 ELSE 0 END AS InvoiceType, -- 1 for credit note, 0 for regular
        ISNULL(I.DG_Percentage, 0) AS DG,
        ISNULL(itemTotals.TotalCost, 0) * ISNULL(I.CurrencyRate, 1.0) AS TotalCostNOK,
        ISNULL(itemTotals.TotalDB, 0) * ISNULL(I.CurrencyRate, 1.0) AS TotalDBNOK,
        ISNULL(itemTotals.TotalDB, 0) AS TotalDB,
        COALESCE(I.Status, 'draft') AS InvoiceStatus, -- Keep string status as is
        CASE WHEN I.Status = 'completed' THEN 1 ELSE 0 END AS IsCompleted,
        GETUTCDATE() AS CreatedAt,
        GETUTCDATE() AS UpdatedAt
    FROM Invoice I
    LEFT JOIN Customer C ON I.Customer_Id = C.Id
    LEFT JOIN CustomerPriority CP ON CP.Id = C.Priority  
    LEFT JOIN CustomerIndustry CI ON CI.Id = C.Customer_Industry
    LEFT JOIN CurrencyList CL ON I.InvoiceCurrencyId = CL.Id
    LEFT JOIN (
        SELECT 
            Invoice_Id,
            SUM(ISNULL(Cost, 0)) AS TotalCost,
            SUM(ISNULL(DB, 0)) AS TotalDB
        FROM InvoiceItem 
        WHERE (Parent_Row IS NULL OR Parent_Row <= 0)
        GROUP BY Invoice_Id
    ) itemTotals ON itemTotals.Invoice_Id = I.Id
    WHERE I.Id = @InvoiceId
    AND I.Invoice_Date IS NOT NULL
    AND I.Status = 'completed';  -- Only process completed invoices
        
END
