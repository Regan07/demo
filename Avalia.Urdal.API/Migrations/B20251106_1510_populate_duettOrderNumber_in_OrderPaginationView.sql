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
        WHERE oir.Duett_Order_Reference IS NOT NULL
    ) oir_data ON TRY_CAST(opv.Number AS INT) = oir_data.OrderNumber AND oir_data.rn = 1;