# ONI 种子库启动器（最简版）

一个纯批处理的小启动器：把 ONI-Trainer 的社区库数据源指向本仓库，然后拉起修改器。不修改游戏、不注入进程、不打包客户端。

## 使用

1. 把 `ONI-Seed-Launcher.bat` 和 `ONI-Trainer.exe` 放在**同一个目录**。
2. 双击 `ONI-Seed-Launcher.bat`。
3. 选 `1`：写入数据源配置并启动修改器。

如果 exe 不在同目录，也可以把 `ONI-Trainer.exe` 直接拖到 `ONI-Seed-Launcher.bat` 上运行。

## 功能

| 菜单 | 作用 |
|---|---|
| `1` | 写入数据源配置（`SeedDbRepo` / `SeedDbBranch` / `SeedDbAutoPull`）并启动 ONI-Trainer |
| `2` | 只写入数据源配置，不启动 |
| `3` | 检查 `manifest.json` 是否可以访问（GitHub Raw / jsDelivr） |
| `4` | 打开客户端种子缓存目录 `%APPDATA%\ONITrainer\seed-db` |
| `5` | 打开数据源仓库页面 |
| `0` | 退出 |

写入配置前会把原 `settings.ini` 备份为 `settings.ini.bak`，只替换这三个键，热键等其它设置保持不动。

## 安装包

`ONI-Seed-Installer.exe` 是单文件安装包（约 35 KB，基于 .NET Framework 4.x，Windows 10/11 自带运行时）：

- 双击打开安装窗口，默认安装到 `%LOCALAPPDATA%\ONI-Seed-Launcher`，可改目录；
- 可勾选「创建桌面快捷方式」和「安装完成后启动启动器」；
- 如果安装包同目录有 `ONI-Trainer.exe`，会一并复制到安装目录；
- 静默安装：

```bat
ONI-Seed-Installer.exe --silent --dir=D:\Tools\ONI-Seed-Launcher --no-shortcut
```

安装包本身不包含 ONI-Trainer.exe（客户端不在本仓库分发）。要和修改器一起打包分发，把 `ONI-Seed-Installer.exe` 和 `ONI-Trainer.exe` 放在同一目录即可。

源码在 `installer/Installer.cs`，用系统自带的 `csc.exe` 编译：

```bat
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe -codepage:65001 -target:winexe ^
  -out:ONI-Seed-Installer.exe -r:System.Windows.Forms.dll -r:System.Drawing.dll installer\Installer.cs
```

## 换数据源

用文本编辑器打开 `ONI-Seed-Launcher.bat`，改开头两行：

```bat
set "REPO=YGHHT/ONI-Seed-DB"
set "BRANCH=main"
```

## 它不做什么

- 不下载种子分片：客户端自己会拉 `manifest.json` 和 `data/*.json`。
- 不连接游戏：游戏连接（进程附加、存档读写）由 ONI-Trainer 完成。
- 不需要管理员权限；如果游戏以管理员运行，修改器也要以管理员运行。

## 可选：打包成 exe

批处理已经可以直接双击使用。想要单文件 exe，可以用 Windows 自带的 IExpress（`iexpress.exe`）把 bat 和 ONI-Trainer.exe 打成一个自解压包，或用 `ps2exe` 包装。最简版推荐直接用 bat。

## 网络提示

菜单 `3` 检查失败通常是网络受限，不代表仓库有问题。客户端「社区库 → 数据源设置」里可以配置镜像加速前缀后再同步。
