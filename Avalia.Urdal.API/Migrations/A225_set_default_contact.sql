Update Inspection set
    ContactId = (Select Top 1 Id From Contact Where Customer_Id = Inspection.CustomerId Order By IsMain Desc)
where 
    ContactId = 0 or ContactId is null