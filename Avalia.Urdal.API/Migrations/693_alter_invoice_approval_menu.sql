
Update WebPage set Parent_Id = (select Parent_Id from WebPage where Path = '/supplier_invoice') where Path = 'invoice_approval'