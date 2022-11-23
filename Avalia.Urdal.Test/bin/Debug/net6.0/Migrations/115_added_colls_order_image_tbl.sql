EXEC sp_rename 'OrderImages', 'OrderImage'

Alter table [OrderImage]
Add
	ImageType [varchar](20) NULL 