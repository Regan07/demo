ALTER PROCEDURE [dbo].[P_GetTotalHoursBetweenDates]
	-- Add the parameters for the stored procedure here
	@fromdate varchar(50),  
    @tilldate varchar(50),
	@employees varchar(MAX)  
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	SELECT ISNULL(SUM(Hour.Amount - Hour.Break_Hr), 0) as Total

	FROM Hour
	 WHERE  
	  (Hour.User_Id IN (SELECT * FROM [dbo].SplitString(@employees, ','))) 
	  AND
        (Hour.Start_Date >= CONVERT(DATETIME, @fromdate, 102)  
        AND Hour.End_Date <= CONVERT(DATETIME, @tilldate, 102))  
END