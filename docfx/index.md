# MathM

MathM is a static, thread-safe numerical library that provides a
`System.Decimal`-first mathematical API in the `McNeight` namespace. It is
designed for applications that need predictable decimal arithmetic, broad
framework compatibility, and no per-call heap allocation.

## Current API status

The core constants and structural API are available now. The trigonometric and
inverse-trigonometric methods are intentionally present as documented phase-one
stubs and throw `NotImplementedException` until their decimal-only algorithms
are introduced.

## Target framework support

| Target framework | Library | Test target | CI validation |
| --- | --- | --- | --- |
| `net20` | Supported | Not supported by xUnit | Windows legacy build |
| `net35` | Supported | Not supported by xUnit | Windows legacy build |
| `net40` | Supported | Not supported by xUnit | Windows legacy build |
| `net45` | Supported | Supported | Windows legacy build and test |
| `netstandard2.0` | Supported | Compile-only | Linux, macOS, and Windows build |
| `net8.0` | Supported | Supported | Linux, macOS, and Windows build and test |
| `net11.0` | Supported | Supported | Linux, macOS, and Windows build and test |

`System.Decimal` supplies 28-29 significant decimal digits. MathM constants
are stored at that precision, while future numerical algorithms will document
their conditioning and rounding behavior at each API boundary.

## Build and test

Restore and build the library with the installed SDK:

```powershell
dotnet restore src\MathM\MathM.csproj
dotnet build src\MathM\MathM.csproj --configuration Release
```

Run tests for a runnable target framework:

```powershell
dotnet test src\MathM.Tests\MathM.Tests.csproj --framework net8.0
```

The `netstandard2.0` test target is compiled for API compatibility but is not
executed because .NET Standard is a contract, not a runnable test host.