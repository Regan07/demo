ALTER TABLE [VismaSignTrack] 
    ADD 
        SharePointId varchar(255),
        AzureSharePath varchar(2000),
        CreatedOn datetime,
        CreatedBy int,
        DocumentUpdatedOnDms datetime;
Go