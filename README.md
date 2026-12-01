# Computer Manager

A local-first Windows desktop utility for understanding and managing your PC.

**Status:** Early development — version 0.1.0  
**Platform:** Windows 10/11, x64  
**Technology:** C# / .NET 8 / WPF

## Current preview

- Live CPU utilization
- Physical memory usage
- Aggregate storage capacity and free space
- Aggregate network throughput
- Device and operating-system information
- Running process inspection
- Read-only startup application inspection
- Drive inventory
- Network adapter inventory
- Read-only Windows privacy and security checklist

## Build

Install the .NET 8 SDK on Windows, then run:

```powershell
dotnet restore ComputerManager/ComputerManager.csproj
dotnet publish ComputerManager/ComputerManager.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true
```

GitHub Actions publishes a self-contained Windows x64 build whenever changes are pushed to `main`. Download the `ComputerManager-win-x64` artifact from a successful workflow run.

## Design principles

- Local-first: system inventory is read on the device.
- Read-only by default: this preview does not terminate processes, alter startup entries, delete files, or change security settings.
- Transparent: checks explain what they inspect and avoid claiming that a device is secure without evidence.

## Roadmap

- Improve visual design and accessibility.
- Add safe, explicit startup controls with confirmation and restore support.
- Add storage analysis that previews proposed cleanup before any deletion.
- Add more detailed network activity views.
- Add privacy checks with clear evidence and links to Windows settings.
- Add diagnostics export with user review before sharing.

## Logo

Brand assets will be added after the project logo is supplied.
