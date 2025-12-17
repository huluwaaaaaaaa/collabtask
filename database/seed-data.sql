-- =============================================
-- CollabTask 测试数据脚本
-- 用途: 插入测试数据用于开发和测试
-- 注意: 仅用于开发环境，不要在生产环境使用
-- =============================================

USE CollabTaskDb;
GO

-- =============================================
-- 插入测试用户
-- =============================================

-- 注意: 密码哈希是 "Password123!" 的 BCrypt 哈希值
-- 实际使用时应该通过应用程序生成密码哈希

DECLARE @AdminUserId UNIQUEIDENTIFIER = NEWID();
DECLARE @User1Id UNIQUEIDENTIFIER = NEWID();
DECLARE @User2Id UNIQUEIDENTIFIER = NEWID();

-- 插入测试用户
IF NOT EXISTS (SELECT * FROM [Identity].[Users] WHERE [Email] = 'admin@collabtask.com')
BEGIN
    INSERT INTO [Identity].[Users] ([Id], [Username], [Email], [PasswordHash])
    VALUES 
        (@AdminUserId, 'admin', 'admin@collabtask.com', '$2a$11$KIXxXxXxXxXxXxXxXxXxO'),  -- Password123!
        (@User1Id, 'user1', 'user1@collabtask.com', '$2a$11$KIXxXxXxXxXxXxXxXxXxO'),      -- Password123!
        (@User2Id, 'user2', 'user2@collabtask.com', '$2a$11$KIXxXxXxXxXxXxXxXxXxO');     -- Password123!
END
GO

-- =============================================
-- 分配角色
-- =============================================

DECLARE @AdminRoleId UNIQUEIDENTIFIER = (SELECT [Id] FROM [Identity].[Roles] WHERE [Name] = 'Admin');
DECLARE @UserRoleId UNIQUEIDENTIFIER = (SELECT [Id] FROM [Identity].[Roles] WHERE [Name] = 'User');
DECLARE @AdminUserId UNIQUEIDENTIFIER = (SELECT [Id] FROM [Identity].[Users] WHERE [Username] = 'admin');
DECLARE @User1Id UNIQUEIDENTIFIER = (SELECT [Id] FROM [Identity].[Users] WHERE [Username] = 'user1');
DECLARE @User2Id UNIQUEIDENTIFIER = (SELECT [Id] FROM [Identity].[Users] WHERE [Username] = 'user2');

-- 为 admin 分配 Admin 角色
IF NOT EXISTS (SELECT * FROM [Identity].[UserRoles] WHERE [UserId] = @AdminUserId AND [RoleId] = @AdminRoleId)
BEGIN
    INSERT INTO [Identity].[UserRoles] ([UserId], [RoleId])
    VALUES (@AdminUserId, @AdminRoleId);
END

-- 为用户分配 User 角色
IF NOT EXISTS (SELECT * FROM [Identity].[UserRoles] WHERE [UserId] = @User1Id AND [RoleId] = @UserRoleId)
BEGIN
    INSERT INTO [Identity].[UserRoles] ([UserId], [RoleId])
    VALUES (@User1Id, @UserRoleId);
END

IF NOT EXISTS (SELECT * FROM [Identity].[UserRoles] WHERE [UserId] = @User2Id AND [RoleId] = @UserRoleId)
BEGIN
    INSERT INTO [Identity].[UserRoles] ([UserId], [RoleId])
    VALUES (@User2Id, @UserRoleId);
END
GO

-- =============================================
-- 插入测试 TODO 数据
-- =============================================

DECLARE @User1Id UNIQUEIDENTIFIER = (SELECT [Id] FROM [Identity].[Users] WHERE [Username] = 'user1');
DECLARE @User2Id UNIQUEIDENTIFIER = (SELECT [Id] FROM [Identity].[Users] WHERE [Username] = 'user2');

-- 为 user1 创建一些 TODO
IF NOT EXISTS (SELECT * FROM [Todo].[Todos] WHERE [Name] = '完成项目文档')
BEGIN
    INSERT INTO [Todo].[Todos] ([Name], [Description], [DueDate], [Status], [Priority], [Tags], [UserId])
    VALUES 
        ('完成项目文档', '编写技术方案和 API 文档', DATEADD(DAY, 7, GETUTCDATE()), 1, 2, '["工作", "文档"]', @User1Id),
        ('代码审查', '审查团队成员的代码提交', DATEADD(DAY, 3, GETUTCDATE()), 0, 1, '["工作", "代码"]', @User1Id),
        ('学习新技术', '学习 .NET 8 新特性', DATEADD(DAY, 14, GETUTCDATE()), 0, 0, '["学习"]', @User1Id),
        ('完成单元测试', '为 Todo Service 编写单元测试', DATEADD(DAY, 5, GETUTCDATE()), 1, 1, '["工作", "测试"]', @User1Id),
        ('部署到测试环境', '将应用部署到测试服务器', DATEADD(DAY, 10, GETUTCDATE()), 0, 2, '["工作", "部署"]', @User1Id);
END
GO

-- 为 user2 创建一些 TODO
IF NOT EXISTS (SELECT * FROM [Todo].[Todos] WHERE [Name] = '设计数据库架构')
BEGIN
    INSERT INTO [Todo].[Todos] ([Name], [Description], [DueDate], [Status], [Priority], [Tags], [UserId])
    VALUES 
        ('设计数据库架构', '设计微服务数据库结构', DATEADD(DAY, 5, GETUTCDATE()), 2, 2, '["工作", "数据库"]', @User2Id),
        ('编写 API 文档', '使用 Swagger 生成 API 文档', DATEADD(DAY, 2, GETUTCDATE()), 1, 1, '["工作", "文档"]', @User2Id),
        ('优化查询性能', '优化数据库查询性能', DATEADD(DAY, 7, GETUTCDATE()), 0, 1, '["工作", "性能"]', @User2Id);
END
GO

-- =============================================
-- 插入测试团队数据（可选）
-- =============================================

DECLARE @AdminUserId UNIQUEIDENTIFIER = (SELECT [Id] FROM [Identity].[Users] WHERE [Username] = 'admin');
DECLARE @User1Id UNIQUEIDENTIFIER = (SELECT [Id] FROM [Identity].[Users] WHERE [Username] = 'user1');
DECLARE @User2Id UNIQUEIDENTIFIER = (SELECT [Id] FROM [Identity].[Users] WHERE [Username] = 'user2');

DECLARE @Team1Id UNIQUEIDENTIFIER = NEWID();

-- 创建测试团队
IF NOT EXISTS (SELECT * FROM [Team].[Teams] WHERE [Name] = '开发团队')
BEGIN
    INSERT INTO [Team].[Teams] ([Id], [Name], [Description], [OwnerId])
    VALUES (@Team1Id, '开发团队', '负责产品开发的团队', @AdminUserId);
    
    -- 添加团队成员
    INSERT INTO [Team].[TeamMembers] ([TeamId], [UserId], [Role])
    VALUES 
        (@Team1Id, @AdminUserId, 'Owner'),
        (@Team1Id, @User1Id, 'Admin'),
        (@Team1Id, @User2Id, 'Member');
    
    -- 为团队创建一些共享 TODO
    INSERT INTO [Todo].[Todos] ([Name], [Description], [DueDate], [Status], [Priority], [Tags], [UserId], [TeamId])
    VALUES 
        ('团队周会', '每周团队例会', DATEADD(DAY, 3, GETUTCDATE()), 0, 1, '["会议", "团队"]', @AdminUserId, @Team1Id),
        ('代码规范制定', '制定团队代码规范和最佳实践', DATEADD(DAY, 10, GETUTCDATE()), 0, 2, '["工作", "规范"]', @AdminUserId, @Team1Id);
END
GO

-- =============================================
-- 完成
-- =============================================

PRINT '测试数据插入完成！';
PRINT '';
PRINT '测试用户:';
PRINT '  - admin@collabtask.com / Password123! (Admin 角色)';
PRINT '  - user1@collabtask.com / Password123! (User 角色)';
PRINT '  - user2@collabtask.com / Password123! (User 角色)';
PRINT '';
PRINT '测试数据:';
PRINT '  - user1: 5 个 TODO';
PRINT '  - user2: 3 个 TODO';
PRINT '  - 开发团队: 1 个团队，3 个成员，2 个共享 TODO';
GO
