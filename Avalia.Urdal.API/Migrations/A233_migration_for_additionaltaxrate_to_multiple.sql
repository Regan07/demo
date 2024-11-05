UPDATE [Product] SET AdditionalTaxRateProductIds = '[' + CONVERT(NVARCHAR(MAX), AdditionalTaxRateProductId) + ']' where AdditionalTaxRateProductId is not null

GO