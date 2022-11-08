CREATE OR ALTER PROCEDURE [dbo].[P_PaginateChemicalList]
	-- Add the parameters for the stored procedure here
	@offset int,
    @limit int,
    @search varchar(255),
    @sortcolumn varchar(50),
    @order int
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
	ChemicalList.SupplierId
	From ChemicalList
	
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
	count(Id) over() as Total
	FROM Records
	WHERE
    (
		Name LIKE '%'+@search+'%'
		OR Note LIKE '%'+@search+'%'
		OR Location LIKE '%'+@search+'%'
    )
    ORDER BY
    CASE WHEN @sortcolumn = 'name' AND @order = 0 THEN Name END ASC,
    CASE WHEN @sortcolumn = 'name' AND @order = 1 THEN Name END DESC,
    CASE WHEN @sortcolumn = 'note' AND @order = 0 THEN Note END ASC,
    CASE WHEN @sortcolumn = 'note' AND @order = 1 THEN Note END DESC,
    CASE WHEN @sortcolumn = 'location' AND @order = 0 THEN Location END ASC,
    CASE WHEN @sortcolumn = 'location' AND @order = 1 THEN Location END DESC
    offset @offset rows
    FETCH NEXT @limit rows only
END