ALTER   PROCEDURE [dbo].[P_PaginateChemicalList]
	-- Add the parameters for the stored procedure here
	@offset int,
    @limit int,
    @search varchar(255),
    @sortcolumn varchar(50),
    @order int,
	@revision_from varchar(50),
    @revision_to varchar(50),
	@supplierid int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	WITH Records AS(
	SELECT 
	ChemicalList.Id,
	ChemicalList.Name,
	ChemicalList.SharePoint_Id,
	ChemicalList.SharePoint_Link,
	ChemicalList.AzureSharePath,
	ChemicalList.ActFra,
	ChemicalList.ActTil,
	ChemicalList.Location,
	ChemicalList.Note,
	ChemicalList.Risks,
	ChemicalList.SupplierId,
	ChemicalList.Risk_Ids,
	ChemicalList.Category_Ids,
	ChemicalList.Danger_Ids,
	Customer.Name As Supplier_Name,
	IIF(@supplierid = 0, 0, ChemicalList.SupplierId) as SupplierFilter
	From ChemicalList
	LEFT JOIN Customer ON ChemicalList.SupplierId = Customer.Id
	WHERE IIF(ChemicalList.ActTil is not null, ChemicalList.ActTil, CONVERT(DATETIME, '1950-01-01 00:00:00', 102))  >= CONVERT(DATETIME, @revision_from, 102) 
			AND IIF(ChemicalList.ActTil is not null, ChemicalList.ActTil, CONVERT(DATETIME, '9999-01-01 00:00:00', 102)) <= CONVERT(DATETIME, @revision_to, 102)
	)
	Select
	Id,
	Name,
	SharePoint_Id,
	SharePoint_Link,
	AzureSharePath,
	ActFra,
	ActTil,
	Location,
	Note,
	Risks,
	SupplierId,
	Risk_Ids,
	Category_Ids,
	Danger_Ids,
	Supplier_Name,
	count(Id) over() as Total
	FROM Records
	WHERE
	SupplierFilter  = @supplierid
	AND
    (
		Name LIKE '%'+@search+'%'
		OR Note LIKE '%'+@search+'%'
		OR Supplier_Name LIKE '%'+@search+'%'
		OR Location LIKE '%'+@search+'%'
    )
    ORDER BY
    CASE WHEN @sortcolumn = 'name' AND @order = 0 THEN Name END ASC,
    CASE WHEN @sortcolumn = 'name' AND @order = 1 THEN Name END DESC,
    CASE WHEN @sortcolumn = 'note' AND @order = 0 THEN Note END ASC,
    CASE WHEN @sortcolumn = 'note' AND @order = 1 THEN Note END DESC,
    CASE WHEN @sortcolumn = 'location' AND @order = 0 THEN Location END ASC,
    CASE WHEN @sortcolumn = 'location' AND @order = 1 THEN Location END DESC,
	CASE WHEN @sortcolumn = 'supplier_name' AND @order = 0 THEN Supplier_Name END ASC,
    CASE WHEN @sortcolumn = 'supplier_name' AND @order = 1 THEN Supplier_Name END DESC,
	CASE WHEN @sortcolumn = 'acttil' AND @order = 0 THEN ActTil END ASC,
    CASE WHEN @sortcolumn = 'acttil' AND @order = 1 THEN ActTil END DESC,
	CASE WHEN @sortcolumn = 'actfra' AND @order = 0 THEN ActFra END ASC,
    CASE WHEN @sortcolumn = 'actfra' AND @order = 1 THEN ActFra END DESC
END