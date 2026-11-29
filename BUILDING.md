## Building from source

Free SysLog is a Windows Forms application targeting .NET 10 on Windows 10 (version 2004) or later.

1. Install the .NET 10 SDK and the .NET desktop development workload in a Visual Studio version that supports .NET 10.
2. Clone this repository.
3. Build from the repository root:

```powershell
dotnet restore '.\Free SysLog.slnx'
dotnet build '.\Free SysLog.slnx' --configuration Release
```

The executable and its required image assets are written to `Free SysLog\bin\Release\net10.0-windows10.0.19041.0\`.

To make a Windows x64 deployment folder:

```powershell
dotnet publish '.\Free SysLog\Free SysLog.vbproj' --configuration Release --runtime win-x64 --self-contained true --output '.\publish'
```

The application still uses the bundled Cyotek color picker assembly. The CrashReporter.NET package is a .NET Framework package and may require further work for full runtime compatibility on .NET 10. Test notification, crash reporting, and scheduled task flows on Windows before releasing.
