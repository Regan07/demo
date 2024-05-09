Alter table [DrainFill]
Add
	CircleNo int;
Go

UPDATE [DrainFill]SET CircleNo = 1 WHERE CircleNo IS NULL; 
GO