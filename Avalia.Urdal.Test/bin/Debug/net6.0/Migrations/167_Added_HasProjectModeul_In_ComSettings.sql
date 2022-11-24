Go
 IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'HasProjectModule'
          AND Object_ID = Object_ID(N'CommonSetting'))
BEGIN
ALTER TABLE [CommonSetting]
ADD HasProjectModule bit DEFAULT 0

END


