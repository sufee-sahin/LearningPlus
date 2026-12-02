
USE [ELearningPlus]
GO

-- =============================================
-- Table: course.mstCategories
-- =============================================

IF NOT EXISTS (
    SELECT 1
    FROM sys.tables
    WHERE name = 'mstCategories'
      AND schema_id = SCHEMA_ID('course')
)
BEGIN

    CREATE TABLE [course].[mstCategories]
    (
        [intCategoryID] INT IDENTITY(1,1) NOT NULL,
        [txtCategoryName] NVARCHAR(100) NOT NULL,
        [txtDescription] NVARCHAR(500) NULL,

        [dtCreated] DATETIME2(7) NOT NULL DEFAULT (SYSUTCDATETIME()),
        [txtCreatedBy] NVARCHAR(50) NOT NULL,
        [dtLastModified] DATETIME2(7) NULL,
        [txtLastModifiedBy] NVARCHAR(50) NULL,
        [flagActive] BIT NOT NULL DEFAULT ((1)),

        CONSTRAINT PK_mstCategories
            PRIMARY KEY ([intCategoryID])
    )

END
GO



-- =============================================
-- Table: course.mstCourses
-- =============================================

IF NOT EXISTS (
    SELECT 1
    FROM sys.tables
    WHERE name = 'mstCourses'
      AND schema_id = SCHEMA_ID('course')
)
BEGIN

    CREATE TABLE [course].[mstCourses]
    (
        [intCourseID] INT IDENTITY(1,1) NOT NULL,
        [intCategoryID] INT NOT NULL,
        [intInstructorID] UNIQUEIDENTIFIER NOT NULL,

        [txtCourseName] NVARCHAR(150) NOT NULL,
        [txtDescription] NVARCHAR(MAX) NULL,
        [txtThumbnailURL] NVARCHAR(500) NULL,
        [txtCourseLevel] NVARCHAR(20) NOT NULL,

        [dtCreated] DATETIME2(7) NOT NULL DEFAULT (SYSUTCDATETIME()),
        [txtCreatedBy] NVARCHAR(50) NOT NULL,
        [dtLastModified] DATETIME2(7) NULL,
        [txtLastModifiedBy] NVARCHAR(50) NULL,

        [flagActive] BIT NOT NULL DEFAULT ((1)),
        [flagPublished] BIT NOT NULL DEFAULT ((0)),

        CONSTRAINT PK_mstCourses
            PRIMARY KEY ([intCourseID]),

        CONSTRAINT FK_mstCourses_mstCategories
            FOREIGN KEY ([intCategoryID])
            REFERENCES [course].[mstCategories] ([intCategoryID]),

        CONSTRAINT FK_mstCourses_mstUsers
            FOREIGN KEY ([intInstructorID])
            REFERENCES [auth].[mstUsers] ([intUserID])
    )

END
GO

-- =============================================
-- Table: course.mstCourseSections
-- =============================================

IF NOT EXISTS (
    SELECT 1
    FROM sys.tables
    WHERE name = 'mstCourseSections'
      AND schema_id = SCHEMA_ID('course')
)
BEGIN

    CREATE TABLE [course].[mstCourseSections]
    (
        [intSectionID] INT IDENTITY(1,1) NOT NULL,
        [intCourseID] INT NOT NULL,

        [txtSectionName] NVARCHAR(150) NOT NULL,
        [txtDescription] NVARCHAR(500) NULL,
        [intSequenceNo] INT NOT NULL,

        [dtCreated] DATETIME2(7) NOT NULL DEFAULT (SYSUTCDATETIME()),
        [txtCreatedBy] NVARCHAR(50) NOT NULL,
        [dtLastModified] DATETIME2(7) NULL,
        [txtLastModifiedBy] NVARCHAR(50) NULL,

        [flagActive] BIT NOT NULL DEFAULT ((1)),

        CONSTRAINT PK_mstCourseSections
            PRIMARY KEY ([intSectionID]),

        CONSTRAINT FK_mstCourseSections_mstCourses
            FOREIGN KEY ([intCourseID])
            REFERENCES [course].[mstCourses] ([intCourseID])
    )

END
GO

-- =============================================
-- Table: course.mstCourseSections
-- =============================================

IF NOT EXISTS (
    SELECT 1
    FROM sys.tables
    WHERE name = 'mstCourseSections'
      AND schema_id = SCHEMA_ID('course')
)
BEGIN

    CREATE TABLE [course].[mstCourseSections]
    (
        [intSectionID] INT IDENTITY(1,1) NOT NULL,
        [intCourseID] INT NOT NULL,

        [txtSectionName] NVARCHAR(150) NOT NULL,
        [txtDescription] NVARCHAR(500) NULL,
        [intSequenceNo] INT NOT NULL,

        [dtCreated] DATETIME2(7) NOT NULL DEFAULT (SYSUTCDATETIME()),
        [txtCreatedBy] NVARCHAR(50) NOT NULL,
        [dtLastModified] DATETIME2(7) NULL,
        [txtLastModifiedBy] NVARCHAR(50) NULL,

        [flagActive] BIT NOT NULL DEFAULT ((1)),

        CONSTRAINT PK_mstCourseSections
            PRIMARY KEY ([intSectionID]),

        CONSTRAINT FK_mstCourseSections_mstCourses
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
    WHERE name = 'mstLessons'
      AND schema_id = SCHEMA_ID('course')
)
BEGIN
    CREATE TABLE [course].[mstLessons]
    (
        [intLessonID] INT IDENTITY(1,1) NOT NULL,
        [intSectionID] INT NOT NULL,
        [txtLessonTitle] NVARCHAR(150) NOT NULL,
        [txtDescription] NVARCHAR(500) NULL,
        [txtContentType] NVARCHAR(20) NOT NULL,
        [txtContentURL] NVARCHAR(500) NULL,
        [intDurationMinutes] INT NOT NULL DEFAULT ((0)),
        [intSequenceNo] INT NOT NULL,
        [dtCreated] DATETIME2(7) NOT NULL DEFAULT (SYSUTCDATETIME()),
        [txtCreatedBy] NVARCHAR(50) NOT NULL,
        [dtLastModified] DATETIME2(7) NULL,
        [txtLastModifiedBy] NVARCHAR(50) NULL,
        [flagActive] BIT NOT NULL DEFAULT ((1)),
        [flagFreePreview] BIT NOT NULL DEFAULT ((0)),

        CONSTRAINT PK_mstLessons
            PRIMARY KEY ([intLessonID]),

        CONSTRAINT FK_mstLessons_mstCourseSections
            FOREIGN KEY ([intSectionID])
            REFERENCES [course].[mstCourseSections] ([intSectionID])
    )
END
GO