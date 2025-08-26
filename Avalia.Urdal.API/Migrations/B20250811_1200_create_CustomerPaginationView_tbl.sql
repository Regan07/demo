-- Drop if exists and create CustomerPaginationView table
IF OBJECT_ID('dbo.CustomerPaginationView', 'U') IS NOT NULL
BEGIN
    DROP TABLE dbo.CustomerPaginationView;
END
GO

CREATE TABLE CustomerPaginationView (
    Id INT NOT NULL, -- Customer Id
    Name VARCHAR(255) NOT NULL,
    Email VARCHAR(255),
    Custom_Number INT,
    Phone VARCHAR(50),
    Website VARCHAR(255),
    PostCode VARCHAR(50),
    Address VARCHAR(500),
    City VARCHAR(255),
    Country VARCHAR(255),
    Language VARCHAR(25),
    OrganizationNumber VARCHAR(100),
    Description VARCHAR(MAX),
    Industry VARCHAR(255),
    IsCustomer BIT,
    IsSupplier BIT,
    IsPrivateCustomer BIT,
    IsActive BIT,
    CustomerClub BIT,
    LastServiceDate DATETIME NULL,
    NextServiceDate DATETIME NULL,
    ResponsibleId INT,
    SecondaryResponsibleId INT,
    Priority INT,
    PriorityName VARCHAR(255),
    ResponsibleName VARCHAR(255),
    SecondaryResponsibleName VARCHAR(255),
    NextVisitDate DATE NULL,
    LastNoteAddedAt DATETIME NULL,
    LastSmsSent DATETIME NULL,
    LastMailSent DATETIME NULL,
    LastInvoiceDate DATETIME NULL,
    LatestBookingStatus INT NULL,
    NextAppointmentId INT NULL,
    NextAppointmentName VARCHAR(255) NULL,
    NextAppointmentStatus INT NULL,
    NextAppointmentType INT NULL,
    NextAppointmentStartDate DATE NULL,
    NextAppointmentStartAt VARCHAR(100) NULL,
    NextAppointmentEndAt VARCHAR(100) NULL,
    IsAppointmentToday BIT NOT NULL DEFAULT(0),
    AppointmentColor VARCHAR(20) NULL,
    CreatedAt DATETIME NOT NULL DEFAULT(GETDATE()),
    UpdatedAt DATETIME NOT NULL DEFAULT(GETDATE()),
    TotalSaleThisYear DECIMAL(18,2) NOT NULL DEFAULT(0),
    TotalSaleLastYear DECIMAL(18,2) NOT NULL DEFAULT(0),
    PRIMARY KEY CLUSTERED ([Id] ASC)
);
GO

-- Helpful indexes for common filters/sorts
CREATE INDEX IX_CustomerPaginationView_Name ON CustomerPaginationView (Name);
CREATE INDEX IX_CustomerPaginationView_Priority ON CustomerPaginationView (Priority);
CREATE INDEX IX_CustomerPaginationView_ResponsibleId ON CustomerPaginationView (ResponsibleId);
CREATE INDEX IX_CustomerPaginationView_SecondaryResponsibleId ON CustomerPaginationView (SecondaryResponsibleId);
CREATE INDEX IX_CustomerPaginationView_NextVisitDate ON CustomerPaginationView (NextVisitDate);
CREATE INDEX IX_CustomerPaginationView_LastInvoiceDate ON CustomerPaginationView (LastInvoiceDate);
CREATE INDEX IX_CustomerPaginationView_City ON CustomerPaginationView (City);
GO
