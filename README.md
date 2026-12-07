# WinUI: RID build fails with PRI252 when an app references a RID-agnostic WinUI library

Minimal plain WinUI repro (no MAUI). Windows App SDK **2.7.0** (latest stable) depends on
`Microsoft.Windows.SDK.BuildTools.MSIX` **1.7.251221100**. With that version, building an app with a
RuntimeIdentifier fails when it references a WinUI class library that has `EnableMsixTooling=true`.

## Projects

- `WinUILibrary`: single TFM, `UseWinUI`, `EnableMsixTooling=true`, no RID (RID-agnostic).
- `App`: `WinExe`, `UseWinUI`, `EnableMsixTooling=true`, `WindowsPackageType=None`, `ProjectReference` to the library.

## Steps

```
dotnet build App -c Release -r win-x64
```

(`dotnet publish App -c Release -r win-x64` fails the same way.)

## Actual

```
error : PRI252: 0xdef00071 - File ...\WinUILibrary\bin\Release\net11.0-windows10.0.19041.0\win-x64\WinUILibrary.pri not found.
```

The MSIX tooling's PRI/packaging `MSBuild` calls into referenced projects pass the app's global
`RuntimeIdentifier` through to the library. That builds a second, RID-specific library instance whose
output path (`...\win-x64\WinUILibrary.pri`) is never produced by the normal (RID-agnostic)
`ProjectReference` build.

## Expected

The build succeeds and the library's PRI is taken from the same project instance that
`ResolveProjectReferences` built.

## Workaround / fix

`Microsoft.Windows.SDK.BuildTools.MSIX` **1.7.261119100** already fixes this (its `Pri.targets` and
`Packaging.targets` call `_MSBuildProjectReferenceExistent` with the reference's `SetTargetFramework` /
global-property metadata). Adding an explicit reference makes the repro pass:

```xml
<PackageReference Include="Microsoft.Windows.SDK.BuildTools.MSIX" Version="1.7.261119100" />
```

**Request:** have `Microsoft.WindowsAppSDK` depend on MSIX tools `>= 1.7.261119100` so consumers get the fix
without an explicit pin.

## Environment

- .NET SDK 11.0.100, Windows 11 x64
- Microsoft.WindowsAppSDK 2.7.0 → Microsoft.Windows.SDK.BuildTools.MSIX 1.7.251221100
