
INSERT INTO [WebPage] (Name_EN, Name_NO, IsEnabled, Path, ModuleId, Icon, Order_No, Is_Mobile_Page, Parent_Id, Is_Setting_Page, Name_PO, Name_SW)
	VALUES('Iframe dashaboard', 'Iframe dashaboard', 1, '/iframe_dashboard_config', 'iframe_dashboard', 'mdi-monitor-dashboard', 55, 0, 0, 1, 'Iframe dashaboard', 'Iframe dashaboard')

GO


CREATE TABLE [dbo].[IframeDashboard](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Title] [varchar](255) NOT NULL,
	[Url] [varchar](MAX) NOT NULL,
	[Permission] [varchar](MAX),
	[IsActive] bit NOT NULL,
	[CreatedOn] datetime,
	[CreatedBy] int,
	[UpdatedOn] datetime,
	[UpdatedBy] int,
 CONSTRAINT [PK_IframeDashboard] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [User]
 ADD Default_Dashboard varchar(100)

GO

UPDATE [User] SET Default_Dashboard = 'default'

GO

INSERT INTO [WebPage] (Name_EN, Name_NO, IsEnabled, Path, ModuleId, Icon, Order_No, Is_Mobile_Page, Parent_Id, Is_Setting_Page, Name_PO, Name_SW)
	VALUES ('Notes', 'Notes', 1, '/notes', 'notes', 'mdi-notebook-edit-outline', 4, 0, 0, 0, 'Notes', 'Notes')

GO

ALTER PROCEDURE [dbo].[P_PaginateNotes]  
    -- Add the parameters for the stored procedure here  
    @offset int,  
    @limit int,  
    @search varchar(255),  
    @sortcolumn varchar(50),  
    @order int,
	@leadId int,
	@customerId int
AS  
BEGIN  
    -- SET NOCOUNT ON added to prevent extra result sets from  
    -- interfering with SELECT statements.  
    SET NOCOUNT ON;  
	WITH Records AS
    (SELECT  
        nt.*,
		cst.Name as CustomerName,
		led.Name as LeadName,
		cb.Name as CreatedByName,
		ub.Name as UpdatedByName,
		count(nt.Id) over() as Total
        FROM [Note] AS nt
		LEFT JOIN [User] AS cb On cb.Id = nt.CreatedBy
		LEFT JOIN [Customer] AS cst On cst.Id = nt.CustomerId
		LEFT JOIN [Lead] AS led On led.Id = nt.LeadId
		LEFT JOIN [User] AS ub On ub.Id = nt.UpdatedBy
		WHERE 
		(@leadId = 0 OR @leadId = nt.LeadId)
		AND 
		(@customerId = 0 OR @customerId = nt.CustomerId)
	)
	
	SELECT * From Records
	WHERE
		( 
			CustomerName LIKE '%'+@search+'%'
			OR LeadName LIKE '%'+@search+'%'
			OR CreatedByName LIKE '%'+@search+'%'
		)
	ORDER BY 
	CASE WHEN @sortcolumn = 'customername' AND @order = 0 THEN CustomerName END ASC,  
	CASE WHEN @sortcolumn = 'customername' AND @order = 1 THEN CustomerName END DESC, 
	CASE WHEN @sortcolumn = 'leadname' AND @order = 0 THEN LeadName END ASC,  
	CASE WHEN @sortcolumn = 'leadname' AND @order = 1 THEN LeadName END DESC, 
	CASE WHEN @sortcolumn = 'createdon' AND @order = 0 THEN CreatedOn END ASC,  
	CASE WHEN @sortcolumn = 'createdon' AND @order = 1 THEN CreatedOn END DESC,
	CASE WHEN @sortcolumn = 'createdbyname' AND @order = 0 THEN CreatedByName END ASC,  
	CASE WHEN @sortcolumn = 'createdbyname' AND @order = 1 THEN CreatedByName END DESC,
	CASE WHEN @sortcolumn = 'updatedon' AND @order = 0 THEN UpdatedOn END ASC,  
	CASE WHEN @sortcolumn = 'updatedon' AND @order = 1 THEN UpdatedOn END DESC
	offset @offset rows  
	FETCH NEXT @limit rows only
END
GO

INSERT INTO [WebPage] (Name_EN, Name_NO, IsEnabled, Path, ModuleId, Icon, Order_No, Is_Mobile_Page, Parent_Id, Is_Setting_Page, Name_PO, Name_SW)
	VALUES ('Notes', 'Notes', 1, '/notes', 'notes', 'mdi-notebook-edit-outline', 10, 1, 0, 0, 'Notes', 'Notes')
GO