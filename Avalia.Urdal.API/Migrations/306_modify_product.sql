Update Product Set IsPackage = 0
Update Product Set BatchRequired = 0

Alter table Product
Alter column IsPackage [bit] NOT NULL


Alter table Product
Alter column [BatchRequired] [bit] NOT NULL
