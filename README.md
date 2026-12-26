# 英雄无敌 V · 东方部落 | Windows 中文启动器

[**下载 Heroes5-CN.exe**](https://github.com/zdfb/Heros5/releases/download/v1.0.0/Heroes5-CN.exe) · [发行页与校验文件](https://github.com/zdfb/Heros5/releases/tag/v1.0.0)

游戏版本 **3.0**，封装版本 **v1.0.0**。单文件约 1.62 GiB，含运行程序、数据、音效、中文界面和片头。部分地图名称及说明为英文。未包含编辑器或个人存档。

## 开始游戏

1. 在 Windows x64 上下载 **Heroes5-CN.exe**。Code 菜单的 ZIP 只有源码。旧版 Heroes5-Launcher.exe 需要另外安装游戏。
2. 系统盘预留至少 3 GB，双击 EXE 等待解压。以后双击同一文件即可复用缓存。
3. 首次进入时创建玩家档案，选择「单人游戏 → 自定义游戏」，选中地图并点击「创建」。

需要 .NET Framework 4.8。程序未签名，可用 PowerShell 的 Get-FileHash 命令与发行页 SHA256SUMS.txt 比对。

## 画面和存档

- 首次解压会将主屏尺寸写入默认配置。已有档案优先。若仍显示 1024 × 768，请在「选项」中调整。
- 在系统「文档」下打开 `My Games\Heroes of Might and Magic V - Tribes of the East\Profiles`。退出游戏后备份玩家目录中的 user_a2.cfg，再按显示器修改 `setvar gfx_resolution = 2560x1440`。本机已验证该分辨率的中文主菜单和自定义地图预览。
- 在资源管理器输入 `%LOCALAPPDATA%\Heroes5-CN` 查看解压目录。若启动异常，退出游戏后重命名对应的 TotE-3.0 目录，再次双击整包。卸载时移除 EXE 和对应缓存，保留文档中的进度。

## 本地构建

在 Windows x64 上打开 PowerShell，进入仓库目录。执行 `.\build.ps1` 只编译启动器。使用有权使用的《东方部落》3.0 干净安装目录构建整包时执行以下命令。

```powershell
.\build.ps1 -GameDir 'D:\Games\Heroes5'
```

输出 Heroes5-CN.exe。运行时附加 --check 可测试解压和主程序识别，退出码 0 表示通过。发布前请核对 bin 下的 DLL 及资源授权，并实际启动游戏测试。

## 许可

[MIT](LICENSE) 仅适用于启动器与构建脚本。游戏程序、数据、音乐、美术及第三方组件归各自权利人所有。发布者确认本次发行已有授权，其他用途请自行核对授权范围。本项目为非官方封装。
