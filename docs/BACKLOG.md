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

### `UserProfile.Anonymous` is one mutable object

**SemVer:** Major
**Trigger:** Kernel 3.0.0, on the .NET 11 branch.
**Noted:** 2026-12-19

Every anonymous caller in the process gets the same profile, and its properties can be set, so a value set
for one would appear for all. Nothing in the framework sets one. Return a new instance on each read. Major
because it is a public field, and a property in its place breaks assemblies compiled against it.

### Let enrichers set directory roles

**SemVer:** Minor
**Trigger:** The fix for lost directory roles in the Graph profile enricher.
**Noted:** 2026-12-19

`UserProfileOrganization.DirectoryGroupsRaw` is public so that enrichers can fill it, but
`DirectoryRolesRaw` is internal and `DirectoryRoles` is a read-only copy. No package can set directory roles.

### Remove `DomainRuntimeType.Function` and `UnitTest`

**SemVer:** Major
**Trigger:** Kernel 3.0.0, on the .NET 11 branch.
**Noted:** 2026-12-14

No host sets either. `Function` named the retired serverless host. Under `UnitTest`, a policy that
lists only real hosts is skipped, so a test can pass without the policy running; a test names the
host it is testing.

- The other members keep their numbers, and 5 and 6 are not reused.
- `MauiHybrid` stays: a MAUI Blazor Hybrid host is wanted, and it is a client like `BlazorWasm`.
- `Console` keeps its name and means the backend host. There is no general client member.
- Removing a member breaks any `switch` over the enum, any policy that lists it in
  `SupportedRuntimeTypes`, and any configuration that names it. List each in `MIGRATION-v3.md`.
