CREATE OR ALTER PROCEDURE [dbo].[P_GetInvoiceEHFResult]
-- Add the parameters for the stored procedure here
@invoice_id int
AS
BEGIN
-- SET NOCOUNT ON added to prevent extra result sets from
-- interfering with SELECT statements.
SET NOCOUNT ON;
 
 
-- Insert statements for procedure here
SELECT Invoice.Id, Invoice.Customer_Id, Invoice.Number, Invoice.Invoice_Date, Invoice.Your_Reference, Invoice.Your_Contact,
Invoice.Due_Date, Invoice.Completed_Date, Invoice.Payment_Term, Invoice.Total_Sum, Invoice.Rounding_Value, Invoice.Comments,
Invoice.Tasks_Performed,
Invoice.ReferenceComment,
Invoice.CustomerData as CustomerData,
Invoice.CustomerAddressData as CustomerAddressData,
Invoice.CommonSettingData,
Invoice.ProjectData, Invoice.Order_Id,
[Order].Number As Order_Number,
Invoice.InvoiceCurrencyId, 
Invoice.DontDoTotalRounding,
Invoice.Our_Reference,
Invoice.PaymentMethodBankDetailData,
Invoice.ProjectAddressData,
Parent_Invoice.Number AS Ref_Invoice_Number
FROM Invoice
LEFT JOIN Invoice AS Parent_Invoice ON Parent_Invoice.Id = Invoice.Invoice_Ref
LEFT JOIN [Order] ON [Order].Id = Invoice.Order_Id
WHERE Invoice.Id = @invoice_id
 
SELECT InvoiceItem.Id as InvoiceItem_Id, InvoiceItem.Product_Id, InvoiceItem.Qty, InvoiceItem.Price, InvoiceItem.Vat, InvoiceItem.Sum_Ex_Vat,
	InvoiceItem.ProductUnitName as UnitName, InvoiceItem.Description as ProductDescription, InvoiceItem.Comments,
	IIF(InvoiceItem.Number is null, InvoiceItem.ProductNumber, InvoiceItem.Number) as Number,
	InvoiceItem.Product_Id as Product_Id,
  InvoiceItem.IsInformation FROM InvoiceItem FROM InvoiceItem
WHERE InvoiceItem.Invoice_Id = @invoice_id AND (InvoiceItem.Parent_Row is null OR InvoiceItem.Parent_Row = 0)

 
SELECT ROUND(SUM(InvoiceItem.Sum_Ex_Vat), 2) as Invoice_Sum_Ex_Total FROM InvoiceItem WHERE InvoiceItem.Invoice_Id = @invoice_id
AND (InvoiceItem.Parent_Row is null OR InvoiceItem.Parent_Row = 0)
SELECT ROUND(SUM(InvoiceItem.Sum_Ex_Vat * InvoiceItem.Vat / 100), 2) as Invoice_MVA FROM InvoiceItem WHERE InvoiceItem.Invoice_Id = @invoice_id
AND (InvoiceItem.Parent_Row is null OR InvoiceItem.Parent_Row = 0)


EXEC sp_recompile [P_GetInvoiceEHFResult]

END