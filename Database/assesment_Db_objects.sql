USE [ELearningPlus]
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.tables
    WHERE name = 'mstQuizzes'
      AND schema_id = SCHEMA_ID('assessment')
)
BEGIN
    CREATE TABLE [assessment].[mstQuizzes]
    (
        [intQuizID] INT IDENTITY(1,1) NOT NULL,
        [intCourseID] INT NOT NULL,
        [txtQuizTitle] NVARCHAR(150) NOT NULL,
        [txtDescription] NVARCHAR(500) NULL,
        [intTotalMarks] INT NOT NULL,
        [intPassingMarks] INT NOT NULL,
        [intDurationMinutes] INT NOT NULL,
        [dtCreated] DATETIME2(7) NOT NULL DEFAULT (SYSUTCDATETIME()),
        [txtCreatedBy] NVARCHAR(50) NOT NULL,
        [dtLastModified] DATETIME2(7) NULL,
        [txtLastModifiedBy] NVARCHAR(50) NULL,
        [flagActive] BIT NOT NULL DEFAULT ((1)),

        CONSTRAINT PK_mstQuizzes
            PRIMARY KEY ([intQuizID]),

        CONSTRAINT FK_mstQuizzes_mstCourses
            FOREIGN KEY ([intCourseID])
            REFERENCES [course].[mstCourses] ([intCourseID]),

        CONSTRAINT CK_mstQuizzes_Marks
            CHECK (
                [intTotalMarks] > 0
                AND [intPassingMarks] >= 0
                AND [intPassingMarks] <= [intTotalMarks]
            ),

        CONSTRAINT CK_mstQuizzes_Duration
            CHECK ([intDurationMinutes] > 0)
    )
END
GO
USE [ELearningPlus]
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.tables
    WHERE name = 'mstQuestions'
      AND schema_id = SCHEMA_ID('assessment')
)
BEGIN
    CREATE TABLE [assessment].[mstQuestions]
    (
        [intQuestionID] INT IDENTITY(1,1) NOT NULL,
        [intQuizID] INT NOT NULL,
        [txtQuestionText] NVARCHAR(MAX) NOT NULL,
        [txtQuestionType] NVARCHAR(20) NOT NULL,
        [intMarks] INT NOT NULL,
        [intSequenceNo] INT NOT NULL,
        [dtCreated] DATETIME2(7) NOT NULL DEFAULT (SYSUTCDATETIME()),
        [txtCreatedBy] NVARCHAR(50) NOT NULL,
        [dtLastModified] DATETIME2(7) NULL,
        [txtLastModifiedBy] NVARCHAR(50) NULL,
        [flagActive] BIT NOT NULL DEFAULT ((1)),

        CONSTRAINT PK_mstQuestions
            PRIMARY KEY ([intQuestionID]),

        CONSTRAINT FK_mstQuestions_mstQuizzes
            FOREIGN KEY ([intQuizID])
            REFERENCES [assessment].[mstQuizzes] ([intQuizID]),

        CONSTRAINT CK_mstQuestions_Marks
            CHECK ([intMarks] > 0)
    )
END
GO
USE [ELearningPlus]
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.tables
    WHERE name = 'mstQuestionOptions'
      AND schema_id = SCHEMA_ID('assessment')
)
BEGIN
    CREATE TABLE [assessment].[mstQuestionOptions]
    (
        [intOptionID] INT IDENTITY(1,1) NOT NULL,
        [intQuestionID] INT NOT NULL,
        [txtOptionText] NVARCHAR(500) NOT NULL,
        [flagCorrect] BIT NOT NULL DEFAULT ((0)),
        [intSequenceNo] INT NOT NULL,
        [dtCreated] DATETIME2(7) NOT NULL DEFAULT (SYSUTCDATETIME()),
        [txtCreatedBy] NVARCHAR(50) NOT NULL,
        [flagActive] BIT NOT NULL DEFAULT ((1)),

        CONSTRAINT PK_mstQuestionOptions
            PRIMARY KEY ([intOptionID]),

        CONSTRAINT FK_mstQuestionOptions_mstQuestions
            FOREIGN KEY ([intQuestionID])
            REFERENCES [assessment].[mstQuestions] ([intQuestionID])
    )
END
GO
USE [ELearningPlus]
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.tables
    WHERE name = 'trnQuizAttempts'
      AND schema_id = SCHEMA_ID('assessment')
)
BEGIN
    CREATE TABLE [assessment].[trnQuizAttempts]
    (
        [intQuizAttemptID] INT IDENTITY(1,1) NOT NULL,
        [intQuizID] INT NOT NULL,
        [intUserID] UNIQUEIDENTIFIER NOT NULL,
        [dtStartedAt] DATETIME2(7) NOT NULL DEFAULT (SYSUTCDATETIME()),
        [dtSubmittedAt] DATETIME2(7) NULL,
        [intObtainedMarks] INT NOT NULL DEFAULT ((0)),
        [flagPassed] BIT NOT NULL DEFAULT ((0)),
        [txtAttemptStatus] NVARCHAR(20) NOT NULL DEFAULT ('InProgress'),
        [dtCreated] DATETIME2(7) NOT NULL DEFAULT (SYSUTCDATETIME()),

        CONSTRAINT PK_trnQuizAttempts
            PRIMARY KEY ([intQuizAttemptID]),

        CONSTRAINT FK_trnQuizAttempts_mstQuizzes
            FOREIGN KEY ([intQuizID])
            REFERENCES [assessment].[mstQuizzes] ([intQuizID]),

        CONSTRAINT FK_trnQuizAttempts_mstUsers
            FOREIGN KEY ([intUserID])
            REFERENCES [auth].[mstUsers] ([intUserID])
    )
END
GO
USE [ELearningPlus]
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.tables
    WHERE name = 'trnQuizAnswers'
      AND schema_id = SCHEMA_ID('assessment')
)
BEGIN
    CREATE TABLE [assessment].[trnQuizAnswers]
    (
        [intQuizAnswerID] INT IDENTITY(1,1) NOT NULL,
        [intQuizAttemptID] INT NOT NULL,
        [intQuestionID] INT NOT NULL,
        [intOptionID] INT NULL,
        [txtAnswerText] NVARCHAR(MAX) NULL,
        [flagCorrect] BIT NULL,
        [intMarksAwarded] INT NOT NULL DEFAULT ((0)),
        [dtCreated] DATETIME2(7) NOT NULL DEFAULT (SYSUTCDATETIME()),
        [dtLastModified] DATETIME2(7) NULL,

        CONSTRAINT PK_trnQuizAnswers
            PRIMARY KEY ([intQuizAnswerID]),

        CONSTRAINT FK_trnQuizAnswers_trnQuizAttempts
            FOREIGN KEY ([intQuizAttemptID])
            REFERENCES [assessment].[trnQuizAttempts] ([intQuizAttemptID]),

        CONSTRAINT FK_trnQuizAnswers_mstQuestions
            FOREIGN KEY ([intQuestionID])
            REFERENCES [assessment].[mstQuestions] ([intQuestionID]),

        CONSTRAINT FK_trnQuizAnswers_mstQuestionOptions
            FOREIGN KEY ([intOptionID])
            REFERENCES [assessment].[mstQuestionOptions] ([intOptionID])
    )
END
GO