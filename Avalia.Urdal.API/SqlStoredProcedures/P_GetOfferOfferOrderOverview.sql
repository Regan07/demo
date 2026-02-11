CREATE OR ALTER   PROCEDURE [dbo].[P_GetOfferOfferOrderOverview]    
 -- Add the parameters for the stored procedure here    
 @Offer_Id int    
AS    
BEGIN    
 -- SET NOCOUNT ON added to prevent extra result sets from    
 -- interfering with SELECT statements.    
 SET NOCOUNT ON;    
    
    -- Insert statements for procedure here    
 SELECT     
 OfferOrderOverview.Id,    
 OfferOrderOverview.Offer_Id,    
 OfferOrderOverview.Entry_Type,    
 OfferOrderOverview.Entry_Id,    
 OfferOrderOverview.Number,    
 OfferOrderOverview.Description,    
 OfferOrderOverview.Qty,    
 OfferOrderOverview.To_Invoice,    
 OfferOrderOverview.Net_Price,    
 OfferOrderOverview.Base_Price,    
 OfferOrderOverview.Unit_Id,    
 OfferOrderOverview.Discount,    
 OfferOrderOverview.Vat,    
 OfferOrderOverview.VatCode,    
 OfferOrderOverview.Sum_Ex_Vat,    
 OfferOrderOverview.Price,    
 OfferOrderOverview.Cost,    
 OfferOrderOverview.DB,    
 OfferOrderOverview.DG,    
 OfferOrderOverview.Invoice_Id,    
 OfferOrderOverview.Is_Excluded,    
 OfferOrderOverview.Order_Index,    
 OfferOrderOverview.Comments,    
 OfferOrderOverview.Is_Parent_Row,    
 OfferOrderOverview.Parent_Row,    
 OfferOrderOverview.Is_Akonto,    
 OfferOrderOverview.Entered_Qty,    
 OfferOrderOverview.Is_Hour_Or_UsedProduct,    
 OfferOrderOverview.Color,     
 OfferOrderOverview.Created_On,   
 OfferOrderOverview.Created_By,     
 OfferOrderOverview.Modified_On,  
 OfferOrderOverview.Modified_By,     
 OfferOrderOverview.Invoice_Item_Id,    
 OfferOrderOverview.Product_Id,    
 OfferOrderOverview.Is_Rate,    
 OfferOrderOverview.IsTaxRow,    
 OfferOrderOverview.RelatedTaxProductRowId,  
 OfferOrderOverview.Tripletex_Id,
 OfferOrderOverview.Tripletex_Url,
 OfferOrderOverview.ProductGroupId,
 OfferOrderOverview.Earning_Percentage,
 OfferOrderOverview.VismaBusiness_Id,
 OfferOrderOverview.CopiedToOfferId,
 OfferOrderOverview.CopiedFromOrderOverviewId,
 OfferOrderOverview.PackageId,
 OfferOrderOverview.MainPackageId,
 OfferOrderOverview.PaddingIndex,
 OfferOrderOverview.AlignIndex,
 OfferOrderOverview.ZoneValue,
 OfferOrderOverview.OriginalQty,
 OfferOrderOverview.IsPackage,
 OfferOrderOverview.IsInformation,
 Invoice.Number as Invoiced,      
 CreatedUser.Initial as CreatedByInitial,    
 ModifiedUser.Initial as ModifiedByInitial,    
 ProductUnit.Name as UnitName,
 ProductUnit.Translations As UnitTranslations,
 CurrencyList.Name as CurrencyName,
 SalesAccount.AccountNumber as SaleAccountNumber,
 ProjectLead.Name as ProjectLeadName
 FROM OfferOrderOverview     
 LEFT JOIN Offer ON Offer.Id = OfferOrderOverview.Offer_Id
 LEFT JOIN Invoice ON OfferOrderOverview.Invoice_Id = Invoice.Id
 LEFT JOIN CurrencyList ON CurrencyList.Id = Offer.InvoiceCurrencyId
 LEFT JOIN SalesAccount ON SalesAccount.Id = OfferOrderOverview.SaleAccountId
 LEFT JOIN [User] CreatedUser ON CreatedUser.Id = OfferOrderOverview.Created_By    
 LEFT JOIN [User] ModifiedUser ON ModifiedUser.Id = OfferOrderOverview.Modified_By    
 LEFT JOIN ProductUnit ON OfferOrderOverview.Unit_Id = ProductUnit.Id
 LEFT JOIN [User] ProjectLead ON ProjectLead.Id = Offer.ProjectLead_Id
 where OfferOrderOverview.Offer_Id = @Offer_Id  
 AND (OfferOrderOverview.Is_Excluded IS NULL OR OfferOrderOverview.Is_Excluded = 0) -- Include only rows where Is_Excluded is not true
 order by OfferOrderOverview.Order_Index asc    


 EXEC sp_recompile P_GetOfferOfferOrderOverview
END