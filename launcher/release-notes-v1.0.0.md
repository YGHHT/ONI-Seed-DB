# ONI 种子库启动器 v1.0.0

一个 40 KB 的单文件安装包：把 ONI-Trainer 的社区种子库指向本仓库，并启动修改器。

## 安装

1. 下载下方 `ONI-Seed-Installer.exe`
2. 双击运行，选择安装目录（默认 `%LOCALAPPDATA%\ONI-Seed-Launcher`）
3. 按需勾选「创建桌面快捷方式」，点击安装

如果 `ONI-Trainer.exe` 和安装包放在同一目录，会一并复制到安装目录。

## 功能

- 写入社区库配置：`SeedDbRepo=YGHHT/ONI-Seed-DB`、`SeedDbBranch=main`、`SeedDbAutoPull=1`
- 写入前备份原 `settings.ini`，只替换这三个键，热键等设置保持不变
- 检查数据源连通性（GitHub Raw / jsDelivr）
- 一键打开种子缓存目录与数据源仓库

## 静默安装

```bat
ONI-Seed-Installer.exe --silent --dir=D:\Tools\ONI-Seed-Launcher --no-shortcut
```

## 系统要求

- Windows 10 / 11
- .NET Framework 4.x（系统自带，无需额外安装）
- 种子数据由 ONI-Trainer 自动同步，安装包本身不包含分片数据

## 说明

- 不包含 `ONI-Trainer.exe`，请从原作者仓库获取：https://github.com/3571949306/ONI-Trainer
- 首次运行可能触发 SmartScreen，选择「更多信息 → 仍要运行」
- 数据源仓库：https://github.com/YGHHT/ONI-Seed-DB
