# Part 1: The Core Foundation (Run This First)

You are an expert enterprise software engineer specializing in high-performance numerical computing. We are building a multi-file, high-level math library in C# using `System.Decimal` named `MathM`. 

This library features maximum compatibility across all versions of .NET, multi-targeting from legacy `.NET Framework 2.0` (`net20`) up to `.NET 11` (`net11.0`). It must be completely stateless, purely static, thread-safe, and optimized for zero-allocation memory usage.

Namespace & Header Constraints:
- Use the namespace `McNeight`.
- Use `SR = McNeight.Strings` for localization hooks.

### STRATEGIC RESTRAINT: PHASED ARCHITECTURE
To prevent code truncation, this prompt focuses ONLY on the core code architecture and project files. Do NOT write the mathematical logic for the functions yet. Mark algorithm bodies with `throw new NotImplementedException();`.

Provide the following files fully expanded:

1. MathM.csproj
- Multi-target precisely: `<TargetFrameworks>net20;net35;net40;net45;netstandard2.0;net8.0;net11.0</TargetFrameworks>`.
- Set `<LangVersion>10.0</LangVersion>` to leverage modern compiler ergonomics safely.
- Enable XML documentation generation.
- Use conditional preprocessors (`#if !NET20 && !NET35 && !NET40`) to safely apply `[MethodImpl(MethodImplOptions.AggressiveInlining)]`.
- Declare lookup arrays (Taylor series/CORDIC coefficients) safely as `private static readonly decimal[]`.

2. MathM.Core.cs
- Contains constants (Pi, E) and structural stubs using `public static partial class MathM`.

3. MathM.Trigonometry.cs & MathM.InverseTrigonometry.cs
- Class stubs with complete, production-grade triple-slash (`///`) XML documentation detailing parameter bounds, exceptions, and precision expectations for 28-29 digit decimal constraints for: Sin, Cos, Tan, Asin, Acos, Atan.

Please present these files clearly using separate, fully expanded Markdown code blocks. Do not truncate.

# Part 2: Infrastructure & Validation (Run This Second)

Excellent. Now let's build the complete, production-ready DevOps infrastructure, benchmarking, and testing suite for our `MathM` layout.

Provide the following infrastructure layers fully expanded:

1. MULTI-PLATFORM CI/CD CONFIGURATIONS
- `azure-pipelines.yml`: Multi-stage pipeline using hosted Windows and Ubuntu agents handling NuGet restore, multi-target compilation, and xUnit test execution.
- `appveyor.yml`: Pipeline dedicated to validating compilation on legacy .NET Framework targets.
- `.github/workflows/ci.yml`: Matrix running on ubuntu-latest, windows-latest, and macos-latest.
- `.github/workflows/publish.yml`: Automatically triggers on semantic tags (`v*`), packs the library, and pushes securely to NuGet.org via secrets.

2. DOCFX CONFIGURATION
- Complete, functional boilerplate files: `docfx.json`, `toc.yml`, and `docs/index.md` mapping out the landing page and support matrices.

3. CROSS-TARGETING VALIDATION SUITE
- `MathM.Tests.csproj`: Targets `net45;netstandard2.0;net8.0;net11.0` (Note: xUnit does not support net20-net40, so omit those targets from tests or use explicit conditional compilation).
- `MathMTests.cs`: Comprehensive xUnit test suite checking boundary conditions (MinValue, MaxValue, near 0) and precision verification against 28-digit OEIS constants.
- `MathMBenchmarks.cs`: A separate BenchmarkDotNet file wrapped entirely in `#if NET6_0_OR_GREATER` to isolate execution speed and memory allocations on contemporary platforms.

Present all configurations as fully expanded, distinct code blocks without truncation.
