CREATE OR ALTER PROCEDURE [dbo].[P_PaginateBookings]  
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
    WITH Records AS  
    (  
        select [Booking].*
            , [Records].CustomersCount
            , [Records].CustomersAcceptedCount
            , IIF([Records].CustomersCount > 0, CAST(CAST([Records].CustomersAcceptedCount AS float) / CAST([Records].CustomersCount AS float) * 100.00 AS float), null) AS 'CustomersAcceptedPercentage'
        from (
            select [Booking].Id
	            , COUNT([CustomerBooking].Id) AS 'CustomersCount'
	            , SUM(CASE WHEN [CustomerBooking].Accepted = 1 THEN 1 ELSE 0 END) AS 'CustomersAcceptedCount'
            from [Booking]
            left join [CustomerBooking] ON [CustomerBooking].MainBookingId = [Booking].Id
            group by [Booking].Id
        ) AS [Records]
        inner join [Booking] ON [Booking].Id = [Records].Id
    )  
    SELECT 
		*,
        count(Records.Id) over() as Total
    FROM Records  
	-- ADD WHERE CLAUSE IF NEEDED
    ORDER BY  
    CASE WHEN @sortcolumn = 'id' AND @order = 0 THEN Id END ASC,  
    CASE WHEN @sortcolumn = 'id' AND @order = 1 THEN Id END DESC,  
    CASE WHEN @sortcolumn = 'name' AND @order = 0 THEN Name END ASC,  
    CASE WHEN @sortcolumn = 'name' AND @order = 1 THEN Name END DESC,  
    CASE WHEN @sortcolumn = 'bookingstatus' AND @order = 0 THEN BookingStatus END ASC,  
    CASE WHEN @sortcolumn = 'bookingstatus' AND @order = 1 THEN BookingStatus END DESC,  
    CASE WHEN @sortcolumn = 'bookingstart' AND @order = 0 THEN BookingStart END ASC,  
    CASE WHEN @sortcolumn = 'bookingstart' AND @order = 1 THEN BookingStart END DESC,  
    CASE WHEN @sortcolumn = 'bookingend' AND @order = 0 THEN BookingEnd END ASC,  
    CASE WHEN @sortcolumn = 'bookingend' AND @order = 1 THEN BookingEnd END DESC,  
    CASE WHEN @sortcolumn = 'allowbookinguntil' AND @order = 0 THEN AllowBookingUntil END ASC,  
    CASE WHEN @sortcolumn = 'allowbookinguntil' AND @order = 1 THEN AllowBookingUntil END DESC,  
    CASE WHEN @sortcolumn = 'generatedordertype' AND @order = 0 THEN GeneratedOrderType END ASC,  
    CASE WHEN @sortcolumn = 'generatedordertype' AND @order = 1 THEN GeneratedOrderType END DESC,  
	CASE WHEN @sortcolumn = 'zipstart' AND @order = 0 THEN ZipStart END ASC,  
    CASE WHEN @sortcolumn = 'zipstart' AND @order = 1 THEN ZipStart END DESC,  
	CASE WHEN @sortcolumn = 'zipend' AND @order = 0 THEN ZipEnd END ASC,  
    CASE WHEN @sortcolumn = 'zipend' AND @order = 1 THEN ZipEnd END DESC,  
	CASE WHEN @sortcolumn = 'assigneesqty' AND @order = 0 THEN AssigneesQty END ASC,  
    CASE WHEN @sortcolumn = 'assigneesqty' AND @order = 1 THEN AssigneesQty END DESC,
	CASE WHEN @sortcolumn = 'recordqty' AND @order = 0 THEN RecordQty END ASC,  
    CASE WHEN @sortcolumn = 'recordqty' AND @order = 1 THEN RecordQty END DESC,
	CASE WHEN @sortcolumn = 'notificationtime' AND @order = 0 THEN NotificationTime END ASC,  
    CASE WHEN @sortcolumn = 'notificationtime' AND @order = 1 THEN NotificationTime END DESC,
    CASE WHEN @sortcolumn = 'customersacceptedcount' AND @order = 0 THEN CustomersAcceptedCount END ASC,  
    CASE WHEN @sortcolumn = 'customersacceptedcount' AND @order = 1 THEN CustomersAcceptedCount END DESC,
    CASE WHEN @sortcolumn = 'customersacceptedpercentage' AND @order = 0 THEN CustomersAcceptedPercentage END ASC,  
    CASE WHEN @sortcolumn = 'customersacceptedpercentage' AND @order = 1 THEN CustomersAcceptedPercentage END DESC
    offset @offset rows  
    FETCH NEXT @limit rows only  

	
EXEC sp_recompile P_PaginateBookings
END