-- Primary filter indexes
CREATE INDEX IX_ProductPaginationView_IsActive ON ProductPaginationView (IsActive);
CREATE INDEX IX_ProductPaginationView_Group_Id ON ProductPaginationView (Group_Id);
CREATE INDEX IX_ProductPaginationView_Supplier_Id ON ProductPaginationView (Supplier_Id);
CREATE INDEX IX_ProductPaginationView_IsPackage ON ProductPaginationView (IsPackage);

-- Composite index for search columns
CREATE INDEX IX_ProductPaginationView_Search ON ProductPaginationView (
    Number, [Name], ProductGroupName, ProductGroupNumber, 
    CostPrice, SalesPrice, GrosMargin, Barcode, 
    SupplierArticleNumber, AlternativeProductNumber_1, AlternativeProductNumber_2
);
