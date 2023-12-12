ALTER PROCEDURE [dbo].[P_GetOfferReportPerProduct]
	@typeId int,  
    @projectLeadId int,  
	@status varchar(MAX),
	@customerIds varchar(MAX),
	@createdByIds varchar(MAX),
	@createdAtFrom varchar(50),
    @createdAtTill varchar(50)
AS
BEGIN
	With Records AS (
		Select
			OfferOrderOverview.Id,
			OfferOrderOverview.Product_Id,
			OfferOrderOverview.Number,
			OfferOrderOverview.[Description],
			OfferOrderOverview.Price,
			OfferStatusList.Id AS StatusId,
			Offer.Id As OfferId,
			Offer.[Type] As OfferType,
			Offer.ProjectLead_Id As ProjectLead_Id,
			Offer.Customer_Id As Customer_Id,
			Offer.Created_By As Created_By,
			Offer.Created_On As Created_On
		from OfferOrderOverview 
		Left Join Offer On Offer.Id = OfferOrderOverview.Offer_Id
		Left Join OfferStatusList ON OfferStatusList.Id = Offer.[Status]
		Where (OfferOrderOverview.PackageId is null OR OfferOrderOverview.PackageId = 0) AND (OfferOrderOverview.MainPackageId is null OR OfferOrderOverview.MainPackageId = 0)
	)
	Select * from Records Where 
	(Records.OfferId != null or Records.OfferId != 0)
	AND (@projectLeadId = 0 OR @projectLeadId = Records.ProjectLead_Id) -- projectLead filter
	AND (@typeId = 0 OR @typeId = Records.OfferType) -- type filter
	AND ((@createdAtFrom = '1950-01-01 00:00:00' AND @createdAtTill = '9999-01-01 00:00:00') OR (Records.Created_On >= CONVERT(DATETIME, @createdAtFrom, 102) AND Records.Created_On <= CONVERT(DATETIME, @createdAtTill, 102))) -- date filter
	AND (@createdByIds = '' OR (Records.Created_By IN (SELECT value FROM OPENJSON(@createdByIds)))) -- created by filter
	AND (@status = '' OR (Records.StatusId IN (SELECT value FROM OPENJSON(@status)))) -- status filter
	AND (@customerIds = '' OR (Records.Customer_Id IN (SELECT value FROM OPENJSON(@customerIds)))) -- customer filter

END
Go