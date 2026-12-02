USE [ELearningPlus]
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.tables
    WHERE name = 'mstMembershipPlans'
      AND schema_id = SCHEMA_ID('commerce')
)
BEGIN
    CREATE TABLE [commerce].[mstMembershipPlans]
    (
        [intMembershipPlanID] INT IDENTITY(1,1) NOT NULL,
        [txtPlanName] NVARCHAR(100) NOT NULL,
        [txtDescription] NVARCHAR(500) NULL,
        [decPrice] DECIMAL(10,2) NOT NULL,
        [intDurationDays] INT NOT NULL,
        [dtCreated] DATETIME2(7) NOT NULL DEFAULT (SYSUTCDATETIME()),
        [txtCreatedBy] NVARCHAR(50) NOT NULL,
        [dtLastModified] DATETIME2(7) NULL,
        [txtLastModifiedBy] NVARCHAR(50) NULL,
        [flagActive] BIT NOT NULL DEFAULT ((1)),

        CONSTRAINT PK_mstMembershipPlans
            PRIMARY KEY ([intMembershipPlanID])
    )
END
GO

USE [ELearningPlus]
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.tables
    WHERE name = 'trnEnrollments'
      AND schema_id = SCHEMA_ID('commerce')
)
BEGIN
    CREATE TABLE [commerce].[trnEnrollments]
    (
        [intEnrollmentID] INT IDENTITY(1,1) NOT NULL,
        [intUserID] UNIQUEIDENTIFIER NOT NULL,
        [intCourseID] INT NOT NULL,
        [dtEnrollmentDate] DATETIME2(7) NOT NULL DEFAULT (SYSUTCDATETIME()),
        [dtExpiryDate] DATETIME2(7) NULL,
        [flagActive] BIT NOT NULL DEFAULT ((1)),
        [dtCreated] DATETIME2(7) NOT NULL DEFAULT (SYSUTCDATETIME()),
        [txtCreatedBy] NVARCHAR(50) NOT NULL,
        [dtLastModified] DATETIME2(7) NULL,
        [txtLastModifiedBy] NVARCHAR(50) NULL,

        CONSTRAINT PK_trnEnrollments
            PRIMARY KEY ([intEnrollmentID]),

        CONSTRAINT FK_trnEnrollments_mstUsers
            FOREIGN KEY ([intUserID])
            REFERENCES [auth].[mstUsers] ([intUserID]),

        CONSTRAINT FK_trnEnrollments_mstCourses
            FOREIGN KEY ([intCourseID])
            REFERENCES [course].[mstCourses] ([intCourseID])
    )
END
GO
USE [ELearningPlus]
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.tables
    WHERE name = 'trnUserMemberships'
      AND schema_id = SCHEMA_ID('commerce')
)
BEGIN
    CREATE TABLE [commerce].[trnUserMemberships]
    (
        [intUserMembershipID] INT IDENTITY(1,1) NOT NULL,
        [intUserID] UNIQUEIDENTIFIER NOT NULL,
        [intMembershipPlanID] INT NOT NULL,
        [dtStartDate] DATETIME2(7) NOT NULL,
        [dtEndDate] DATETIME2(7) NOT NULL,
        [flagActive] BIT NOT NULL DEFAULT ((1)),
        [dtCreated] DATETIME2(7) NOT NULL DEFAULT (SYSUTCDATETIME()),
        [txtCreatedBy] NVARCHAR(50) NOT NULL,
        [dtLastModified] DATETIME2(7) NULL,
        [txtLastModifiedBy] NVARCHAR(50) NULL,

        CONSTRAINT PK_trnUserMemberships
            PRIMARY KEY ([intUserMembershipID]),

        CONSTRAINT FK_trnUserMemberships_mstUsers
            FOREIGN KEY ([intUserID])
            REFERENCES [auth].[mstUsers] ([intUserID]),

        CONSTRAINT FK_trnUserMemberships_mstMembershipPlans
            FOREIGN KEY ([intMembershipPlanID])
            REFERENCES [commerce].[mstMembershipPlans] ([intMembershipPlanID])
    )
END
GO
USE [ELearningPlus]
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.tables
    WHERE name = 'trnPayments'
      AND schema_id = SCHEMA_ID('commerce')
)
BEGIN
    CREATE TABLE [commerce].[trnPayments]
    (
        [intPaymentID] INT IDENTITY(1,1) NOT NULL,
        [intUserID] UNIQUEIDENTIFIER NOT NULL,
        [intEnrollmentID] INT NULL,
        [intUserMembershipID] INT NULL,
        [decAmount] DECIMAL(10,2) NOT NULL,
        [txtPaymentStatus] NVARCHAR(20) NOT NULL,
        [txtPaymentMethod] NVARCHAR(30) NULL,
        [txtTransactionReference] NVARCHAR(150) NULL,
        [dtPaymentDate] DATETIME2(7) NULL,
        [dtCreated] DATETIME2(7) NOT NULL DEFAULT (SYSUTCDATETIME()),
        [txtCreatedBy] NVARCHAR(50) NOT NULL,

        CONSTRAINT PK_trnPayments
            PRIMARY KEY ([intPaymentID]),

        CONSTRAINT FK_trnPayments_mstUsers
            FOREIGN KEY ([intUserID])
            REFERENCES [auth].[mstUsers] ([intUserID]),

        CONSTRAINT FK_trnPayments_trnEnrollments
            FOREIGN KEY ([intEnrollmentID])
            REFERENCES [commerce].[trnEnrollments] ([intEnrollmentID]),

        CONSTRAINT FK_trnPayments_trnUserMemberships
            FOREIGN KEY ([intUserMembershipID])
            REFERENCES [commerce].[trnUserMemberships] ([intUserMembershipID])
    )
END
GO