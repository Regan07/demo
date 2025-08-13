INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_UpdateOrderPaginationView.sql' ,0);


INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_PaginateOrders.sql' ,0);


INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_GetOrderPaginationTotalCount.sql' ,0);

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_PaginateOrdersForPWA.sql' ,0);

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_GetOrderPaginationTotalCountForPWA.sql' ,0);

-- offer module procedures

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_UpdateOfferPaginationView.sql' ,0);

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_PaginateOffers.sql' ,0);

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_GetOfferPaginationTotalCount.sql' ,0);

--  search product procedures

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_SearchForProductBySupplier.sql' ,0);

-- INSERT INTO [dbo].[ProcedureMigrations]
--            ([ProcedureName] ,[IsExecuted]) VALUES ('P_ReconstructOrderPaginationViewTableScripts.sql' ,0);


-- INSERT INTO [dbo].[ProcedureMigrations]
--            ([ProcedureName] ,[IsExecuted]) VALUES ('P_ReconstructOfferPaginationViewTableScripts.sql' ,0);