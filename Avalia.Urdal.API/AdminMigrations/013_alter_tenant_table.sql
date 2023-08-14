Alter table Tenant
Add
	CustomerSubDomain varchar(255);

Go

--Update the Tenant table with the subdomain
Update Tenant Set CustomerSubDomain = Tenant.CustomerDomain

GO

xprt