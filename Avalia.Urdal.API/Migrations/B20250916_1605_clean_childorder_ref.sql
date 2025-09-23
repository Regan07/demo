UPDATE o
SET o.ChildOrderId = NULL
FROM Offer o
WHERE o.ChildOrderId > 0
  AND NOT EXISTS (
        SELECT 1
        FROM [Order] ord
        WHERE ord.Id = o.ChildOrderId
  );


UPDATE o
SET o.ChildOrderId = NULL
FROM OfferPaginationView o
WHERE o.ChildOrderId > 0
  AND NOT EXISTS (
        SELECT 1
        FROM [Order] ord
        WHERE ord.Id = o.ChildOrderId
  );

-- Clear Child_OrderNumber when ChildOrderId is NULL
UPDATE OfferPaginationView
SET Child_OrderNumber = NULL
WHERE ChildOrderId IS NULL
  AND Child_OrderNumber IS NOT NULL;


