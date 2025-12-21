# CollabTask 容器化部署和测试指南

## 🚀 快速开始

### 一键部署和测试

```bash
# 运行一键部署和测试脚本
./scripts/deploy-and-test.sh
```

这个脚本会自动：
1. 停止现有容器
2. 构建Docker镜像
3. 启动所有服务
4. 初始化数据库
5. 运行API测试

## 📦 手动部署步骤

### 1. 启动所有服务

```bash
docker-compose up -d
```

### 2. 等待服务就绪

```bash
# 等待SQL Server启动（约30-60秒）
sleep 60

# 检查服务状态
docker-compose ps
```

### 3. 初始化数据库

```bash
# 复制初始化脚本到容器
docker cp database/init.sql collabtask-sqlserver:/tmp/init.sql

# 执行初始化脚本
docker exec -i collabtask-sqlserver /opt/mssql-tools18/bin/sqlcmd \
  -S localhost -U sa -P YourStrong@Passw0rd -C -i /tmp/init.sql
```

### 4. 验证服务

```bash
# 检查所有服务健康状态
curl http://localhost:5100/health
curl http://localhost:5001/health
curl http://localhost:5002/health
curl http://localhost:5003/health
curl http://localhost:5004/health
```

## 🧪 API测试

### 方式1: Python测试脚本（推荐）

```bash
# 安装依赖
pip install requests

# 运行测试
python3 scripts/api-test.py
```

### 方式2: Bash测试脚本

```bash
bash scripts/api-test.sh
```

### 方式3: Postman集合

1. 导入 `docs/CollabTask-API-Tests.postman_collection.json` 到Postman
2. 设置环境变量（base_url等）
3. 运行集合

## 📊 测试覆盖

测试脚本覆盖以下场景：

### Identity Service (8个测试)
- ✅ 用户注册
- ✅ 用户登录
- ✅ 获取用户信息
- ✅ 验证用户
- ✅ 刷新令牌
- ✅ 获取当前用户
- ✅ 更新当前用户
- ✅ 修改密码

### Todo Service (11个测试)
- ✅ 创建Todo
- ✅ 获取Todo列表
- ✅ 获取Todo详情
- ✅ 更新Todo
- ✅ 删除Todo
- ✅ 按状态过滤
- ✅ 按优先级过滤
- ✅ 按日期范围过滤
- ✅ 按团队过滤
- ✅ 排序功能
- ✅ 共享Todo列表

### Team Service (10个测试)
- ✅ 创建团队
- ✅ 获取团队列表
- ✅ 获取用户团队
- ✅ 获取团队详情
- ✅ 更新团队信息
- ✅ 删除团队
- ✅ 获取成员列表
- ✅ 添加成员
- ✅ 更新成员角色
- ✅ 移除成员

### Notification Service (9个测试)
- ✅ 创建通知
- ✅ 获取通知列表
- ✅ 获取未读数量
- ✅ 按已读状态过滤
- ✅ 标记为已读
- ✅ 标记所有为已读
- ✅ 删除通知
- ✅ 创建多个通知
- ✅ 验证未读数量

### 错误场景 (5个测试)
- ✅ 无效认证令牌
- ✅ 不存在的资源
- ✅ 无效请求数据
- ✅ 重复注册
- ✅ 权限验证

### 集成场景 (1个测试)
- ✅ 完整工作流测试

**总计：44个测试场景**

## 🔍 服务访问地址

- **API Gateway**: http://localhost:5100
- **Identity Service**: http://localhost:5001
- **Todo Service**: http://localhost:5002
- **Team Service**: http://localhost:5003
- **Notification Service**: http://localhost:5004
- **Consul UI**: http://localhost:8500
- **Jaeger UI**: http://localhost:16686
- **RabbitMQ Management**: http://localhost:15672 (admin/admin123)

## 📝 Swagger文档

- **API Gateway**: http://localhost:5100/swagger
- **Identity Service**: http://localhost:5001/swagger
- **Todo Service**: http://localhost:5002/swagger
- **Team Service**: http://localhost:5003/swagger
- **Notification Service**: http://localhost:5004/swagger

## 🛠️ 常用命令

```bash
# 查看所有服务日志
docker-compose logs -f

# 查看特定服务日志
docker-compose logs -f identity-service

# 重启服务
docker-compose restart identity-service

# 停止所有服务
docker-compose down

# 停止并删除数据卷
docker-compose down -v

# 重建特定服务
docker-compose up -d --build identity-service
```

## 📋 测试结果示例

运行测试后，会看到类似输出：

```
==========================================
  CollabTask API 全量全场景测试
==========================================
Base URL: http://localhost:5100
开始时间: 2025-01-27 10:00:00

[TEST 1] API Gateway 健康检查
  ✓ PASS

[TEST 2] Identity Service 健康检查
  ✓ PASS

...

==========================================
  测试完成
==========================================
总测试数: 44
通过: 44
失败: 0
结束时间: 2025-01-27 10:05:00

✓ 所有测试通过！
```

## ⚠️ 注意事项

1. **首次启动**: SQL Server需要30-60秒启动时间
2. **内存要求**: 建议至少4GB可用内存
3. **端口占用**: 确保端口5100, 5001-5004, 1433, 8500, 16686未被占用
4. **数据持久化**: 数据库数据存储在Docker volume中

## 🐛 故障排除

### 服务无法启动

```bash
# 查看详细日志
docker-compose logs [service-name]

# 检查端口占用
lsof -i :5100
```

### 数据库连接失败

```bash
# 检查SQL Server状态
docker exec collabtask-sqlserver /opt/mssql-tools18/bin/sqlcmd \
  -S localhost -U sa -P YourStrong@Passw0rd -C -Q "SELECT @@VERSION"
```

### Consul服务发现失败

```bash
# 检查Consul
curl http://localhost:8500/v1/status/leader
curl http://localhost:8500/v1/agent/services
```
