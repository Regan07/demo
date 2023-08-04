
CREATE TRIGGER [dbo].[T_OrderOverviewUpdated]
ON [dbo].OrderOverview
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @sql varchar(MAX);
    DECLARE @OrderId int = 0;

    -- Check if new records are inserted or deleted or prices are updated
    IF EXISTS (SELECT * FROM INSERTED) OR EXISTS (SELECT * FROM DELETED) OR UPDATE(Sum_Ex_Vat) OR UPDATE(Price)
    BEGIN
        SET @OrderId = (SELECT TOP 1 Order_Id FROM INSERTED);
		SET @sql = 'UPDATE dbo.[Order] 
				SET OrderTotalExVat = ROUND((SELECT ISNULL(SUM(Sum_Ex_Vat), 0) 
												FROM [OrderOverview] 
												WHERE Order_Id = ' + CAST(@OrderId AS VARCHAR) + '), 2),
					OrderTotalIncVat = ROUND((SELECT ISNULL(SUM(Price), 0) 
												FROM [OrderOverview] 
												WHERE Order_Id = ' + CAST(@OrderId AS VARCHAR) + '), 2)
				WHERE Id = ' + CAST(@OrderId AS VARCHAR) + ';'
		EXEC(@sql);
        --PRINT('Inserted or deleted ' + CAST(@OrderId AS VARCHAR));
    END
END

GO

ALTER TABLE [dbo].OrderOverview ENABLE TRIGGER [T_OrderOverviewUpdated]
GO