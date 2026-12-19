# Cirreum.Kernel 2.4.0 — One entry span per request

## Why this release exists

On a server host, Conductor marked every operation and every domain event as a `Server` span, on top
of the one ASP.NET Core already emits for the request. Azure Monitor records `Server` spans as
requests, so one HTTP call that dispatched an operation and published two events counted as four.

## What's new

**`DomainContext.EntryPointActivityKind` looks at the current activity.** If one is current, the work
entered earlier and the property returns `Internal`. If none is, this span is the entry point and
the property returns the host's kind:

| Host | Before | Now |
|---|---|---|
| `WebApi`, `WebApp` | `Server` | `Server` |
| `Console` | `Client` | `Server` |
| `BlazorWasm`, `MauiHybrid` | `Client` | `Internal` |

Work a server or console host starts itself, with no request around it, still appears as a request.

**`IDateTimeClock.InTimeZone` accepts a local time that daylight saving skips.** It threw
`ArgumentException`; it now moves the time forward by the length of the gap, so 02:30 on the day the
clock jumps from 02:00 to 03:00 is read as 03:30.

## Compatibility

No API change and no code to edit. Request counts in dashboards and alerts built on `Server` spans
will drop; the operation and event spans are still emitted, as `Internal`.

## See also

- [CHANGELOG](CHANGELOG.md)