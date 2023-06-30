ALTER PROCEDURE [dbo].[P_PaginateOrderRentalEquipment]
	-- Add the parameters for the stored procedure here
	@offset int,
	@limit int,
	@sortcolumn varchar(50),
	@order int,
	@search varchar(255),
	@orderId int,
	@rentstart_from varchar(50),
	@rentstart_till varchar(50),
	@rentend_from varchar(50),
	@rentend_till varchar(50)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	WITH Records AS(
		SELECT 
		[OrderRentalEquipment].Id,
		OrderId,
		[Order].Number As OrderNumber,
		EquipmentId,
		[OrderRentalEquipment].Number,
		SerialNumber,
		RentStart,
		RentEnd,
		Comments,
		PriceMonthly,
		PriceOneTime,
		IsPaused,
		RentalPauseAndResume.PauseResumeList,
		Model,
		[EquipmentModel].Name as ModelName,
		Barcode,
		[OrderRentalEquipment].RentalPeriod,
		[OrderRentalEquipment].SkipHolidays,
		[OrderRentalEquipment].SkipWeekends,
		[OrderRentalEquipment].IsInvoiced
		FROM [OrderRentalEquipment]
		LEFT JOIN [EquipmentModel] ON [EquipmentModel].Id = Model
		LEFT JOIN [Order] ON [Order].Id = [OrderRentalEquipment].OrderId
		LEFT JOIN (
			SELECT OrderRentalEquipmentId,  STRING_AGG(CONCAT((CONVERT(VARCHAR(10), CONVERT(DATE, PausedOn), 104)), ' - ', (CONVERT(VARCHAR(10), CONVERT(DATE, ResumedOn), 104))), '<br />') AS PauseResumeList
			FROM RentalPauseAndResume
			GROUP BY OrderRentalEquipmentId
		) AS RentalPauseAndResume ON RentalPauseAndResume.OrderRentalEquipmentId = OrderRentalEquipment.Id
		WHERE 
		(@orderId = 0 OR OrderRentalEquipment.OrderId = @orderId)
		AND ((RentStart >= CONVERT(DATETIME, @rentstart_from, 102) AND RentStart <= CONVERT(DATETIME, @rentstart_till, 102))) -- Rent start from-till filter
		AND ((IIF(RentEnd is null, GETDATE(), RentEnd) >= CONVERT(DATETIME, @rentend_from, 102) AND IIF(RentEnd is null, GETDATE(), RentEnd) <= CONVERT(DATETIME, @rentend_till, 102))) -- Rent end from-till filter
		)

		SELECT 
		Records.Id,
		Records.OrderId,
		Records.OrderNumber,
		Records.EquipmentId,
		Records.Number,
		Records.SerialNumber,
		Records.RentStart,
		Records.RentEnd,
		Records.Comments,
		Records.PriceMonthly,
		Records.PriceOneTime,
		Records.IsPaused,
		Records.PauseResumeList,
		Records.ModelName,
		Records.Barcode,
		Records.IsInvoiced,
		Records.RentalPeriod,
		Records.SkipHolidays,
		Records.SkipWeekends,
		count(Id) over() as Total
		FROM Records
		WHERE
		(
			Number LIKE '%'+@search+'%'
			OR SerialNumber LIKE '%'+@search+'%'
			OR OrderNumber LIKE '%'+@search+'%'
			OR RentStart LIKE '%'+@search+'%'
			OR RentEnd LIKE '%'+@search+'%'
			OR Comments LIKE '%'+@search+'%'
			OR PriceMonthly LIKE '%'+@search+'%'
			OR PriceOneTime LIKE '%'+@search+'%'
			OR PauseResumeList LIKE '%'+@search+'%'
			OR ModelName LIKE '%'+@search+'%'
			OR Barcode LIKE '%'+@search+'%'
			OR RentalPeriod LIKE '%'+@search+'%'
		)
		ORDER BY
		CASE WHEN @sortcolumn = 'number' AND @order = 0 THEN Number END ASC,
		CASE WHEN @sortcolumn = 'number' AND @order = 1 THEN Number END DESC,
		CASE WHEN @sortcolumn = 'ordernumber' AND @order = 0 THEN OrderNumber END ASC,
		CASE WHEN @sortcolumn = 'ordernumber' AND @order = 1 THEN OrderNumber END DESC,
		CASE WHEN @sortcolumn = 'serialnumber' AND @order = 0 THEN SerialNumber END ASC,
		CASE WHEN @sortcolumn = 'serialnumber' AND @order = 1 THEN SerialNumber END DESC,
		CASE WHEN @sortcolumn = 'rentstart' AND @order = 0 THEN RentStart END ASC,
		CASE WHEN @sortcolumn = 'rentstart' AND @order = 1 THEN RentStart END DESC,
		CASE WHEN @sortcolumn = 'rentend' AND @order = 0 THEN RentEnd END ASC,
		CASE WHEN @sortcolumn = 'rentend' AND @order = 1 THEN RentEnd END DESC,
		CASE WHEN @sortcolumn = 'comments' AND @order = 0 THEN Comments END ASC,
		CASE WHEN @sortcolumn = 'comments' AND @order = 1 THEN Comments END DESC,
		CASE WHEN @sortcolumn = 'pricemonthly' AND @order = 0 THEN PriceMonthly END ASC,
		CASE WHEN @sortcolumn = 'pricemonthly' AND @order = 1 THEN PriceMonthly END DESC,
		CASE WHEN @sortcolumn = 'priceonetime' AND @order = 0 THEN PriceOneTime END ASC,
		CASE WHEN @sortcolumn = 'priceonetime' AND @order = 1 THEN PriceOneTime END DESC,
		CASE WHEN @sortcolumn = 'modelname' AND @order = 0 THEN ModelName END ASC,
		CASE WHEN @sortcolumn = 'modelname' AND @order = 1 THEN ModelName END DESC,
		CASE WHEN @sortcolumn = 'barcode' AND @order = 0 THEN Barcode END ASC,
		CASE WHEN @sortcolumn = 'barcode' AND @order = 1 THEN Barcode END DESC,
		CASE WHEN @sortcolumn = 'rentalperiod' AND @order = 0 THEN RentalPeriod END ASC,
		CASE WHEN @sortcolumn = 'rentalperiod' AND @order = 1 THEN RentalPeriod END DESC,
		CASE WHEN @sortcolumn = 'skipholidays' AND @order = 0 THEN SkipHolidays END ASC,
		CASE WHEN @sortcolumn = 'skipholidays' AND @order = 1 THEN SkipHolidays END DESC,
		CASE WHEN @sortcolumn = 'skipweekends' AND @order = 0 THEN SkipWeekends END ASC,
		CASE WHEN @sortcolumn = 'skipweekends' AND @order = 1 THEN SkipWeekends END DESC
		offset @offset rows
		FETCH NEXT @limit rows only
	EXEC sp_recompile P_PaginateOrderRentalEquipment
	END