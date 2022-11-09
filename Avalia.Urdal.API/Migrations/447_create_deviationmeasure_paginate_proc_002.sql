USE [Urdal]
GO
/****** Object:  StoredProcedure [dbo].[P_PaginateDeviationMeasure]    Script Date: 09-11-2022 17:14:50 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[P_PaginateDeviationMeasure]
	-- Add the parameters for the stored procedure here
	@offset int,
    @limit int,
    @search varchar(255),
    @sortcolumn varchar(50),
    @order int,
	@deadlineTo varchar(50),
	@deadlineFrom varchar(50),
	@deviationId int,
	@inchargeId int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	WITH Records AS(
	SELECT 
	DeviationMeasure.Id,
	DeviationMeasure.DeviationId,
	DeviationMeasure.Title,
	DeviationMeasure.Deadline,
	DeviationMeasure.InChargeUserId,
	DeviationMeasure.Description,
	[USER].Name As InChargeUser_Name,
	[Event].Title As Deviation_Title
	From DeviationMeasure
	LEFT JOIN [USER] ON [USER].Id = DeviationMeasure.InChargeUserId
	LEFT JOIN [Event] ON [Event].Id = DeviationMeasure.DeviationId
	WHERE (@inchargeId = 0 OR @inchargeId = DeviationMeasure.InChargeUserId) -- user filter
	AND (@deviationId = 0 OR @deviationId = DeviationMeasure.DeviationId) -- deviation filter
	AND ((@deadlineFrom = '1950-01-01 00:00:00' AND  @deadlineTo = '9999-01-01 00:00:00') OR 
		(DeviationMeasure.Deadline >= CONVERT(DATETIME, @deadlineFrom, 102) AND DeviationMeasure.Deadline <= CONVERT(DATETIME, @deadlineTo, 102)))
	
	)
	Select
	Id,
	DeviationId,
	Title,
	Deadline,
	Description,
	InChargeUserId,
	InChargeUser_Name,
	Deviation_Title,
	count(Id) over() as Total
	FROM Records
	WHERE
	(
		Title LIKE '%'+@search+'%'
		OR Description LIKE '%'+@search+'%'
		OR InChargeUser_Name LIKE '%'+@search+'%'
    )
    ORDER BY
    CASE WHEN @sortcolumn = 'title' AND @order = 0 THEN Title END ASC,
    CASE WHEN @sortcolumn = 'title' AND @order = 1 THEN Title END DESC,
    CASE WHEN @sortcolumn = 'description' AND @order = 0 THEN Description END ASC,
    CASE WHEN @sortcolumn = 'description' AND @order = 1 THEN Description END DESC,
	CASE WHEN @sortcolumn = 'inchargeuser_name' AND @order = 0 THEN InChargeUser_Name END ASC,
    CASE WHEN @sortcolumn = 'inchargeuser_name' AND @order = 1 THEN InChargeUser_Name END DESC
    offset @offset rows
    FETCH NEXT @limit rows only
END