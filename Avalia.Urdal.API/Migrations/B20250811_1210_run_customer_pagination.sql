-- Register customer pagination related procedures to ProcedureMigrations so they can be executed once on deploy

INSERT INTO [dbo].[ProcedureMigrations] ([ProcedureName], [IsExecuted]) VALUES ('P_UpdateCustomerPaginationView.sql', 0);

INSERT INTO [dbo].[ProcedureMigrations] ([ProcedureName], [IsExecuted]) VALUES ('P_GetCustomerPaginationTotalCount.sql', 0);

INSERT INTO [dbo].[ProcedureMigrations] ([ProcedureName], [IsExecuted]) VALUES ('P_ReconstructCustomerPaginationViewTableScripts.sql', 0);
