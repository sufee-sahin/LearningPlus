USE [ELearningPlus]
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.tables
    WHERE name = 'trnDoubts'
      AND schema_id = SCHEMA_ID('discussion')
)
BEGIN
    CREATE TABLE [discussion].[trnDoubts]
    (
        [intDoubtID] INT IDENTITY(1,1) NOT NULL,
        [intUserID] UNIQUEIDENTIFIER NOT NULL,
        [intCourseID] INT NOT NULL,
        [intLessonID] INT NULL,
        [txtDoubtTitle] NVARCHAR(200) NOT NULL,
        [txtDoubtDescription] NVARCHAR(MAX) NOT NULL,
        [txtDoubtStatus] NVARCHAR(20) NOT NULL DEFAULT ('Open'),
        [dtCreated] DATETIME2(7) NOT NULL DEFAULT (SYSUTCDATETIME()),
        [dtLastModified] DATETIME2(7) NULL,
        [flagActive] BIT NOT NULL DEFAULT ((1)),

        CONSTRAINT PK_trnDoubts
            PRIMARY KEY ([intDoubtID]),

        CONSTRAINT FK_trnDoubts_mstUsers
            FOREIGN KEY ([intUserID])
            REFERENCES [auth].[mstUsers] ([intUserID]),

        CONSTRAINT FK_trnDoubts_mstCourses
            FOREIGN KEY ([intCourseID])
            REFERENCES [course].[mstCourses] ([intCourseID]),

        CONSTRAINT FK_trnDoubts_mstLessons
            FOREIGN KEY ([intLessonID])
            REFERENCES [course].[mstLessons] ([intLessonID])
    )
END
GO