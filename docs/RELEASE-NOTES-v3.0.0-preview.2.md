# Cirreum.Kernel 3.0.0-preview.2 — Read-only profiles

The second preview of Cirreum.Kernel 3.0.0. It changes who can write to a user's profile.

## What's in this preview

**A profile is read-only outside enrichment.** A host builds a `UserProfile`, and an enricher fills it in.
Everything else now reads it as `IReadOnlyUserProfile`: `IUserState.Profile`, `UserProfile.Anonymous` and the
role checks. A handler can no longer change its caller's profile, or the one that all anonymous callers
share, by accident. Enrichers do not change.

**`UserProfileOrganization` is immutable.** Profiles used to share one empty organization whose lists could
be added to, so one user's groups could appear in another user's profile. Version 2.4.2 fixed that by
giving each profile its own. Now the shared object cannot be changed at all.

**Enrichers can set directory roles.** `DirectoryRoles` could be read but not set from another package.

Everything in 3.0.0-preview.1 and 2.4.2 is included.

## Compatibility

Breaking: see [MIGRATION-v3.md](MIGRATION-v3.md). Two points to know first:

- Use it with `Cirreum.Contracts` 7.0.0-preview.2 or later. Contracts 7.0.0-preview.1 was built against the old
  profile type and fails at run time when it reads a profile.
- Update a server and its clients together if a profile passes between them. Two JSON names have changed.

This is a prerelease; the 3.0.0 surface may still change before GA.

## See also

- [MIGRATION-v3.md](MIGRATION-v3.md)
- [CHANGELOG.md](CHANGELOG.md) — `[Unreleased]` collects every 3.0.0 change across the previews.
