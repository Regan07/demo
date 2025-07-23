CREATE OR ALTER PROCEDURE [dbo].[P_PaginateExpertise]
	-- Add the parameters for the stored procedure here
	@offset int,
    @limit int,
    @search varchar(255),
    @sortcolumn varchar(50),
    @order int,
	@expiresTo varchar(50),
	@expiresFrom varchar(50),
	@userId int,
	@typeId int,
	@progressId int,
	@subtypeId int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	WITH Records AS(
	SELECT 
	Expertise.*,
	[USER].Name As User_Name,
	ET.Name As Type_Name,
	EP.Name As Progress_Name,
	ES.Name AS Subtype_Name
	From Expertise
	LEFT JOIN [USER] ON [USER].Id = Expertise.UserId
	LEFT JOIN ExpertiseType AS ET ON ET.Id = Expertise.ExpertiseType
	LEFT JOIN ExpertiseProgress AS EP ON EP.Id = Expertise.ProgressId
	LEFT JOIN ExpertiseSubtype AS ES ON ES.Id = Expertise.SubtypeId
	WHERE (@userId = 0 OR @userId = Expertise.UserId) -- user filter
	AND (@typeId = 0 OR @typeId = Expertise.ExpertiseType) -- type filter
	AND (@progressId = 0 OR @progressId = Expertise.ProgressId) -- progress filter
	AND (@subtypeId = 0 OR @subtypeId = Expertise.SubtypeId) -- subtype filter
	AND ((@expiresFrom = '1950-01-01 00:00:00' AND  @expiresTo = '9999-01-01 00:00:00') OR 
		(Expires >= CONVERT(DATETIME, @expiresFrom, 102) AND Expires <= CONVERT(DATETIME, @expiresTo, 102)))
	)
	Select
	*,
	count(Id) over() as Total
	FROM Records
	WHERE
	(
		Description LIKE '%'+@search+'%'
		OR Title LIKE '%'+@search+'%'
		OR Type_Name LIKE '%'+@search+'%'
		OR User_Name LIKE '%'+@search+'%'
    )
    ORDER BY
    CASE WHEN @sortcolumn = 'title' AND @order = 0 THEN Title END ASC,
    CASE WHEN @sortcolumn = 'title' AND @order = 1 THEN Title END DESC,
    CASE WHEN @sortcolumn = 'description' AND @order = 0 THEN Description END ASC,
    CASE WHEN @sortcolumn = 'description' AND @order = 1 THEN Description END DESC,
	CASE WHEN @sortcolumn = 'achieved' AND @order = 0 THEN Achieved END ASC,
    CASE WHEN @sortcolumn = 'achieved' AND @order = 1 THEN Achieved END DESC,
	CASE WHEN @sortcolumn = 'expires' AND @order = 0 THEN Expires END ASC,
    CASE WHEN @sortcolumn = 'expires' AND @order = 1 THEN Expires END DESC,
	CASE WHEN @sortcolumn = 'notification' AND @order = 0 THEN [Notification] END ASC,
    CASE WHEN @sortcolumn = 'notification' AND @order = 1 THEN [Notification] END DESC,
	CASE WHEN @sortcolumn = 'hournr' AND @order = 0 THEN HourNr END ASC,
    CASE WHEN @sortcolumn = 'hournr' AND @order = 1 THEN HourNr END DESC,
    CASE WHEN @sortcolumn = 'type_name' AND @order = 0 THEN Type_Name END ASC,
    CASE WHEN @sortcolumn = 'type_name' AND @order = 1 THEN Type_Name END DESC,
	CASE WHEN @sortcolumn = 'progress_name' AND @order = 0 THEN Progress_Name END ASC,
    CASE WHEN @sortcolumn = 'progress_name' AND @order = 1 THEN Progress_Name END DESC,
	CASE WHEN @sortcolumn = 'user_name' AND @order = 0 THEN User_Name END ASC,
    CASE WHEN @sortcolumn = 'user_name' AND @order = 1 THEN User_Name END DESC
    offset @offset rows
    FETCH NEXT @limit rows only

	EXEC sp_recompile P_PaginateExpertise
END