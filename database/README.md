# 数据库脚本目录

本目录包含了 CollabTask 项目的所有数据库相关脚本。

## 📁 文件说明

### `init.sql`
数据库初始化脚本，包含：
- 数据库创建
- 表结构定义
- 索引创建
- 基础约束

### `seed-data.sql`
种子数据脚本，包含：
- 测试用户数据
- 示例 TODO 数据
- 其他基础数据

### `cleanup.sql`
清理脚本，用于：
- 删除测试数据
- 重置数据库状态
- 清理临时数据

## 🚀 使用方法

### 初始化数据库
```bash
# 使用 sqlcmd 执行（SQL Server）
sqlcmd -S localhost -U sa -P YourStrong@Passw0rd -i init.sql

# 或使用 Docker
docker exec -i collabtask-sqlserver sqlcmd -S localhost -U sa -P YourStrong@Passw0rd -i /path/to/init.sql
```

### 导入种子数据
```bash
sqlcmd -S localhost -U sa -P YourStrong@Passw0rd -i seed-data.sql
```

### 清理数据
```bash
sqlcmd -S localhost -U sa -P YourStrong@Passw0rd -i cleanup.sql
```

## ⚠️ 注意事项

1. 执行脚本前请备份数据库
2. 生产环境请谨慎执行清理脚本
3. 确保数据库连接信息正确

## 📚 相关文档

更多数据库相关信息，请参考：
- `docs/database/数据库表结构说明.md`
- `docs/database/数据库连接信息.md`
- `docs/database/SQL-Server-vs-MySQL-差异说明.md`
