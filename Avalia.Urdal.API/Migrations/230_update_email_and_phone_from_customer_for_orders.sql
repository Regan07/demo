Update [Order] Set CustomerEmail = (Select Customer.Email From Customer WHERE Customer.Id = [Order].CustomerId)
Update [Order] Set CustomerPhone = (Select Customer.Phone From Customer WHERE Customer.Id = [Order].CustomerId)
