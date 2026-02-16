UPDATE OP
SET OP.NewSupplierInvoicesCount = ISNULL(SIC.NewSupplierInvoicesCount, 0)
FROM OrderPaginationView OP
LEFT JOIN (
    SELECT 
        OrderId,
        COUNT(*) AS NewSupplierInvoicesCount
    FROM TripletexSupplierInvoice
    WHERE IsImported = 0
      AND (IsDeleted IS NULL OR IsDeleted = 0)
      AND OrderId > 0
    GROUP BY OrderId
) SIC
    ON SIC.OrderId = OP.OrderId;