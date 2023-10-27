Alter table [OfferChecklist]
	Add [ParentOrderChecklistDocumentsCopied] bit null
Go

Alter table [OrderChecklist]
	Add [ParentOfferChecklistDocumentsCopied] bit null
Go