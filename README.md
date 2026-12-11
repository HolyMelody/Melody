# Melody

Windows 上的开源高保真音乐播放器：本地曲库、NAS 与自建音乐服务器同库管理，支持 WASAPI 独占、ASIO 与 DSD 输出。

本项目是 [Johnwikix/Sincerus](https://github.com/Johnwikix/original-sound-hq-player)（原名 OriginalSound HQ Player / 原音）的派生版本，基于 GNU AGPL-3.0 继续开源，**全部功能免费开放，不设试用、购买或功能锁**。

## 与原版的差异

- 移除 Microsoft Store 试用与购买流程，卷积校正、DSD 位流输出、5.1 输出、Atmos 透传全部默认可用
- 移除首次启动的用户协议弹窗，以及与版本更新绑定的更新日志弹窗
- 移除赞助、捐款二维码、QQ 群、邮箱、产品主页、商店跳转等作者联系与推广入口
- 品牌标识、程序集名与发布者信息改为 Melody

音频引擎、曲库、歌词、播放统计、Last.fm、WebDAV、USB 传输等功能与上游保持一致。

## 原作者与许可

- 原作者：Johnwikix（[原仓库](https://github.com/Johnwikix/original-sound-hq-player)）
- 许可证：[GNU AGPL-3.0](LICENSE)
- 本仓库是派生版本，不是原作者的官方发行版；原项目名称、图标与商标归原作者所有，本仓库只在其许可范围内继续分发修改后的代码

## 从源码构建

**前置条件**

- [.NET 11 SDK](https://dotnet.microsoft.com/)
- Windows 10 19041 或更高版本
- Visual Studio 2026 及以上，需安装 WinUI 工作负载

**私有 CsWinRT 包**

项目引用作者自行修改的 `Microsoft.Windows.CsWinRT 2.3.2-prerelease.261026.1-nogcpressure`，该版本未发布到任何 NuGet 仓库。从 [CsWinRT Release 页面](https://github.com/Johnwikix/CsWinRT/releases/tag/2.3.2-prerelease.261026.1) 下载 `Microsoft.Windows.CsWinRT.2.3.2-prerelease.261026.1-nogcpressure.nupkg`，放入本地文件夹（如 `C:\nuget-local`）并注册为包源：

```powershell
dotnet nuget add source "C:\nuget-local" --name local
```

**命令行构建并本地注册（无需 Visual Studio）**

```powershell
# 1. 构建 Release 部署布局（TFM 段随 TargetFramework 变化）
$layout = "bin\x64\Release\net11.0-windows10.0.26100.0\win-x64"
dotnet build WinUIMusicPlayer.csproj -c Release -p:Platform=x64

# 2. 补齐 Content 资源（应用图标/磁贴、默认封面等不进入构建输出）
Copy-Item Assets\*.png, Assets\icon.ico "$layout\Assets\" -Force

# 3. 注册到系统（需在 Windows 设置中开启开发者模式）
Add-AppxPackage -Register "$layout\AppxManifest.xml"
```

- 重新构建后重复第 2、3 步即可运行新版本；清单版本号变更后需重新注册
- 移除注册：`Get-AppxPackage HolyMelody.MelodyPlayer | Remove-AppxPackage`

## 数据位置

- 用户数据：`%userprofile%\documents\OriginalSoundPlayer`（沿用上游目录名，保证升级兼容）
- 响度分析缓存：`%LOCALAPPDATA%\WinUIMusicPlayer\LoudnessCache`

## 依赖与致谢

第三方库与代码参考见 [原项目 README](https://github.com/Johnwikix/original-sound-hq-player)，本仓库保持相同的依赖集合：FFmpeg、FFmpeg.AutoGen、CommunityToolkit.Mvvm、WinUIEx、H.NotifyIcon.WinUI、DevWinUI、atldotnet、Satori GC、WavPack、Lyricify.Lyrics.Helper、Isolation、Microsoft.PinYinConverter、ZLinq、sqlite-net-pcl、Serilog、Microsoft.Graphics.Win2D。

## 许可

[GNU AGPL-3.0](LICENSE)。分发修改后的版本时请继续使用同一许可证，并保留原作者署名与本仓库来源说明。
