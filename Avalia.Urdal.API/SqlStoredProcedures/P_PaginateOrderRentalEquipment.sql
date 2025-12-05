CREATE OR ALTER PROCEDURE [dbo].[P_PaginateOrderRentalEquipment]
	-- Add the parameters for the stored procedure here
	@offset int,
	@limit int,
	@sortcolumn varchar(50),
	@order int,
	@search varchar(255),
	@orderId int,
	@rentstart_from datetime,
	@rentstart_till datetime,
	@rentend_from datetime,
	@rentend_till datetime,
	@rentalinvoicetype varchar(MAX) = NULL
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
		[OrderRentalEquipment].IsInvoiced,
		[Order].RentalInvoiceType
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
			AND (@rentstart_from IS NULL OR RentStart >= @rentstart_from)
			AND (@rentstart_till IS NULL OR RentStart <= @rentstart_till)
			AND (@rentend_from IS NULL OR (IIF(RentEnd is null, GETDATE(), RentEnd)) >= @rentend_from)
			AND (@rentend_till IS NULL OR (IIF(RentEnd is null, GETDATE(), RentEnd)) <= @rentend_till)
			AND (@rentalinvoicetype IS NULL OR [Order].RentalInvoiceType = @rentalinvoicetype)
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
		Records.RentalInvoiceType,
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
		CASE WHEN @sortcolumn = 'skipweekends' AND @order = 1 THEN SkipWeekends END DESC,
		CASE WHEN @sortcolumn = 'rentalinvoicetype' AND @order = 0 THEN RentalInvoiceType END ASC,
		CASE WHEN @sortcolumn = 'rentalinvoicetype' AND @order = 1 THEN RentalInvoiceType END DESC
		offset @offset rows
		FETCH NEXT @limit rows only
	EXEC sp_recompile P_PaginateOrderRentalEquipment
	END