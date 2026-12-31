-- =====================================================================
-- Cơ sở dữ liệu: Candidates (ASM7.1 - Quản lý thông tin ứng tuyển)
-- Tương thích hoàn toàn với scriptSQL.sql và bổ sung dữ liệu mẫu cho
-- CandidateSkill và Job để kiểm thử đầy đủ các chức năng.
-- =====================================================================

IF DB_ID(N'Candidates') IS NULL
BEGIN
    CREATE DATABASE [Candidates];
END
GO

USE [Candidates];
GO

-- Xóa bảng cũ nếu đã tồn tại (theo đúng thứ tự khóa ngoại)
IF OBJECT_ID(N'[dbo].[CandidateSkill]', N'U') IS NOT NULL DROP TABLE [dbo].[CandidateSkill];
IF OBJECT_ID(N'[dbo].[Job]', N'U') IS NOT NULL DROP TABLE [dbo].[Job];
IF OBJECT_ID(N'[dbo].[Candidate]', N'U') IS NOT NULL DROP TABLE [dbo].[Candidate];
IF OBJECT_ID(N'[dbo].[Skill]', N'U') IS NOT NULL DROP TABLE [dbo].[Skill];
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[Candidate](
    [CVNo] [int] IDENTITY(1,1) NOT NULL,
    [FullName] [nvarchar](100) NOT NULL,
    [EmailAddress] [nvarchar](100) NOT NULL,
    [WorkExperienceYear] [int] NULL DEFAULT (NULL),
    [ExpectedSalary] [decimal](18, 2) NULL DEFAULT (NULL),
    CONSTRAINT [PK_Candidate] PRIMARY KEY CLUSTERED ([CVNo] ASC),
    CONSTRAINT [UQ_Candidate_EmailAddress] UNIQUE NONCLUSTERED ([EmailAddress] ASC)
);
GO

CREATE TABLE [dbo].[Skill](
    [SkillNo] [int] IDENTITY(1,1) NOT NULL,
    [SkillName] [nvarchar](100) NOT NULL,
    CONSTRAINT [PK_Skill] PRIMARY KEY CLUSTERED ([SkillNo] ASC),
    CONSTRAINT [UQ_Skill_SkillName] UNIQUE NONCLUSTERED ([SkillName] ASC)
);
GO

CREATE TABLE [dbo].[CandidateSkill](
    [CVNo] [int] NOT NULL,
    [SkillNo] [int] NOT NULL,
    CONSTRAINT [PK_CandidateSkill] PRIMARY KEY CLUSTERED ([CVNo] ASC, [SkillNo] ASC),
    CONSTRAINT [FK_CandidateSkill_Candidate] FOREIGN KEY ([CVNo])
        REFERENCES [dbo].[Candidate]([CVNo]) ON DELETE CASCADE,
    CONSTRAINT [FK_CandidateSkill_Skill] FOREIGN KEY ([SkillNo])
        REFERENCES [dbo].[Skill]([SkillNo]) ON DELETE CASCADE
);
GO

CREATE TABLE [dbo].[Job](
    [JobId] [int] IDENTITY(1,1) NOT NULL,
    [JobTitle] [nvarchar](100) NOT NULL,
    [JobDescription] [nvarchar](max) NULL,
    [RequiredSkillId] [int] NOT NULL,
    [RequiredExperience] [int] NOT NULL,
    [RequiredMaxSalary] [decimal](18, 2) NOT NULL,
    CONSTRAINT [PK_Job] PRIMARY KEY CLUSTERED ([JobId] ASC),
    CONSTRAINT [FK_Job_Skill] FOREIGN KEY ([RequiredSkillId])
        REFERENCES [dbo].[Skill]([SkillNo])
);
GO

-- =====================================================================
-- Dữ liệu mẫu bảng Candidate (giữ nguyên từ scriptSQL.sql)
-- =====================================================================
SET IDENTITY_INSERT [dbo].[Candidate] ON;
INSERT INTO [dbo].[Candidate] ([CVNo], [FullName], [EmailAddress], [WorkExperienceYear], [ExpectedSalary]) VALUES
    (0, N'Nguyễn Văn A', N'a@gmail.com', 2, CAST(5000.00 AS Decimal(18, 2))),
    (1, N'Nguyễn Văn B', N'b@gmail.com', 3, CAST(6000.00 AS Decimal(18, 2))),
    (2, N'Nguyễn Văn C', N'c@gmail.com', 5, CAST(6000.00 AS Decimal(18, 2))),
    (3, N'Nguyễn Văn D', N'd@gmail.com', 4, CAST(3000.00 AS Decimal(18, 2))),
    (4, N'Nguyễn Văn E', N'e@gmail.com', NULL, NULL);
SET IDENTITY_INSERT [dbo].[Candidate] OFF;
GO

-- =====================================================================
-- Dữ liệu mẫu bảng Skill (giữ nguyên từ scriptSQL.sql)
-- =====================================================================
SET IDENTITY_INSERT [dbo].[Skill] ON;
INSERT INTO [dbo].[Skill] ([SkillNo], [SkillName]) VALUES
    (9,  N'C#'),
    (10, N'Java'),
    (11, N'Spring Boot (Java)'),
    (12, N'Python'),
    (13, N'HTML, CSS, Javascript'),
    (14, N'AI'),
    (15, N'Data Analysis'),
    (16, N'iOS app development (Swift)'),
    (17, N'Android app development (Kotlin)');
SET IDENTITY_INSERT [dbo].[Skill] OFF;
GO

-- =====================================================================
-- Dữ liệu mẫu bảng CandidateSkill
-- =====================================================================
INSERT INTO [dbo].[CandidateSkill] ([CVNo], [SkillNo]) VALUES
    (0, 9),  -- Nguyễn Văn A: C#
    (0, 11), -- Nguyễn Văn A: Spring Boot (Java)
    (0, 13), -- Nguyễn Văn A: HTML, CSS, Javascript
    (1, 9),  -- Nguyễn Văn B: C#
    (1, 10), -- Nguyễn Văn B: Java
    (2, 12), -- Nguyễn Văn C: Python
    (2, 13), -- Nguyễn Văn C: HTML, CSS, Javascript
    (2, 14), -- Nguyễn Văn C: AI
    (2, 15), -- Nguyễn Văn C: Data Analysis
    (3, 10), -- Nguyễn Văn D: Java
    (3, 11), -- Nguyễn Văn D: Spring Boot (Java)
    (4, 10), -- Nguyễn Văn E: Java
    (4, 12), -- Nguyễn Văn E: Python
    (4, 13); -- Nguyễn Văn E: HTML, CSS, Javascript
GO

-- =====================================================================
-- Dữ liệu mẫu bảng Job
-- =====================================================================
SET IDENTITY_INSERT [dbo].[Job] ON;
INSERT INTO [dbo].[Job] ([JobId], [JobTitle], [JobDescription], [RequiredSkillId], [RequiredExperience], [RequiredMaxSalary]) VALUES
    (1, N'Senior Full Stack Developer C#', N'Lập trình C# và phát triển hệ thống Full Stack .NET', 9, 1, CAST(7000.00 AS Decimal(18, 2))),
    (2, N'Chuyên viên lập trình Web', N'Phát triển giao diện và ứng dụng Web với HTML, CSS, Javascript', 13, 2, CAST(7000.00 AS Decimal(18, 2))),
    (3, N'Java Backend Developer', N'Xây dựng hệ thống Backend và RESTful API với Spring Boot (Java)', 11, 3, CAST(5000.00 AS Decimal(18, 2))),
    (4, N'Python AI Engineer', N'Nghiên cứu và phát triển ứng dụng trí tuệ nhân tạo bằng Python', 12, 3, CAST(6500.00 AS Decimal(18, 2)));
SET IDENTITY_INSERT [dbo].[Job] OFF;
GO
