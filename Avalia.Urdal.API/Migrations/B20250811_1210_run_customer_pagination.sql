-- Register customer pagination related procedures to ProcedureMigrations so they can be executed once on deploy

INSERT INTO [dbo].[ProcedureMigrations] ([ProcedureName], [IsExecuted]) VALUES ('P_UpdateCustomerPaginationView.sql', 0);
