CREATE TABLE ChangeLog (
    ChangeID INT IDENTITY PRIMARY KEY,
    TableName NVARCHAR(255),
    OperationType CHAR(1),
    PrimaryKeyValue INT,
    ChangeTimestamp DATETIME DEFAULT GETDATE(),
    Processed bit DEFAULT 0
);