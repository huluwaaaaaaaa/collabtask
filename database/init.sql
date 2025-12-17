-- =============================================
-- CollabTask 数据库初始化脚本
-- 数据库: CollabTaskDb
-- 版本: 1.0
-- 创建日期: 2024
-- =============================================

USE master;
GO

-- 如果数据库已存在，删除它（仅用于开发环境）
IF EXISTS (SELECT name FROM sys.databases WHERE name = 'CollabTaskDb')
BEGIN
    ALTER DATABASE CollabTaskDb SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE CollabTaskDb;
END
GO

-- 创建数据库
CREATE DATABASE CollabTaskDb
ON 
( NAME = 'CollabTaskDb',
  FILENAME = '/var/opt/mssql/data/CollabTaskDb.mdf',
  SIZE = 100MB,
  MAXSIZE = 1GB,
  FILEGROWTH = 10MB )
LOG ON 
( NAME = 'CollabTaskDb_Log',
  FILENAME = '/var/opt/mssql/data/CollabTaskDb_Log.ldf',
  SIZE = 10MB,
  MAXSIZE = 100MB,
  FILEGROWTH = 5MB );
GO

USE CollabTaskDb;
GO

-- =============================================
-- 创建 Schema
-- =============================================

-- Identity Schema
IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = 'Identity')
BEGIN
    EXEC('CREATE SCHEMA Identity');
END
GO

-- Todo Schema
IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = 'Todo')
BEGIN
    EXEC('CREATE SCHEMA Todo');
END
GO

-- Team Schema
IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = 'Team')
BEGIN
    EXEC('CREATE SCHEMA Team');
END
GO

-- =============================================
-- Identity Service 表
-- =============================================

-- Users 表
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Identity].[Users]') AND type in (N'U'))
BEGIN
    CREATE TABLE [Identity].[Users] (
        [Id] UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID(),
        [Username] NVARCHAR(100) NOT NULL,
        [Email] NVARCHAR(255) NOT NULL,
        [PasswordHash] NVARCHAR(MAX) NOT NULL,
        [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        
        CONSTRAINT [PK_Users] PRIMARY KEY CLUSTERED ([Id] ASC)
    );
    
    -- 创建唯一索引
    CREATE UNIQUE NONCLUSTERED INDEX [IX_Users_Username] 
        ON [Identity].[Users] ([Username] ASC);
    
    CREATE UNIQUE NONCLUSTERED INDEX [IX_Users_Email] 
        ON [Identity].[Users] ([Email] ASC);
    
    -- 创建时间索引
    CREATE NONCLUSTERED INDEX [IX_Users_CreatedAt] 
        ON [Identity].[Users] ([CreatedAt] ASC);
END
GO

-- Roles 表
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Identity].[Roles]') AND type in (N'U'))
BEGIN
    CREATE TABLE [Identity].[Roles] (
        [Id] UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID(),
        [Name] NVARCHAR(50) NOT NULL,
        [Description] NVARCHAR(255) NULL,
        [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        
        CONSTRAINT [PK_Roles] PRIMARY KEY CLUSTERED ([Id] ASC)
    );
    
    -- 创建唯一索引
    CREATE UNIQUE NONCLUSTERED INDEX [IX_Roles_Name] 
        ON [Identity].[Roles] ([Name] ASC);
END
GO

-- UserRoles 表（多对多关系）
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Identity].[UserRoles]') AND type in (N'U'))
BEGIN
    CREATE TABLE [Identity].[UserRoles] (
        [UserId] UNIQUEIDENTIFIER NOT NULL,
        [RoleId] UNIQUEIDENTIFIER NOT NULL,
        [AssignedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        
        CONSTRAINT [PK_UserRoles] PRIMARY KEY CLUSTERED ([UserId] ASC, [RoleId] ASC),
        CONSTRAINT [FK_UserRoles_Users] FOREIGN KEY ([UserId]) 
            REFERENCES [Identity].[Users] ([Id]) 
            ON DELETE CASCADE,
        CONSTRAINT [FK_UserRoles_Roles] FOREIGN KEY ([RoleId]) 
            REFERENCES [Identity].[Roles] ([Id]) 
            ON DELETE CASCADE
    );
    
    -- 创建索引
    CREATE NONCLUSTERED INDEX [IX_UserRoles_RoleId] 
        ON [Identity].[UserRoles] ([RoleId] ASC);
END
GO

-- =============================================
-- Todo Service 表
-- =============================================

-- Todos 表
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Todo].[Todos]') AND type in (N'U'))
BEGIN
    CREATE TABLE [Todo].[Todos] (
        [Id] UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID(),
        [Name] NVARCHAR(200) NOT NULL,
        [Description] NVARCHAR(MAX) NULL,
        [DueDate] DATETIME2 NULL,
        [Status] INT NOT NULL DEFAULT 0,  -- 0: NotStarted, 1: InProgress, 2: Completed
        [Priority] INT NULL,              -- 0: Low, 1: Medium, 2: High
        [Tags] NVARCHAR(MAX) NULL,         -- JSON 格式存储标签数组
        [UserId] UNIQUEIDENTIFIER NOT NULL,
        [TeamId] UNIQUEIDENTIFIER NULL,
        [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        
        CONSTRAINT [PK_Todos] PRIMARY KEY CLUSTERED ([Id] ASC),
        CONSTRAINT [FK_Todos_Users] FOREIGN KEY ([UserId]) 
            REFERENCES [Identity].[Users] ([Id]) 
            ON DELETE NO ACTION
    );
    
    -- 创建索引
    CREATE NONCLUSTERED INDEX [IX_Todos_UserId] 
        ON [Todo].[Todos] ([UserId] ASC);
    
    CREATE NONCLUSTERED INDEX [IX_Todos_Status] 
        ON [Todo].[Todos] ([Status] ASC);
    
    CREATE NONCLUSTERED INDEX [IX_Todos_DueDate] 
        ON [Todo].[Todos] ([DueDate] ASC);
    
    CREATE NONCLUSTERED INDEX [IX_Todos_CreatedAt] 
        ON [Todo].[Todos] ([CreatedAt] ASC);
    
    -- 如果实现团队功能，创建 TeamId 索引
    CREATE NONCLUSTERED INDEX [IX_Todos_TeamId] 
        ON [Todo].[Todos] ([TeamId] ASC)
        WHERE [TeamId] IS NOT NULL;
    
    -- 复合索引：用户 + 状态（常用查询）
    CREATE NONCLUSTERED INDEX [IX_Todos_UserId_Status] 
        ON [Todo].[Todos] ([UserId] ASC, [Status] ASC);
    
    -- 复合索引：用户 + 截止日期（常用查询）
    CREATE NONCLUSTERED INDEX [IX_Todos_UserId_DueDate] 
        ON [Todo].[Todos] ([UserId] ASC, [DueDate] ASC)
        WHERE [DueDate] IS NOT NULL;
END
GO

-- =============================================
-- Team Service 表（Nice-to-have）
-- =============================================

-- Teams 表
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Team].[Teams]') AND type in (N'U'))
BEGIN
    CREATE TABLE [Team].[Teams] (
        [Id] UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID(),
        [Name] NVARCHAR(200) NOT NULL,
        [Description] NVARCHAR(MAX) NULL,
        [OwnerId] UNIQUEIDENTIFIER NOT NULL,
        [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        
        CONSTRAINT [PK_Teams] PRIMARY KEY CLUSTERED ([Id] ASC),
        CONSTRAINT [FK_Teams_Users] FOREIGN KEY ([OwnerId]) 
            REFERENCES [Identity].[Users] ([Id]) 
            ON DELETE NO ACTION
    );
    
    -- 创建索引
    CREATE NONCLUSTERED INDEX [IX_Teams_OwnerId] 
        ON [Team].[Teams] ([OwnerId] ASC);
    
    CREATE NONCLUSTERED INDEX [IX_Teams_CreatedAt] 
        ON [Team].[Teams] ([CreatedAt] ASC);
END
GO

-- TeamMembers 表
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Team].[TeamMembers]') AND type in (N'U'))
BEGIN
    CREATE TABLE [Team].[TeamMembers] (
        [TeamId] UNIQUEIDENTIFIER NOT NULL,
        [UserId] UNIQUEIDENTIFIER NOT NULL,
        [Role] NVARCHAR(20) NOT NULL,  -- Owner, Admin, Member
        [JoinedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        
        CONSTRAINT [PK_TeamMembers] PRIMARY KEY CLUSTERED ([TeamId] ASC, [UserId] ASC),
        CONSTRAINT [FK_TeamMembers_Teams] FOREIGN KEY ([TeamId]) 
            REFERENCES [Team].[Teams] ([Id]) 
            ON DELETE CASCADE,
        CONSTRAINT [FK_TeamMembers_Users] FOREIGN KEY ([UserId]) 
            REFERENCES [Identity].[Users] ([Id]) 
            ON DELETE CASCADE,
        CONSTRAINT [CK_TeamMembers_Role] CHECK ([Role] IN ('Owner', 'Admin', 'Member'))
    );
    
    -- 创建索引
    CREATE NONCLUSTERED INDEX [IX_TeamMembers_UserId] 
        ON [Team].[TeamMembers] ([UserId] ASC);
    
    CREATE NONCLUSTERED INDEX [IX_TeamMembers_Role] 
        ON [Team].[TeamMembers] ([Role] ASC);
END
GO

-- 添加 Todo.Todos 表的 TeamId 外键（在 Teams 表创建之后）
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Todos_Teams')
BEGIN
    ALTER TABLE [Todo].[Todos]
    ADD CONSTRAINT [FK_Todos_Teams] FOREIGN KEY ([TeamId]) 
        REFERENCES [Team].[Teams] ([Id]) 
        ON DELETE NO ACTION;
END
GO

-- =============================================
-- 初始化数据
-- =============================================

-- 插入默认角色
IF NOT EXISTS (SELECT * FROM [Identity].[Roles] WHERE [Name] = 'Admin')
BEGIN
    INSERT INTO [Identity].[Roles] ([Id], [Name], [Description])
    VALUES (NEWID(), 'Admin', 'Administrator role with full access');
END
GO

IF NOT EXISTS (SELECT * FROM [Identity].[Roles] WHERE [Name] = 'User')
BEGIN
    INSERT INTO [Identity].[Roles] ([Id], [Name], [Description])
    VALUES (NEWID(), 'User', 'Standard user role');
END
GO

IF NOT EXISTS (SELECT * FROM [Identity].[Roles] WHERE [Name] = 'Guest')
BEGIN
    INSERT INTO [Identity].[Roles] ([Id], [Name], [Description])
    VALUES (NEWID(), 'Guest', 'Guest user with limited access');
END
GO


-- =============================================
-- 完成
-- =============================================

PRINT '数据库初始化完成！';
PRINT '数据库名称: CollabTaskDb';
PRINT 'Schema: Identity, Todo, Team';
PRINT '表已创建并配置索引和外键约束';
GO
