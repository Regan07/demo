Alter table EventType
    Add IsInternal bit not null default 0;

Go

UPDATE [EventType] SET [IsInternal] = 1;

GO