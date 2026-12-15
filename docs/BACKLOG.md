# Backlog

Deferred work for **Cirreum.Kernel**. Items here are tracked but not yet ready
to ship — either because the cost outweighs the benefit in isolation, or
because they're waiting on a forcing function (a related change, a consumer
upgrade, a coordinated multi-repo rollout).

## How this file works

- Each item is a `###` heading so it can be linked to and parsed.
- Each item declares **`SemVer:`** (`Patch` | `Minor` | `Major` | `Unspecified`),
  **`Trigger:`** (the human-readable condition that will make it ready), and
  **`Noted:`** (the date the item was added).
- The Cirreum DevOps release scripts (`PatchRelease`, `MinorRelease`,
  `MajorRelease`) surface items at-or-below the requested bump level so the
  operator can decide whether to fold them in before tagging.
- Items that ship: move from this file to `docs/CHANGELOG.md` under
  `[Unreleased]`. Items that grow into design discussions: promote to an ADR.

## Queued

### Align `DomainRuntimeType` with the hosts that exist

**SemVer:** Major
**Trigger:** The next Kernel major, or a new host that needs a value of its own.
**Noted:** 2026-12-14

The framework has three hosts: server, console and browser. `DomainRuntimeType` has seven
members, and three of them are set by no host:

| Member | Set by | Read by |
|---|---|---|
| `BlazorWasm` | the browser host | introspection (client/server split), activity kind |
| `WebApi`, `WebApp` | the server host, from configuration | the server host (antiforgery, sign-in endpoints), the authentication provider mapping, activity kind |
| `Console` | the console host | activity kind |
| `Function` | nothing, since the serverless host was retired | activity kind |
| `MauiHybrid` | nothing; no such host was built | introspection, activity kind |
| `UnitTest` | nothing in shipped code | activity kind |

Shape of the work:

- Remove `Function`. Decide `MauiHybrid` and `UnitTest` separately: each is unused today, but
  one names a host that may be built and the other may be set by application tests.
- Keep `WebApi` and `WebApp` as two values. The server host behaves differently for each, so
  "server" is not one runtime type.
- `Console` is documented as "A Console Client application - CLI apps, scripts, admin tools"
  and maps to `ActivityKind.Client`. The console host also runs background workers and
  run-once jobs. Reword the member, and decide whether `Client` is still the right activity
  kind; changing it alters emitted telemetry.
- Removing a member breaks any `switch` over the enum and any policy validator that lists it
  in `SupportedRuntimeTypes`, so the change is a major and every layer above re-pins.