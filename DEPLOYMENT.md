# GitHub 提交与 Actions 部署

## 1. 凭据安全要求

不要把 GitHub Token、Unity 密码、Unity 序列号或 Android 签名文件提交到源码仓库。

### GitHub HTTPS Token 权限

建议使用 Fine-grained Personal Access Token：

- 仓库：仅选择目标仓库
- Contents：Read and write
- Workflows：Read and write
- Metadata：Read-only（通常自动包含）

如果使用 Classic Token：

- 勾选 `repo`
- 勾选 `workflow`

Token 只在本机环境变量或安全凭据中使用，不在聊天、源码、日志和工作流文件中明文保存。

## 2. 需要在 GitHub 仓库 Secrets 配置

进入仓库：`Settings > Secrets and variables > Actions > New repository secret`

| Secret 名称 | 用途 |
|---|---|
| `UNITY_EMAIL` | Unity 账号邮箱 |
| `UNITY_PASSWORD` | Unity 账号密码 |
| `UNITY_SERIAL` | Unity Professional / Plus 序列号；个人版优先使用 `UNITY_LICENSE` |
| `UNITY_LICENSE` | Unity 个人版激活许可证文件内容；如使用序列号可留空 |

> Unity 个人许可证通常需要先在本机 Unity Editor 完成一次激活，再导出许可证文件作为 Secret。GameCI 不保存 Unity 凭据。<RichMediaReference>["https://game.ci/docs/github/builder/", "https://game.ci/docs/github/getting-started/"]</RichMediaReference>

## 3. 本机推送方式

在工程目录执行；Token 从环境变量读取，避免写入 Git remote 历史。

```bash
git init
git add .
git commit -m "feat: Unity 6 tactical drill prototype"
git branch -M main

# 将 REMOTE_URL 替换为你的 GitHub 仓库 HTTPS 地址
export REMOTE_URL="https://github.com/<owner>/<repo>.git"

# 推送时由 Git 读取环境变量 GH_TOKEN；不要在命令行直接拼接明文 Token
git remote add origin "$REMOTE_URL"
git -c http.extraHeader="Authorization: Bearer $GH_TOKEN" push -u origin main
```

## 4. 浏览器接入方式

如果通过 GitHub 页面操作：

1. 打开目标仓库。
2. 确认 `Settings > Actions > General` 允许 Actions 写入。
3. 在 Secrets 中配置 Unity 凭据。
4. 上传源码或由本地 Git 推送。
5. 在 `Actions` 页面查看 `Unity Android Prototype` 工作流。
6. 构建成功后，从 Artifacts 下载 `tactical-drill-apk`。

## 5. 当前原型限制

当前仓库尚未包含：

- Unity 场景文件、URP 资产、NavMesh 烘焙结果
- 正式角色、武器、地形、建筑、植被模型与动画
- 音效、后处理、物理碰撞细节
- Android 签名 keystore 和发布版配置

首次 Actions 构建可能因缺失场景、场景引用或 Unity 许可证失败；需要根据 Actions 日志继续补齐。
