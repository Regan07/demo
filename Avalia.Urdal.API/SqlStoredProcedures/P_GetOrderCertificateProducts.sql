CREATE OR ALTER PROCEDURE [dbo].[P_GetOrderCertificateProducts]
    -- Add the parameters for the stored procedure here
    @order_id int
AS
BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

 

    -- Insert statements for procedure here
    SELECT 
    Product.*, [OrderOverview].Id AS RecordId, [OrderOverview].Product_Id, [OrderOverview].BatchNumber
    FROM Product
    LEFT JOIN [OrderOverview] ON [OrderOverview].Product_Id = Product.Id
    LEFT JOIN [Order] ON [Order].Id = [OrderOverview].Order_Id
    WHERE [Order].Id = @order_id AND Product.CertificateRequired = 1
END