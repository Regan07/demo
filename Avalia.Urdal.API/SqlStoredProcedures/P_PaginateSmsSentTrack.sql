CREATE OR ALTER   PROCEDURE [dbo].[P_PaginateSmsSentTrack]  
    -- Add the parameters for the stored procedure here  
    @offset int,  
    @limit int,  
    @search varchar(255),  
    @sortcolumn varchar(50),  
    @order int,
	@moduleIds varchar(max),
    @senton_from DATETIME,
    @senton_to DATETIME
AS  
BEGIN  
    -- SET NOCOUNT ON added to prevent extra result sets from  
    -- interfering with SELECT statements.  
    SET NOCOUNT ON;  
	WITH Records AS
    (SELECT  
        [SmsSentTrack].Id,
        [SmsSentTrack].[ModuleId],
        [SmsSentTrack].[RecordId],
        [SmsSentTrack].[SentBy],
        [SmsSentTrack].[DateOn],
        [SmsSentTrack].[To],
        -- [SmsSentTrack].[SmsModel],
        -- [SmsSentTrack].[Body],
        [SmsSentTrack].[Status],
        [SmsSentTrack].[DateSent],
        [SmsSentTrack].[MessageId],
        [SmsSentTrack].[ScheduledAt],
		count([SmsSentTrack].Id) over() as Total
        FROM [SmsSentTrack])
	
	SELECT  *  
		From 
		Records
	WHERE
		(@senton_from IS NULL OR DateSent >= @senton_from)
        AND (@senton_to IS NULL OR DateSent <= @senton_to)
        AND (@moduleIds = '' OR ([ModuleId] IN (SELECT value FROM OPENJSON(@moduleIds))))
		ORDER BY  
		CASE WHEN @sortcolumn = 'id' AND @order = 0 THEN DateSent END ASC,  
		CASE WHEN @sortcolumn = 'id' AND @order = 1 THEN DateSent END DESC,  
		CASE WHEN @sortcolumn = 'senton' AND @order = 0 THEN DateSent END ASC,  
		CASE WHEN @sortcolumn = 'senton' AND @order = 1 THEN DateSent END DESC
		offset @offset rows  
		FETCH NEXT @limit rows only
END