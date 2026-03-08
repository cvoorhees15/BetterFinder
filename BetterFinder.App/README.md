# BetterFinder.App

Initial .NET MAUI shell for a cross-platform file explorer targeting:

- macOS (via Mac Catalyst)
- Windows 10/11

## Prerequisites

Install MAUI workload:

```bash
dotnet workload install maui
```

## Run

From repository root:

```bash
dotnet build BetterFinder.sln
```

Run on macOS:

```bash
dotnet build BetterFinder.App/BetterFinder.App.csproj -f net9.0-maccatalyst
```

Run on Windows:

```powershell
dotnet build BetterFinder.App/BetterFinder.App.csproj -f net9.0-windows10.0.19041.0
```

## macOS Xcode setup

Mac Catalyst builds require full Xcode, not only Command Line Tools.

```bash
sudo xcode-select --switch /Applications/Xcode.app/Contents/Developer
sudo xcodebuild -runFirstLaunch
```
