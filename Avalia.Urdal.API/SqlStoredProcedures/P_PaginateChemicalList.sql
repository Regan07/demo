CREATE OR ALTER     PROCEDURE [dbo].[P_PaginateChemicalList]
	-- Add the parameters for the stored procedure here
	@offset int,
    @limit int,
    @search varchar(255),
    @sortcolumn varchar(50),
    @order int,
	@revision_from varchar(50),
    @revision_to varchar(50),
	@supplierid int,
	@substitutionStateFilter varchar(50),
	@riskIds varchar(max),
	@dangerIds varchar(max),
	@categoryIds varchar(max)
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
	ChemicalList.SupplierId,
	ChemicalList.Risk_Ids,
	ChemicalList.SubstitutionState,
	ChemicalList.SubstitutionComment,
	ChemicalList.Category_Ids,
	ChemicalList.Danger_Ids,
	Customer.Name As Supplier_Name
	From ChemicalList
	LEFT JOIN Customer ON ChemicalList.SupplierId = Customer.Id
	WHERE 
	(@supplierid = 0 OR @supplierid = ChemicalList.SupplierId) -- supplier filter
	AND (@substitutionStateFilter = '' OR ChemicalList.SubstitutionState = @substitutionStateFilter)
	AND (@riskIds = '' OR ((SELECT COUNT(*) FROM (SELECT value FROM OPENJSON(@riskIds) 
								INTERSECT 
								SELECT value FROM OPENJSON([ChemicalList].Risk_Ids)) AS common_values) > 0)) -- risk filter
	AND (@dangerIds = '' OR ((SELECT COUNT(*) FROM (SELECT value FROM OPENJSON(@dangerIds) 
								INTERSECT 
								SELECT value FROM OPENJSON([ChemicalList].Danger_Ids)) AS common_values) > 0)) -- danger filter
	AND (@categoryIds = '' OR ((SELECT COUNT(*) FROM (SELECT value FROM OPENJSON(@categoryIds) 
								INTERSECT 
								SELECT value FROM OPENJSON([ChemicalList].Category_Ids)) AS common_values) > 0)) -- category filter
	 AND IIF(ChemicalList.ActTil is not null, ChemicalList.ActTil, CONVERT(DATETIME, '1950-01-01 00:00:00', 102))  >= CONVERT(DATETIME, @revision_from, 102) 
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
	SupplierId,
	Risk_Ids,
	Category_Ids,
	SubstitutionState,
	SubstitutionComment,
	Danger_Ids,
	Supplier_Name,
	count(Id) over() as Total
	FROM Records
	WHERE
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
	CASE WHEN @sortcolumn = 'substitutionstate' AND @order = 0 THEN SubstitutionState END ASC,
    CASE WHEN @sortcolumn = 'substitutionstate' AND @order = 1 THEN SubstitutionState END DESC,
	CASE WHEN @sortcolumn = 'actfra' AND @order = 0 THEN ActFra END ASC,
    CASE WHEN @sortcolumn = 'actfra' AND @order = 1 THEN ActFra END DESC
	offset @offset rows  
	FETCH NEXT @limit rows only

EXEC sp_recompile P_PaginateChemicalList
END