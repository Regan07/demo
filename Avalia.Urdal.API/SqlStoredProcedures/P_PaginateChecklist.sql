CREATE OR ALTER PROCEDURE [dbo].[P_PaginateChecklist]
	-- Add the parameters for the stored procedure here
	@offset int,
    @limit int,
    @search varchar(255),
    @sortcolumn varchar(50),
    @order int,
	@status varchar(255),
	@moduleIds varchar(255)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	WITH Records AS(
	SELECT 
	CheckList.Id,
	CheckList.Name,
	CheckList.Module,
	CheckList.Created_By,
	CheckList.Created_On,
	CheckList.Updated_By,
	CheckList.Updated_On,
	CheckList.Status,
	CheckList.IsBlikraComponent,
	CheckList.Form_Id,
	CheckList.PdfTemplatePath,
	CheckList.IsMachineServiceChecklist,
	CheckList.IncludeFillAndDrain,
	CheckList.ChecklistDefaultId,
	CheckList.ChecklistDefaultIds,
	CheckList.UpdateOrderOverview,
	CheckList.MustCompleteToCloseOrderAndEnterHours,
	UpdatedBy.Name As Updated_By_Name,
	CreatedBy.Name As Created_By_Name,
	IIF(ChecklistComment.Id is not null, 1, 0) as HasComments
	From CheckList
		LEFT JOIN [USER] AS UpdatedBy ON UpdatedBy.Id = CheckList.Updated_By
		LEFT JOIN [USER] AS CreatedBy ON CreatedBy.Id = CheckList.Created_By
		LEFT JOIN [ChecklistComment] ON [ChecklistComment].ChecklistId = CheckList.Id
	)
	Select
	Id,
	Name,
	Module,
	Created_By,
	Created_On,
	Updated_By,
	Updated_On,
	Status,
	IsBlikraComponent,
	Form_Id,
	PdfTemplatePath,
	IsMachineServiceChecklist,
	IncludeFillAndDrain,
	ChecklistDefaultId,
	ChecklistDefaultIds,
	UpdateOrderOverview,
	MustCompleteToCloseOrderAndEnterHours,
	Updated_By_Name,
	Created_By_Name,
	HasComments,
	count(Id) over() as Total
	FROM Records
	WHERE
	(
		Name LIKE '%'+@search+'%'
		OR Module LIKE '%'+@search+'%'
    )
	AND (@moduleIds = '' OR (Records.Module IN (SELECT value FROM OPENJSON(@moduleIds))))
	AND (@status = '' OR (Records.Status IN (SELECT value FROM OPENJSON(@status))))

    ORDER BY
    CASE WHEN @sortcolumn = 'name' AND @order = 0 THEN Name END ASC,
    CASE WHEN @sortcolumn = 'name' AND @order = 1 THEN Name END DESC,
    CASE WHEN @sortcolumn = 'module' AND @order = 0 THEN Module END ASC,
    CASE WHEN @sortcolumn = 'module' AND @order = 1 THEN Module END DESC,
    CASE WHEN @sortcolumn = 'created_by_name' AND @order = 0 THEN Created_By_Name END ASC,
    CASE WHEN @sortcolumn = 'created_by_name' AND @order = 1 THEN Created_By_Name END DESC,
	CASE WHEN @sortcolumn = 'updated_by_name' AND @order = 0 THEN Updated_By_Name END ASC,
    CASE WHEN @sortcolumn = 'updated_by_name' AND @order = 1 THEN Updated_By_Name END DESC,
	CASE WHEN @sortcolumn = 'created_on' AND @order = 0 THEN Created_On END ASC,
    CASE WHEN @sortcolumn = 'created_on' AND @order = 1 THEN Created_On END DESC,
	CASE WHEN @sortcolumn = 'updated_by' AND @order = 0 THEN Updated_By END ASC,
    CASE WHEN @sortcolumn = 'updated_by' AND @order = 1 THEN Updated_By END DESC,
	CASE WHEN @sortcolumn = 'updated_on' AND @order = 0 THEN Updated_On END ASC,
    CASE WHEN @sortcolumn = 'updated_on' AND @order = 1 THEN Updated_On END DESC,
	CASE WHEN @sortcolumn = 'status' AND @order = 0 THEN Status END ASC,
    CASE WHEN @sortcolumn = 'status' AND @order = 1 THEN Status END DESC,
	CASE WHEN @sortcolumn = 'ismachineservicechecklist' AND @order = 0 THEN IsMachineServiceChecklist END ASC,
    CASE WHEN @sortcolumn = 'ismachineservicechecklist' AND @order = 1 THEN IsMachineServiceChecklist END DESC,
	CASE WHEN @sortcolumn = 'isblikracomponent' AND @order = 0 THEN IsBlikraComponent END ASC,
    CASE WHEN @sortcolumn = 'isblikracomponent' AND @order = 1 THEN IsBlikraComponent END DESC,
	CASE WHEN @sortcolumn = 'includefillanddrain' AND @order = 0 THEN IncludeFillAndDrain END ASC,
    CASE WHEN @sortcolumn = 'includefillanddrain' AND @order = 1 THEN IncludeFillAndDrain END DESC

    offset @offset rows
    FETCH NEXT @limit rows only
END