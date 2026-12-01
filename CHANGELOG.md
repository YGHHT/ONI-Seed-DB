# 更新日志

本项目的数据分片、合并脚本与自动化工作流变更均记录在此。日期使用 UTC。

## [2026-12-01]

### 新增

- `tests/test_merge_submission.py`：15 个纯标准库单元测试，覆盖投稿解包、DLC 键归一化、命名空间校验、幂等写盘、黑名单、分片迁移与损坏文件处理。
- `.github/workflows/tests.yml`：脚本或测试变更时自动运行单元测试。
- `launcher/ONI-Seed-Launcher.bat`：最简启动器，写入数据源配置并拉起 ONI-Trainer，支持配置合并、连通性检查与缓存目录跳转。
- `launcher/ONI-Seed-Installer.exe`：单文件安装包（约 40 KB），可选安装目录、桌面快捷方式、安装后启动，并复制同目录的 `ONI-Trainer.exe`；支持 `--silent` 静默安装。
- `CHANGELOG.md`：本文件。

### 变更

- 分片统一为未压缩的 `.json`：`manifest.json` 的 `file` 与 `sha256` 均对应明文文件。ONI-Trainer 下载后直接按 UTF-8 JSON 解析，不会解压 gzip。
- 合并改为幂等：投稿内容与库中一致时不重写分片、不刷新 `updatedAt`，也不再产生空提交。
- `manifest.json` 支持增量重建：`sha256` 命中时直接复用旧 `count`，避免每次全量解析所有分片。
- `dlcFlags` 归一化保留全部 DLC 标记（按字典序去重），不再只保留 `EXPANSION1_ID`。
- 新增条目一致性校验：`clusterPath` 与各 `worldId` 的 DLC 命名空间必须自洽，例如 `dlc2::clusters/*` 仅允许 `dlc2::worlds/*` 与 `expansion1::worlds/*`。
- `MAX_SEED` 修正为 ONI 的 int32 上限 `2147483647`。
- 工作流增加 `concurrency` 串行化与 20 分钟超时，避免多条投稿并发互踩。
- 工作流仅处理处于开启状态的 Issue，已关闭 Issue 的编辑不再触发合并。
- README 更新分片规范、黑名单权限、测试命令与历史压缩维护流程。

### 移除

- 移除分片双写逻辑：不再同时保留明文与 gzip 副本，`--gzip-only` 参数保留但已无作用。
- 清理历史上重复存在的明文分片（与 gz 内容逐条相同），分片统一为单一明文格式。

### 修复

- 修正“分片仅提供 `.json.gz`”导致官方客户端无法读取的问题：客户端下载分片后直接按 JSON 解析，不会解压 gzip；现已统一为明文 `.json`。
- 推送连续失败时不再误报“入库成功”并关闭 Issue：工作流会写入失败结果、退出并保持 Issue 开启。
- 坏种子文件解析失败不再静默清空黑名单，而是直接报错。
- 读取分片时改为明文优先，避免旧缓存遮蔽新数据。
- 手动重建 manifest 时内容无变化不再改写文件、不再刷新时间戳。
- gzip 投稿解压增加 64 MiB 上限，防止压缩炸弹。
- `badSeeds` 仅对仓库协作者（OWNER / MEMBER / COLLABORATOR）生效，外部投稿中的黑名单条目会被忽略。
- 所有条目被拒绝的投稿不再创建空分片，并返回失败结果。

### 迁移说明

- 客户端从 `manifest.json` 的 `file` 字段下载分片；该字段现在始终为 `.json`，`sha256` 对应明文字节，下载后可直接校验。
- 仓库工作区体积约 735 MB（41 个明文分片），但 Git 打包后的传输体积与 gzip 接近；JSON 的重复结构压缩率高，且后续合并能利用 delta 压缩。
- 本地历史已压缩为单个提交；若要将压缩后的历史替换到远程，只能在自己的仓库或 Fork 上强制推送，并需通知其他克隆重新拉取。
- Fork 或新仓库需在 **Settings → Actions → General → Workflow permissions** 中启用 **Read and write permissions**，合并机器人才能推送提交。

### 数据规模

- 种子总数：128,150 条
- 分片数量：41 个
- 坏种子：4,029 条
- `data/` 工作区：约 735 MB（未压缩 JSON）
