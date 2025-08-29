UPDATE PPV
SET PPV.SupplierName = C.Name
FROM ProductPaginationView PPV
OUTER APPLY (
    SELECT TOP (1) ps1.SupplierId
    FROM ProductSupplier ps1
    WHERE ps1.ProductId = PPV.ProductId
    ORDER BY ps1.IsMain DESC
) AS MainPS
LEFT JOIN Customer C ON C.Id = MainPS.SupplierId
WHERE ISNULL(PPV.SupplierName, '') != ISNULL(C.Name, '');