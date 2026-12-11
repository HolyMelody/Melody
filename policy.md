# 隐私说明 / Privacy Policy

Melody 是本地优先的音乐播放器，不运营账号系统，不做广告投放，不出售个人数据。

## 中文

### 1. 本地数据

应用读取你选择的音乐目录与文件，用于建立曲库、播放和显示元数据。曲库数据库、设置、播放记录、统计、歌词与封面缓存都保存在本机，位于 `文档\OriginalSoundPlayer` 与 `%LOCALAPPDATA%\WinUIMusicPlayer`。本地播放不需要注册任何账号。

### 2. 网络请求

只有你主动使用的在线功能（在线歌词与封面匹配、WebDAV、Jellyfin/Navidrome、Last.fm、音频特征分析等）会发起网络请求，请求内容仅为完成该功能所必需的信息，接收方可能获得你的 IP 地址。这些功能都可以在设置中关闭。

应用不再连接 Microsoft Store，也不读取商店许可、试用或购买信息。

### 3. 日志与诊断

运行日志与崩溃报告保存在本机，可能包含文件路径、曲目信息、设备名和异常堆栈。应用通过 Windows 错误报告（WER）生成诊断报告，是否上传由你的 Windows 错误报告设置决定；本地崩溃转储保留在 `OriginalSoundPlayer/CrashDumps`，最多 14 天后清理。除这些系统级诊断外，应用不会自动向任何服务器上传文件或使用记录。

### 4. 你的控制权

你可以在应用内管理曲库与缓存，或退出后在资源管理器中备份、删除上述目录。删除数据库或设置会丢失本地列表、统计和偏好；卸载不保证删除文档目录中的文件。

## English

Melody is a local-first player. It runs no account system, serves no ads and never sells personal data.

### 1. Local data

The app reads the music folders you select to build the library, play audio and show metadata. Library database, settings, playback history, statistics, lyrics and artwork caches stay on your machine under `Documents\OriginalSoundPlayer` and `%LOCALAPPDATA%\WinUIMusicPlayer`. Local playback requires no account.

### 2. Network requests

Only online features you actually use (online lyrics and artwork matching, WebDAV, Jellyfin/Navidrome, Last.fm, audio feature analysis) make network requests, and only with the information that feature needs; the receiving service may see your IP address. Every such feature can be turned off in Settings.

The app no longer talks to Microsoft Store and does not read store license, trial or purchase data.

### 3. Logs and diagnostics

Runtime logs and crash reports are written locally and may contain file paths, track details, device names and exception stacks. Diagnostic reports are produced through Windows Error Reporting; whether they are uploaded follows your Windows error-reporting settings. Local crash dumps stay under `OriginalSoundPlayer/CrashDumps` for up to 14 days. Beyond these OS-level reports the app uploads no files and no usage records.

### 4. Your control

Manage the library and caches in the app, or exit and back up or delete those folders yourself. Deleting the database or settings loses local lists, statistics and preferences; uninstalling does not guarantee removal of files under Documents.
