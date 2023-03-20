ALTER PROCEDURE [dbo].[P_PaginateOrderRentalEquipment]
	-- Add the parameters for the stored procedure here
	@offset int,
	@limit int,
	@sortcolumn varchar(50),
	@order int,
	@search varchar(255),
	@orderId int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	WITH Records AS(
		SELECT 
		[OrderRentalEquipment].Id,
		OrderId,
		EquipmentId,
		[OrderRentalEquipment].Number,
		SerialNumber,
		RentStart,
		RentEnd,
		Comments,
		PriceMonthly,
		PriceOneTime,
		IsPaused,
		(select TOP(1) RentalPauseAndResume.PausedOn from RentalPauseAndResume where RentalPauseAndResume.OrderRentalEquipmentId = OrderRentalEquipment.Id AND RentalPauseAndResume.PausedOn is not null order by RentalPauseAndResume.PausedOn desc) PausedOn,
		(select TOP(1) RentalPauseAndResume.PausedBy from RentalPauseAndResume where RentalPauseAndResume.OrderRentalEquipmentId = OrderRentalEquipment.Id AND RentalPauseAndResume.PausedOn is not null order by RentalPauseAndResume.PausedOn desc) PausedBy,
		(select TOP(1) RentalPauseAndResume.ResumedOn from RentalPauseAndResume where RentalPauseAndResume.OrderRentalEquipmentId = OrderRentalEquipment.Id AND RentalPauseAndResume.ResumedOn is not null order by RentalPauseAndResume.ResumedOn desc) ResumedOn,
		(select TOP(1) RentalPauseAndResume.ResumedBy from RentalPauseAndResume where RentalPauseAndResume.OrderRentalEquipmentId = OrderRentalEquipment.Id AND RentalPauseAndResume.ResumedOn is not null order by RentalPauseAndResume.ResumedOn desc) ResumedBy,
		Model,
		[EquipmentModel].Name as ModelName,
		Barcode
		FROM [OrderRentalEquipment]
		LEFT JOIN [EquipmentModel] ON [EquipmentModel].Id = Model
		where OrderRentalEquipment.OrderId = @orderId)

		SELECT 
		Records.Id,
		Records.OrderId,
		Records.EquipmentId,
		Records.Number,
		Records.SerialNumber,
		Records.RentStart,
		Records.RentEnd,
		Records.Comments,
		Records.PriceMonthly,
		Records.PriceOneTime,
		Records.IsPaused,
		Records.PausedOn,
		Records.PausedBy,
		Records.ResumedOn,
		Records.ResumedBy,
		Records.ModelName,
		Records.Barcode,
		count(Id) over() as Total
		FROM Records
		WHERE
		(
			Number LIKE '%'+@search+'%'
			OR SerialNumber LIKE '%'+@search+'%'
			OR RentStart LIKE '%'+@search+'%'
			OR RentEnd LIKE '%'+@search+'%'
			OR Comments LIKE '%'+@search+'%'
			OR PriceMonthly LIKE '%'+@search+'%'
			OR PriceOneTime LIKE '%'+@search+'%'
			OR PausedOn LIKE '%'+@search+'%'
			OR ModelName LIKE '%'+@search+'%'
			OR Barcode LIKE '%'+@search+'%'
		)
		ORDER BY
		CASE WHEN @sortcolumn = 'number' AND @order = 0 THEN Number END ASC,
		CASE WHEN @sortcolumn = 'number' AND @order = 1 THEN Number END DESC,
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
		CASE WHEN @sortcolumn = 'pausedon' AND @order = 0 THEN PausedOn END ASC,
		CASE WHEN @sortcolumn = 'pausedon' AND @order = 1 THEN PausedOn END DESC,
		CASE WHEN @sortcolumn = 'modelname' AND @order = 0 THEN ModelName END ASC,
		CASE WHEN @sortcolumn = 'modelname' AND @order = 1 THEN ModelName END DESC,
		CASE WHEN @sortcolumn = 'barcode' AND @order = 0 THEN Barcode END ASC,
		CASE WHEN @sortcolumn = 'barcode' AND @order = 1 THEN Barcode END DESC
		offset @offset rows
		FETCH NEXT @limit rows only
	EXEC sp_recompile P_PaginateOrderRentalEquipment
	END