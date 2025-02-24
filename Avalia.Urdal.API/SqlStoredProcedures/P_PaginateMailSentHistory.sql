CREATE OR ALTER     PROCEDURE [dbo].[P_PaginateMailSentHistory]  
    -- Add the parameters for the stored procedure here  
    @offset int,  
    @limit int,  
    @search varchar(255),  
    @sortcolumn varchar(50),  
    @order int,
	@moduleIds varchar(max),
	@status varchar(max),
    @senton_from DATETIME,
    @senton_to DATETIME
AS  
BEGIN  
    -- SET NOCOUNT ON added to prevent extra result sets from  
    -- interfering with SELECT statements.  
    SET NOCOUNT ON;  
	WITH Records AS
    (SELECT  
        [MailSentHistory].Id,
        [MailSentHistory].[ModuleId],
        [MailSentHistory].[RecordId],
        [MailSentHistory].[FromAddress],
        [MailSentHistory].[To],
        [MailSentHistory].[Cc],
        [MailSentHistory].[Bcc],
        [MailSentHistory].[Subject],
        -- [MailSentHistory].[Body],
        [MailSentHistory].[SentOn],
        [MailSentHistory].[SentBy],
        [MailSentHistory].[TemplateId],
        [MailSentHistory].[MailId],
        [MailSentHistory].[MailStatus],
        [MailSentHistory].[ScheduledAt],
        [MailSentHistory].[MailSent],
        [MailSentHistory].[Smtp2GoMessage],
        [MailSentHistory].[MailStatusUpdatedAt]
        FROM [MailSentHistory])
	
	SELECT  *,
		count(Id) over() as Total
		From 
		Records
	WHERE
		( 
			[To] LIKE '%'+@search+'%'
			OR [Cc] LIKE '%'+@search+'%'
			OR [Bcc] LIKE '%'+@search+'%'
			OR [Subject] LIKE '%'+@search+'%'
			)
		AND (@senton_from IS NULL OR SentOn >= @senton_from)
        AND (@senton_to IS NULL OR SentOn <= @senton_to)
		AND (@moduleIds = '' OR ([ModuleId] IN (SELECT value FROM OPENJSON(@moduleIds))))
		AND (@status = '' OR ([MailStatus] IN (SELECT value FROM OPENJSON(@status))))
		ORDER BY  
		CASE WHEN @sortcolumn = 'id' AND @order = 0 THEN SentOn END ASC,  
		CASE WHEN @sortcolumn = 'id' AND @order = 1 THEN SentOn END DESC,  
		CASE WHEN @sortcolumn = 'senton' AND @order = 0 THEN SentOn END ASC,  
		CASE WHEN @sortcolumn = 'senton' AND @order = 1 THEN SentOn END DESC,
		CASE WHEN @sortcolumn = 'completion_type' AND @order = 0 THEN MailStatus END ASC,  
		CASE WHEN @sortcolumn = 'completion_type' AND @order = 1 THEN MailStatus END DESC,
		CASE WHEN @sortcolumn = 'subject' AND @order = 0 THEN Subject END ASC,  
		CASE WHEN @sortcolumn = 'subject' AND @order = 1 THEN Subject END DESC
		offset @offset rows  
		FETCH NEXT @limit rows only

		EXEC sp_recompile P_PaginateMailSentHistory
END