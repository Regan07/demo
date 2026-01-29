UPDATE OrderPaginationView
SET 
    Uninvoiced_Total_Ex_Vat = (
        SELECT SUM(ISNULL(Sum_Ex_Vat, 0)) 
        FROM [OrderOverview] 
        WHERE Order_Id = OrderPaginationView.OrderId 
            AND ([OrderOverview].Invoice_Id is null OR [OrderOverview].Invoice_Id = 0)
            AND (([OrderOverview].Is_Excluded is null OR [OrderOverview].Is_Excluded = 0) 
            AND ([OrderOverview].Is_Excluded_From_Invoice is null OR [OrderOverview].Is_Excluded_From_Invoice = 0))
            AND ([OrderOverview].IsInformation IS NULL OR [OrderOverview].IsInformation = 0)
            AND ([OrderOverview].Parent_Row is null OR [OrderOverview].Parent_Row = 0) 
            AND ([OrderOverview].PackageId is null OR [OrderOverview].PackageId = 0) 
            AND ([OrderOverview].MainPackageId is null OR [OrderOverview].MainPackageId = 0)
    ),
    Uninvoiced_Total_Incl_Vat = (
        SELECT SUM(ISNULL(Price, 0)) 
        FROM [OrderOverview] 
        WHERE Order_Id = OrderPaginationView.OrderId
            AND ([OrderOverview].Invoice_Id is null OR [OrderOverview].Invoice_Id = 0)
            AND (([OrderOverview].Is_Excluded is null OR [OrderOverview].Is_Excluded = 0) 
            AND ([OrderOverview].Is_Excluded_From_Invoice is null OR [OrderOverview].Is_Excluded_From_Invoice = 0))
            AND ([OrderOverview].IsInformation IS NULL OR [OrderOverview].IsInformation = 0)
            AND ([OrderOverview].Parent_Row is null OR [OrderOverview].Parent_Row = 0) 
            AND ([OrderOverview].PackageId is null OR [OrderOverview].PackageId = 0) 
            AND ([OrderOverview].MainPackageId is null OR [OrderOverview].MainPackageId = 0)
    );
