-- Migration: Add booking related fields to CustomerPaginationView if missing
IF COL_LENGTH('dbo.CustomerPaginationView','BookingId') IS NULL
BEGIN
    ALTER TABLE dbo.CustomerPaginationView ADD BookingId INT NULL;
END;
GO
IF COL_LENGTH('dbo.CustomerPaginationView','CustomerBookingId') IS NULL
BEGIN
    ALTER TABLE dbo.CustomerPaginationView ADD CustomerBookingId INT NULL;
END;
GO
-- LatestBookingStatus already exists in initial create script; ensure column present
IF COL_LENGTH('dbo.CustomerPaginationView','LatestBookingStatus') IS NULL
BEGIN
    ALTER TABLE dbo.CustomerPaginationView ADD LatestBookingStatus INT NULL;
END;
GO
-- Optional index to accelerate booking status filtering
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes WHERE name = 'IX_CustomerPaginationView_LatestBookingStatus' AND object_id = OBJECT_ID('dbo.CustomerPaginationView')
)
BEGIN
    CREATE INDEX IX_CustomerPaginationView_LatestBookingStatus ON dbo.CustomerPaginationView(LatestBookingStatus);
END;
GO
