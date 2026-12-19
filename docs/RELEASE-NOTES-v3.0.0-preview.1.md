# Cirreum.Kernel 3.0.0-preview.1 — Kernel on .NET 11

The first preview of Cirreum.Kernel 3.0.0, the package's move to .NET 11.

## What's in this preview

**Targets `net11.0`.** `net10.0` applications stay on 2.x, which continues to be serviced.

**Two runtime types are gone.** `DomainRuntimeType.Function` named a host that has been retired, and
no host ever set `UnitTest`. Under `UnitTest`, an authorization policy that lists only real hosts
was skipped, so a test could pass without its policy running. The remaining members keep their
numbers.

**Newer dependencies.** OpenTelemetry 1.22.0 and `Microsoft.Extensions.Telemetry.Abstractions`
11.1.0. The dependency injection and logging abstractions now come from .NET 11 itself.

Everything in 2.4.1 is included.

## Compatibility

Breaking: see [MIGRATION-v3.md](MIGRATION-v3.md). This is a prerelease; the 3.0.0 surface may still
change before GA.

## See also

- [MIGRATION-v3.md](MIGRATION-v3.md)
- [CHANGELOG.md](CHANGELOG.md) — `[Unreleased]` collects every 3.0.0 change across the previews.