# Cirreum.Kernel v2 → v3 Migration

## Why v3

v3 is Kernel's move to .NET 11. It also removes two runtime types that no host sets.

## Breaking Changes — Find/Replace Table

| Removed or changed | Replace with |
|---|---|
| `net10.0` | `net11.0`. A `net10.0` application stays on Kernel 2.x. |
| `DomainRuntimeType.Function` | No replacement; the serverless host is retired. For background work use `Console`. |
| `DomainRuntimeType.UnitTest` | The host the test is about, usually `WebApi`. |

## New Capabilities

None in this package. The corrected entry-point span and the fix for skipped local times shipped in
2.4.0, and the assembly scanner fix in 2.4.1.

## Migration Walkthrough

1. **Target `net11.0`** and use the .NET 11 SDK.
2. **Remove the two members** from every `switch` over `DomainRuntimeType` and every policy's
   `SupportedRuntimeTypes`. The compiler finds each one.
3. **Check configuration.** A server whose `Cirreum:Runtime` is `Function` or `UnitTest` fails at
   startup. Use `WebApi` or `WebApp`.
4. **Re-run tests that used `UnitTest`.** A policy that lists only real hosts was skipped under it,
   so naming the real host may run a policy the test never ran before. That is the policy's real
   behaviour.

## What Didn't Change

- The names and numbers of `BlazorWasm` (0), `MauiHybrid` (1), `Console` (2), `WebApi` (3) and
  `WebApp` (4). Numbers 5 and 6 are not reused.
- Every other public type and member.

## Downstream Package Impact

Every Cirreum package moves to `net11.0` with its own major and re-pins Kernel. Of those,
`Cirreum.Introspection` names `Function` in one test.