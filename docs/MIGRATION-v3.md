# Cirreum.Kernel v2 → v3 Migration

## Why v3

v3 is Kernel's move to .NET 11. It also removes two runtime types that no host sets, and makes the objects
that profiles share impossible to change by accident. Before 2.4.2, a group added to one user's profile
appeared in every other user's, because they shared a list.

## Breaking Changes — Find/Replace Table

| Removed or changed | Replace with |
|---|---|
| `net10.0` | `net11.0`. A `net10.0` application stays on Kernel 2.x. |
| `DomainRuntimeType.Function` | No replacement; the serverless host is retired. For background work use `Console`. |
| `DomainRuntimeType.UnitTest` | The host the test is about, usually `WebApi`. |
| `UserProfile` as the type of `IUserState.Profile` | `IReadOnlyUserProfile` |
| `UserProfile.Anonymous` field, a `UserProfile` | A property, an `IReadOnlyUserProfile` |
| `UserStateBase._profile` as a `UserProfile` | `IReadOnlyUserProfile` |
| `organization.DirectoryGroupsRaw.Add(group)` | `profile.Organization = organization with { DirectoryGroups = organization.DirectoryGroups.Add(group) }` |
| `organization.Metadata[key] = value` | `profile.Organization = organization with { Metadata = organization.Metadata.SetItem(key, value) }` |

## New Capabilities

- Enrichers can set `UserProfileOrganization.DirectoryRoles`.

The corrected entry-point span and the fix for skipped local times shipped in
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
5. **Read profiles as `IReadOnlyUserProfile`.** Change fields, parameters and return types that take their
   value from `IUserState.Profile`. An endpoint that returns the interface writes the same JSON as before,
   apart from the two lists named below. A client still reads the response as `UserProfile`.
6. **Keep `UserProfile` in enrichers.** `IUserProfileEnricher` has not changed. Replace the organization with
   a `with` expression instead of adding to its lists. The `Add` and `AddRange` of these lists return a new
   list, so a call whose result is not used does nothing.
7. **In a class derived from `UserStateBase`**, keep the `UserProfile` you create in a variable or field of
   your own while you enrich it.
8. **Update a server and its clients together** if a profile passes between them. In JSON
   `directoryGroupsRaw` and `directoryRolesRaw` are now `directoryGroups` and `directoryRoles`, and one
   version does not read the other's.

## What Didn't Change

- The names and numbers of `BlazorWasm` (0), `MauiHybrid` (1), `Console` (2), `WebApi` (3) and
  `WebApp` (4). Numbers 5 and 6 are not reused.
- `UserProfile` itself, which enrichers fill in as before.
- Every other public type and member.

## Downstream Package Impact

Every Cirreum package moves to `net11.0` with its own major and re-pins Kernel. Of those,
`Cirreum.Introspection` names `Function` in one test.

`Cirreum.Contracts` exposes the profile on `OperationContext` and `AuthorizationContext`, so it needs its
7.0.0-preview.2 with Kernel 3.0.0-preview.2. Its preview.1 fails at run time when it reads a profile.