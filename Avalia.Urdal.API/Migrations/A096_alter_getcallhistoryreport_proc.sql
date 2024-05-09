ALTER PROCEDURE [dbo].[P_GetCallHistoryReport]

@userIds varchar(max),
@customerIds varchar(max),
@leadIds varchar(max),
@dateFrom datetime,
@dateTill datetime,
@normalUserId int

AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
	Select 
		CustomerCallHistory.*,
		[USER].Name As User_Name,
		Lead.Name As Lead_Name,
		Customer.Name As Customer_Name,
		LeadStatus.Name AS Lead_Status_Before_Name,
		LeadStatusAfter.Name AS Lead_Status_After_Name,
		COALESCE(Lead.LastMailSentAt, Customer.LastMailSentAt) AS LastMailSentAt
		from CustomerCallHistory
		LEFT JOIN Lead ON Lead.Id = CustomerCallHistory.leadid
		LEFT JOIN Customer ON Customer.Id = CustomerCallHistory.customerid
		LEFT JOIN [USER] ON [USER].Id = CustomerCallHistory.userid
		LEFT JOIN LeadStatus ON LeadStatus.Id = CustomerCallHistory.StatusBefore
		LEFT JOIN LeadStatus AS LeadStatusAfter ON LeadStatusAfter.Id = CustomerCallHistory.StatusAfter
		WHERE
		(@userIds = '' OR (CustomerCallHistory.UserId IN (SELECT value FROM OPENJSON(@userIds)))) -- product filter
		AND (@leadIds = '' OR (CustomerCallHistory.LeadId IN (SELECT value FROM OPENJSON(@leadIds))))
		AND (@customerIds = '' OR (CustomerCallHistory.CustomerId IN (SELECT value FROM OPENJSON(@customerIds))))
		AND (CustomerCallHistory.Date >= @dateFrom OR @dateFrom IS NULL)
		AND (CustomerCallHistory.Date <= @dateTill OR @dateTill IS NULL)
		AND (@normalUserId = 0
				OR (CustomerCallHistory.LeadId is not null AND CustomerCallHistory.LeadId != 0 AND ([Lead].Responsible = @normalUserId OR [Lead].SecondaryResponsibleId = @normalUserId))
				OR (CustomerCallHistory.CustomerId is not null AND CustomerCallHistory.CustomerId != 0 AND (Customer.ResponsibleId = @normalUserId OR Customer.SecondaryResponsibleId = @normalUserId))
			)

EXEC sp_recompile P_GetCallHistoryReport

END
Go