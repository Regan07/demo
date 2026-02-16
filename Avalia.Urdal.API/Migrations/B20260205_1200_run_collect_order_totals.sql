-- Eexecute the stored procedure to collect order totals for all orders

EXEC dbo.P_CollectOrderTotals
    @OrderId = NULL,
    @DaysBackInTime = NULL;
