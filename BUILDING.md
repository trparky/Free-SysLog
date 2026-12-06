## Building from Source

### Prerequisites
Install dependencies using winget:
```powershell
winget install -e --id Git.Git
winget install -e --id Microsoft.DotNet.SDK.10
```

### Clone the Repository
```powershell
git clone https://github.com/trparky/Free-SysLog.git
cd .\Free SysLog\
```

### Restore Required Packages
```powershell
dotnet restore '.\Free SysLog.sln'
```

### Compile Time
```powershell
dotnet build '.\Free SysLog.sln' --configuration Release
dotnet publish '.\Free SysLog\Free SysLog.vbproj' --configuration Release --runtime win-x64 --self-contained true --output '.\publish'
```
