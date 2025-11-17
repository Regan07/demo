-- Queue canonical Warehouse Order pagination stored procedures for execution
-- Safeguarded to avoid duplicate entries if re-run
INSERT INTO [dbo].[ProcedureMigrations] ([ProcedureName], [IsExecuted])
VALUES ('P_PaginateWarehouseOrders.sql', 0);

INSERT INTO [dbo].[ProcedureMigrations] ([ProcedureName], [IsExecuted])
VALUES ('P_GetWarehouseOrdersPaginationTotalCount.sql', 0);
