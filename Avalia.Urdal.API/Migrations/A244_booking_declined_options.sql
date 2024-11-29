Alter table Booking
	Add ShowDecOptServWant bit,
	ShowDecOptDontNeedServ bit,
	ShowDecOptDontWantOfferNewEq bit,
	ShowDecOptMovedAddr bit,
	ShowDecOptOther bit,
	DecOptServWantText varchar(max),
	DecOptDontNeedServText varchar(max),
	DecOptDontWantOfferNewEqText varchar(max),
	DecOptMovedAddrText varchar(max),
	DecOptOtherText varchar(max);
Go