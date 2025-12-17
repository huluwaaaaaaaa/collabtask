-- =============================================
-- CollabTask 数据库清理脚本
-- 用途: 清理测试数据或重置数据库
-- 警告: 此脚本会删除所有数据，仅用于开发环境
-- =============================================

USE CollabTaskDb;
GO

-- =============================================
-- 清理数据（保留表结构）
-- =============================================


-- 删除 TODO 数据
TRUNCATE TABLE [Todo].[Todos];
GO

-- 删除团队成员数据
TRUNCATE TABLE [Team].[TeamMembers];
GO

-- 删除团队数据
TRUNCATE TABLE [Team].[Teams];
GO

-- 删除用户角色关联
TRUNCATE TABLE [Identity].[UserRoles];
GO

-- 删除用户数据
TRUNCATE TABLE [Identity].[Users];
GO

-- 删除角色数据（可选，如果需要保留默认角色则注释掉）
-- TRUNCATE TABLE [Identity].[Roles];
-- GO


-- =============================================
-- 重新插入默认角色（如果被删除了）
-- =============================================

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

PRINT '数据库清理完成！';
PRINT '所有数据已删除，表结构保持不变';
PRINT '默认角色已重新创建';
GO
