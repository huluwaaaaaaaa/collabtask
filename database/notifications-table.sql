-- =============================================
-- Notification Service 表
-- =============================================

-- Notification Schema
IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = 'Notification')
BEGIN
    EXEC('CREATE SCHEMA Notification');
END
GO

-- Notifications 表
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Notification].[Notifications]') AND type in (N'U'))
BEGIN
    CREATE TABLE [Notification].[Notifications] (
        [Id] UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID(),
        [UserId] UNIQUEIDENTIFIER NOT NULL,
        [Title] NVARCHAR(200) NOT NULL,
        [Message] NVARCHAR(MAX) NOT NULL,
        [Type] NVARCHAR(50) NOT NULL,  -- Info, Warning, Error, Success
        [IsRead] BIT NOT NULL DEFAULT 0,
        [ReadAt] DATETIME2 NULL,
        [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        
        CONSTRAINT [PK_Notifications] PRIMARY KEY CLUSTERED ([Id] ASC),
        CONSTRAINT [FK_Notifications_Users] FOREIGN KEY ([UserId]) 
            REFERENCES [Identity].[Users] ([Id]) 
            ON DELETE CASCADE
    );
    
    -- 创建索引
    CREATE NONCLUSTERED INDEX [IX_Notifications_UserId] 
        ON [Notification].[Notifications] ([UserId] ASC);
    
    CREATE NONCLUSTERED INDEX [IX_Notifications_IsRead] 
        ON [Notification].[Notifications] ([IsRead] ASC);
    
    CREATE NONCLUSTERED INDEX [IX_Notifications_CreatedAt] 
        ON [Notification].[Notifications] ([CreatedAt] ASC);
    
    CREATE NONCLUSTERED INDEX [IX_Notifications_UserId_IsRead] 
        ON [Notification].[Notifications] ([UserId] ASC, [IsRead] ASC);
END
GO
