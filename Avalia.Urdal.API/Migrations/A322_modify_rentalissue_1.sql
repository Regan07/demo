Alter table RentalInvoiceIssue
Add
    ForUserId int not null,
    IsReadByUser bit not null default 0