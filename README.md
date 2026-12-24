# 英雄无敌 V · Windows 启动器

[下载启动器 EXE](https://github.com/zdfb/Heros5/releases/latest/download/Heroes5-Launcher.exe) · [查看版本](https://github.com/zdfb/Heros5/releases)

**此预览版仅含启动器和打包工具，需要已有的游戏文件。** 目前已测试目录识别和解压流程，尚未使用完整游戏验证。不会替代平台登录、安装依赖或授权检查。

## 如何启动

1. 安装 [GOG 五代合集](https://www.gog.com/en/game/heroes_of_might_and_magic_5_bundle)、[Steam 原版](https://store.steampowered.com/app/15170/) 或 [东方部落](https://store.steampowered.com/app/15370/)。先在对应平台启动一次。
2. Windows x64 用户下载 Heroes5-Launcher.exe，放到游戏根目录，双击运行。也可独立运行后选择安装目录或 bin 文件夹。
3. 启动器查找 bin、bina1 和根目录中的 H5_Game.exe、H5_GameA1.exe 或 H5.exe。安装多个版本时可直接选择对应的 bin 文件夹。语言和分辨率由已安装的游戏决定。

## 本地构建

使用 Windows PowerShell 和 .NET Framework 4.8。在仓库目录执行 `.\build.ps1` 构建启动器。若有包含 bin/H5_Game.exe 和 data/*.pak 的独立游戏目录，可运行以下命令尝试本地打包。

```powershell
.\build.ps1 -GameDir 'D:\Games\Heroes5'
```

输出 Heroes5-Local.exe。请将源码目录与游戏目录分开，并仅选择干净的游戏副本。脚本会递归打包目录，跳过常见存档、日志及配置目录，使用前请检查是否包含个人文件。首次运行解压到 %LOCALAPPDATA%\Heroes5-CN，预留与安装目录相当的空间。运行时加上 --check 只检查解压与主程序识别。大型游戏包和平台版兼容性仍需实测。

[MIT](LICENSE) 仅适用于启动器和构建脚本。游戏、音乐和图像归各自权利人所有。
