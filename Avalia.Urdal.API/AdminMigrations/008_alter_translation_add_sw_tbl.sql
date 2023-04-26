Alter table Translation
Add
	Sw_Value [varchar](max) -- Swedish
Go

Update Translation
Set Sw_Value = En_Value -- Swedish
Go