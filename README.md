# CollabTask - 协作任务管理系统

基于 .NET 8 和微服务架构的 TODO 列表 API 应用。

## 📚 文档和脚本

- 📖 [文档目录](docs/README.md) - 所有项目文档
- 🔧 [脚本目录](scripts/README.md) - 所有执行脚本
- 🗄️ [数据库脚本](database/README.md) - 数据库相关脚本

## 🏗️ 项目架构

本项目采用**微服务架构**，包含以下服务：

1. **API Gateway** (Port 5000) - API 网关，统一入口
2. **Identity Service** (Port 5001) - 身份认证和授权服务
3. **Todo Service** (Port 5002) - TODO 管理服务（核心服务）
4. **Team Service** (Port 5003) - 团队管理服务（待实现）
5. **Notification Service** (Port 5004) - 通知服务（待实现）

## 📋 前置要求

- .NET 8 SDK
- SQL Server 2019+ 或 Docker（用于运行 SQL Server）
- Docker Desktop（可选，用于运行 SQL Server）

## 🚀 快速开始

### 1. 启动数据库

#### 方式 A: 使用 Docker（推荐）

```bash
# 启动 SQL Server
docker-compose up -d sqlserver

# 等待数据库启动（约30秒）
sleep 30

# 初始化数据库
docker exec -i collabtask-sqlserver /opt/mssql-tools/bin/sqlcmd \
  -S localhost -U sa -P YourStrong@Passw0rd \
  -i /tmp/init.sql
```

#### 方式 B: 使用本地 SQL Server

1. 确保 SQL Server 正在运行
2. 执行 `database/init.sql` 脚本初始化数据库

### 2. 启动服务

#### 方式 A: 使用启动脚本（推荐）

```bash
./start-services.sh
```

#### 方式 B: 手动启动

**终端 1 - Identity Service:**
```bash
cd CollabTask.Identity.Service/CollabTask.Identity.API
dotnet run --urls "http://localhost:5001"
```

**终端 2 - Todo Service:**
```bash
cd CollabTask.Todo.Service/CollabTask.Todo.API
dotnet run --urls "http://localhost:5002"
```

**终端 3 - API Gateway:**
```bash
cd CollabTask.API.Gateway
dotnet run --urls "http://localhost:5000"
```

### 3. 验证服务

访问以下地址验证服务是否正常运行：

- **API Gateway**: http://localhost:5000/health
- **Identity Service**: http://localhost:5001/health
- **Todo Service**: http://localhost:5002/health

## 📚 API 文档

启动服务后，访问 Swagger 文档：

- **API Gateway**: http://localhost:5000/swagger
- **Identity Service**: http://localhost:5001/swagger
- **Todo Service**: http://localhost:5002/swagger

## 🔐 测试账号

执行 `database/seed-data.sql` 后，可以使用以下测试账号：

- `admin@collabtask.com` / `Password123!` (Admin 角色)
- `user1@collabtask.com` / `Password123!` (User 角色)
- `user2@collabtask.com` / `Password123!` (User 角色)

## 📖 API 使用示例

### 1. 用户注册

```bash
curl -X POST http://localhost:5000/api/identity/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "username": "testuser",
    "email": "test@example.com",
    "password": "Password123!"
  }'
```

### 2. 用户登录

```bash
curl -X POST http://localhost:5000/api/identity/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "username": "testuser",
    "password": "Password123!"
  }'
```

### 3. 创建 TODO（需要认证）

```bash
curl -X POST http://localhost:5000/api/todos \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer YOUR_ACCESS_TOKEN" \
  -d '{
    "name": "完成项目文档",
    "description": "编写项目README和API文档",
    "dueDate": "2024-12-31T23:59:59Z"
  }'
```

### 4. 获取 TODO 列表

```bash
curl -X GET "http://localhost:5000/api/todos?page=1&pageSize=20" \
  -H "Authorization: Bearer YOUR_ACCESS_TOKEN"
```

## 🛠️ 开发

### 项目结构

```
collabtask/
├── CollabTask.API.Gateway/          # API 网关
├── CollabTask.Identity.Service/     # 身份认证服务
├── CollabTask.Todo.Service/         # TODO 服务
├── CollabTask.Team.Service/         # 团队服务（待实现）
├── CollabTask.Notification.Service/ # 通知服务（待实现）
├── CollabTask.Shared/               # 共享库
├── database/                        # 数据库脚本
└── tests/                           # 测试项目
```

### 构建项目

```bash
dotnet build CollabTask.sln
```

### 运行测试

```bash
dotnet test CollabTask.sln
```

## 📝 配置说明

### 数据库连接字符串

默认配置（可在 `appsettings.json` 中修改）：
```
Server=localhost,1433;Database=CollabTaskDb;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=True
```

### JWT 配置

Identity Service 的 JWT 配置在 `CollabTask.Identity.Service/CollabTask.Identity.API/appsettings.json`：

```json
{
  "Jwt": {
    "Secret": "YourSuperSecretKeyForJWTTokenGenerationThatShouldBeAtLeast32CharactersLong!",
    "Issuer": "CollabTask.Identity",
    "Audience": "CollabTask.API",
    "AccessTokenExpirationMinutes": "15"
  }
}
```

## 🐛 故障排除

### 数据库连接失败

1. 确保 SQL Server 正在运行
2. 检查连接字符串配置
3. 验证数据库是否已初始化（执行 `database/init.sql`）

### 端口被占用

如果端口被占用，可以修改 `Properties/launchSettings.json` 中的端口配置。

### 服务启动失败

1. 检查日志文件：`logs/*.log`
2. 确保所有 NuGet 包已还原：`dotnet restore`
3. 检查数据库连接

## 📄 许可证

本项目为演示项目。
