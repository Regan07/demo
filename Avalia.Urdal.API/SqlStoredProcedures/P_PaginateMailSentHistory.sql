CREATE OR ALTER   PROCEDURE [dbo].[P_PaginateMailSentHistory]  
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
        [MailSentHistory].[MailStatusUpdatedAt],
		count([MailSentHistory].Id) over() as Total
        FROM [MailSentHistory])
	
	SELECT  *  
		From 
		Records
	WHERE
		(@senton_from IS NULL OR SentOn >= @senton_from)
        AND (@senton_to IS NULL OR SentOn <= @senton_to)
		AND (@moduleIds = '' OR ([ModuleId] IN (SELECT value FROM OPENJSON(@moduleIds))))
		ORDER BY  
		CASE WHEN @sortcolumn = 'id' AND @order = 0 THEN SentOn END ASC,  
		CASE WHEN @sortcolumn = 'id' AND @order = 1 THEN SentOn END DESC,  
		CASE WHEN @sortcolumn = 'senton' AND @order = 0 THEN SentOn END ASC,  
		CASE WHEN @sortcolumn = 'senton' AND @order = 1 THEN SentOn END DESC
		offset @offset rows  
		FETCH NEXT @limit rows only
END