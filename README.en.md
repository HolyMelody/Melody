# Melody

An open-source hi-fi music player for Windows: local library, NAS and self-hosted music servers in one library, with WASAPI exclusive, ASIO and DSD output.

This project is a fork of [Johnwikix/Sincerus](https://github.com/Johnwikix/original-sound-hq-player) (formerly OriginalSound HQ Player), continuing under GNU AGPL-3.0 with **every feature free and unlocked — no trial, no purchase, no feature gate**.

## What differs from upstream

- No Microsoft Store trial or purchase flow: convolution correction, DSD bitstream, 5.1 output and Atmos passthrough are always available
- No first-run agreement dialog and no release-notes dialog on version change
- No donation links, QR codes, QQ groups, e-mail address, product site or store links
- Branding, assembly name and publisher changed to Melody

The audio engine, library, lyrics, listening statistics, Last.fm, WebDAV and USB transfer features match upstream.

## Original author and license

- Original author: Johnwikix ([upstream repository](https://github.com/Johnwikix/original-sound-hq-player))
- License: [GNU AGPL-3.0](LICENSE)
- This repository is a fork, not an official release of the original project. The original name, icon and trademarks belong to the original author; this fork only redistributes modified code within that license.

## Building from source

**Requirements**

- [.NET 11 SDK](https://dotnet.microsoft.com/)
- Windows 10 19041 or later
- Visual Studio 2026 or later with the WinUI workload

**Private CsWinRT package**

The project references a patched `Microsoft.Windows.CsWinRT 2.3.2-prerelease.261026.1-nogcpressure` which is not published to any NuGet feed. Download `Microsoft.Windows.CsWinRT.2.3.2-prerelease.261026.1-nogcpressure.nupkg` from the [CsWinRT release page](https://github.com/Johnwikix/CsWinRT/releases/tag/2.3.2-prerelease.261026.1), place it in a local folder such as `C:\nuget-local`, and register it as a package source:

```powershell
dotnet nuget add source "C:\nuget-local" --name local
```

**Command-line build and local registration**

```powershell
$layout = "bin\x64\Release\net11.0-windows10.0.26100.0\win-x64"
dotnet build WinUIMusicPlayer.csproj -c Release -p:Platform=x64

Copy-Item Assets\*.png, Assets\icon.ico "$layout\Assets\" -Force

Add-AppxPackage -Register "$layout\AppxManifest.xml"
```

Developer mode must be enabled in Windows settings for step 3. Remove the registration with `Get-AppxPackage HolyMelody.MelodyPlayer | Remove-AppxPackage`.

## Data locations

- User data: `%userprofile%\documents\OriginalSoundPlayer` (upstream folder name kept for upgrade compatibility)
- Loudness cache: `%LOCALAPPDATA%\WinUIMusicPlayer\LoudnessCache`

## License

[GNU AGPL-3.0](LICENSE). Modified versions must stay under the same license and keep the original author's attribution and a reference to the upstream repository.
