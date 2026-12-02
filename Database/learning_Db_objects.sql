USE [ELearningPlus]
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.tables
    WHERE name = 'trnLessonProgress'
      AND schema_id = SCHEMA_ID('learning')
)
BEGIN
    CREATE TABLE [learning].[trnLessonProgress]
    (
        [intLessonProgressID] INT IDENTITY(1,1) NOT NULL,
        [intUserID] UNIQUEIDENTIFIER NOT NULL,
        [intLessonID] INT NOT NULL,
        [flagCompleted] BIT NOT NULL DEFAULT ((0)),
        [intWatchedDurationMinutes] INT NOT NULL DEFAULT ((0)),
        [dtCompleted] DATETIME2(7) NULL,
        [dtCreated] DATETIME2(7) NOT NULL DEFAULT (SYSUTCDATETIME()),
        [dtLastModified] DATETIME2(7) NULL,

        CONSTRAINT PK_trnLessonProgress
            PRIMARY KEY ([intLessonProgressID]),

        CONSTRAINT FK_trnLessonProgress_mstUsers
            FOREIGN KEY ([intUserID])
            REFERENCES [auth].[mstUsers] ([intUserID]),

        CONSTRAINT FK_trnLessonProgress_mstLessons
            FOREIGN KEY ([intLessonID])
            REFERENCES [course].[mstLessons] ([intLessonID]),

        CONSTRAINT UQ_trnLessonProgress_User_Lesson
            UNIQUE ([intUserID], [intLessonID])
    )
END
GO
USE [ELearningPlus]
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.tables
    WHERE name = 'trnCourseProgress'
      AND schema_id = SCHEMA_ID('learning')
)
BEGIN
    CREATE TABLE [learning].[trnCourseProgress]
    (
        [intCourseProgressID] INT IDENTITY(1,1) NOT NULL,
        [intUserID] UNIQUEIDENTIFIER NOT NULL,
        [intCourseID] INT NOT NULL,
        [intCompletedLessons] INT NOT NULL DEFAULT ((0)),
        [intTotalLessons] INT NOT NULL DEFAULT ((0)),
        [decCompletionPercentage] DECIMAL(5,2) NOT NULL DEFAULT ((0)),
        [flagCompleted] BIT NOT NULL DEFAULT ((0)),
        [dtCompleted] DATETIME2(7) NULL,
        [dtCreated] DATETIME2(7) NOT NULL DEFAULT (SYSUTCDATETIME()),
        [dtLastModified] DATETIME2(7) NULL,

        CONSTRAINT PK_trnCourseProgress
            PRIMARY KEY ([intCourseProgressID]),

        CONSTRAINT FK_trnCourseProgress_mstUsers
            FOREIGN KEY ([intUserID])
            REFERENCES [auth].[mstUsers] ([intUserID]),

        CONSTRAINT FK_trnCourseProgress_mstCourses
            FOREIGN KEY ([intCourseID])
            REFERENCES [course].[mstCourses] ([intCourseID]),

        CONSTRAINT UQ_trnCourseProgress_User_Course
            UNIQUE ([intUserID], [intCourseID])
    )
END
GO
USE [ELearningPlus]
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.tables
    WHERE name = 'trnCourseReviews'
      AND schema_id = SCHEMA_ID('learning')
)
BEGIN
    CREATE TABLE [learning].[trnCourseReviews]
    (
        [intReviewID] INT IDENTITY(1,1) NOT NULL,
        [intUserID] UNIQUEIDENTIFIER NOT NULL,
        [intCourseID] INT NOT NULL,
        [intRating] INT NOT NULL,
        [txtReview] NVARCHAR(1000) NULL,
        [dtCreated] DATETIME2(7) NOT NULL DEFAULT (SYSUTCDATETIME()),
        [dtLastModified] DATETIME2(7) NULL,
        [flagActive] BIT NOT NULL DEFAULT ((1)),

        CONSTRAINT PK_trnCourseReviews
            PRIMARY KEY ([intReviewID]),

        CONSTRAINT FK_trnCourseReviews_mstUsers
            FOREIGN KEY ([intUserID])
            REFERENCES [auth].[mstUsers] ([intUserID]),

        CONSTRAINT FK_trnCourseReviews_mstCourses
            FOREIGN KEY ([intCourseID])
            REFERENCES [course].[mstCourses] ([intCourseID]),

        CONSTRAINT UQ_trnCourseReviews_User_Course
            UNIQUE ([intUserID], [intCourseID]),

        CONSTRAINT CK_trnCourseReviews_Rating
            CHECK ([intRating] BETWEEN 1 AND 5)
    )
END
GO
USE [ELearningPlus]
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.tables
    WHERE name = 'trnDoubtReplies'
      AND schema_id = SCHEMA_ID('discussion')
)
BEGIN
    CREATE TABLE [discussion].[trnDoubtReplies]
    (
        [intDoubtReplyID] INT IDENTITY(1,1) NOT NULL,
        [intDoubtID] INT NOT NULL,
        [intUserID] UNIQUEIDENTIFIER NOT NULL,
        [txtReply] NVARCHAR(MAX) NOT NULL,
        [dtCreated] DATETIME2(7) NOT NULL DEFAULT (SYSUTCDATETIME()),
        [dtLastModified] DATETIME2(7) NULL,
        [flagActive] BIT NOT NULL DEFAULT ((1)),

        CONSTRAINT PK_trnDoubtReplies
            PRIMARY KEY ([intDoubtReplyID]),

        CONSTRAINT FK_trnDoubtReplies_trnDoubts
            FOREIGN KEY ([intDoubtID])
            REFERENCES [discussion].[trnDoubts] ([intDoubtID]),

        CONSTRAINT FK_trnDoubtReplies_mstUsers
            FOREIGN KEY ([intUserID])
            REFERENCES [auth].[mstUsers] ([intUserID])
    )
END
GO