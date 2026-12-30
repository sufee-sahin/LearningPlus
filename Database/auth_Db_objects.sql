
USE [ELearningPlus]
GO

-- =============================================
-- Table: auth.mstRoles
-- =============================================

IF NOT EXISTS (
    SELECT 1
    FROM sys.tables
    WHERE name = 'mstRoles'
      AND schema_id = SCHEMA_ID('auth')
)
BEGIN
    CREATE TABLE [auth].[mstRoles]
    (
        [intRoleID] INT IDENTITY(1,1) NOT NULL,
        [txtRoleName] NVARCHAR(20) NOT NULL,
        [dtCreated] DATETIME2(7) NOT NULL DEFAULT (SYSUTCDATETIME()),
        [txtCreatedBy] NVARCHAR(50) NOT NULL,
        [dtLastModified] DATETIME2(7) NULL,
        [txtLastModifiedBy] NVARCHAR(50) NULL,
        [flagActive] BIT NOT NULL DEFAULT ((1)),

        CONSTRAINT PK_mstRoles
            PRIMARY KEY ([intRoleID])
    )
END
GO


-- =============================================
-- Table: auth.mstUsers
-- =============================================

IF NOT EXISTS (
    SELECT 1
    FROM sys.tables
    WHERE name = 'mstUsers'
      AND schema_id = SCHEMA_ID('auth')
)
BEGIN
    CREATE TABLE [auth].[mstUsers]
    (
        [intUserID] UNIQUEIDENTIFIER NOT NULL DEFAULT (NEWID()),
        [txtFirstName] NVARCHAR(50) NOT NULL,
        [txtLastName] NVARCHAR(50) NULL,
        [txtEmail] NVARCHAR(150) NOT NULL,
        [txtMobileNo] NVARCHAR(15) NOT NULL,
        [txtPasswordHash] NVARCHAR(256) NOT NULL,
        [intRoleID] INT NOT NULL,
        [dtCreated] DATETIME2(7) NOT NULL DEFAULT (SYSUTCDATETIME()),
        [dtLastModified] DATETIME2(7) NULL,
        [flagActive] BIT NOT NULL DEFAULT ((1)),

        CONSTRAINT PK_mstUsers
            PRIMARY KEY ([intUserID]),

        CONSTRAINT UQ_mstUsers_Email
            UNIQUE ([txtEmail]),

        CONSTRAINT FK_Users_Roles
            FOREIGN KEY ([intRoleID])
            REFERENCES [auth].[mstRoles] ([intRoleID])
    )
END
GO


-- =============================================
-- Table: auth.trnRefreshTokens
-- =============================================

IF NOT EXISTS (
    SELECT 1
    FROM sys.tables
    WHERE name = 'trnRefreshTokens'
      AND schema_id = SCHEMA_ID('auth')
)
BEGIN
    CREATE TABLE [auth].[trnRefreshTokens]
    (
        [intTokenID] INT IDENTITY(1,1) NOT NULL,
        [intUserID] UNIQUEIDENTIFIER NOT NULL,
        [txtTokenHash] NVARCHAR(512) NOT NULL,
        [dtExpiresAt] DATETIME2(7) NOT NULL,
        [dtCreated] DATETIME2(7) NOT NULL DEFAULT (SYSUTCDATETIME()),
        [flagIsRevoked] BIT NOT NULL DEFAULT ((0)),

        CONSTRAINT PK_trnRefreshTokens
            PRIMARY KEY ([intTokenID]),

        CONSTRAINT UQ_trnRefreshTokens_TokenHash
            UNIQUE ([txtTokenHash]),

        CONSTRAINT FK_RefreshTokens_Users
            FOREIGN KEY ([intUserID])
            REFERENCES [auth].[mstUsers] ([intUserID])
    )
END
GO
IF NOT EXISTS
(
    SELECT 1
    FROM [auth].[mstRoles]
    WHERE [txtRoleName] = 'Student'
)
BEGIN
    INSERT INTO [auth].[mstRoles]
    (
        [txtRoleName],
        [txtCreatedBy]
    )
    VALUES
    (
        'Student',
        'System'
    );
END
GO