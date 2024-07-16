Update OrderOverview 
	Set 
		AkontoExclVat = (Select AkontoValue From Product Where Id = Product_Id) 
	Where  Entry_Type = 1 And Product_Id > 0

Update  OrderOverview 
	Set 
		AkontoExclVat = IIF(AkontoExclVat > 0, AkontoExclVat, 0)
	Where  Entry_Type = 1 And Product_Id > 0



UPDATE OrderOverview
SET 
	AkontoInclVat = IIF(Vat > 0 and AkontoExclVat > 0, AkontoExclVat * (1 + Vat / 100), AkontoExclVat)
WHERE 
	Entry_Type = 1 AND Product_Id > 0