namespace Cirreum;

using System.Diagnostics;

/// <summary>
/// Provides shared context and configuration keys for the Cirreum domain framework.
/// </summary>
public static class DomainContext {

	/// <summary>
	/// The key used to store the resolved <see cref="DomainRuntimeType"/> in the
	/// <see cref="Microsoft.Extensions.Hosting.IHostApplicationBuilder.Properties"/> dictionary
	/// during application configuration and setup.
	/// </summary>
	public const string RuntimeTypeKey = "Cirreum:DomainRuntimeType";

	private static bool _initialized = false;
	private static ActivityKind _hostActivityKind = ActivityKind.Internal;

	internal static void Initialize(IDomainEnvironment domainEnvironment) {
		if (!_initialized) {
			_initialized = true;
			Environment = domainEnvironment.EnvironmentName;
			RuntimeType = domainEnvironment.RuntimeType;
			_hostActivityKind = ResolveHostActivityKind(domainEnvironment.RuntimeType);
		}
	}

	/// <summary>
	/// The environment name resolved at framework initialization (e.g., "Development",
	/// "Production"). Read by higher layers (e.g., <c>OperationContext</c> in
	/// Cirreum.Contracts) for diagnostic context. Set internally via <see cref="Initialize"/>.
	/// </summary>
	public static string Environment { get; private set; } = "Development";

	/// <summary>
	/// The <see cref="DomainRuntimeType"/> the host bootstrapped under (WebApi, BlazorWasm,
	/// Console, etc.). Read by higher layers for runtime-aware behavior. Set internally
	/// via <see cref="Initialize"/>.
	/// </summary>
	public static DomainRuntimeType RuntimeType { get; private set; } = DomainRuntimeType.WebApi;

	/// <summary>
	/// The OpenTelemetry <see cref="ActivityKind"/> for a span that may be the point where work
	/// <em>enters</em> this host: <see cref="ActivityKind.Internal"/> when an activity is already
	/// current, otherwise the kind that suits <see cref="RuntimeType"/>.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Evaluated on every read. An activity that is already current means the work entered earlier —
	/// an ASP.NET Core request, or an enclosing operation — so a second entry span would count the
	/// same work twice. With none current, the span is the entry point:
	/// <see cref="ActivityKind.Server"/> on a server or console host, and
	/// <see cref="ActivityKind.Internal"/> on a client, where dispatching is not an outbound call.
	/// </para>
	/// <para>
	/// <b>Use this only for a span that can be an entry point.</b> <see cref="ActivityKind"/>
	/// describes the role a single span plays in a trace, not the role of the process emitting it.
	/// Conductor's operation dispatch and domain-event publish are its only consumers.
	/// </para>
	/// <para>
	/// <b>Everywhere else, state the intrinsic kind.</b> A span's role does not change with the host:
	/// an outbound HTTP call is <see cref="ActivityKind.Client"/> whether it originates from a web
	/// API, a console, or a WebAssembly client; publishing to a broker is
	/// <see cref="ActivityKind.Producer"/>; consuming from one is
	/// <see cref="ActivityKind.Consumer"/>; startup and in-process work is
	/// <see cref="ActivityKind.Internal"/>. Using this property for those would, on a server host,
	/// mark an outbound call as <see cref="ActivityKind.Server"/> — a span claiming to receive a
	/// request it is actually making.
	/// </para>
	/// <para>
	/// When adding telemetry to a track that has none, the question to ask is not "which kind does
	/// this host use" but "does this span receive work, send work, or neither." Pass the kind
	/// explicitly even when it is <see cref="ActivityKind.Internal"/> — the default is the same, but
	/// stating it records that the choice was made.
	/// </para>
	/// </remarks>
	public static ActivityKind EntryPointActivityKind =>
		ResolveEntryPointActivityKind(_hostActivityKind, Activity.Current);

	internal static ActivityKind ResolveEntryPointActivityKind(ActivityKind hostKind, Activity? current) =>
		current is null ? hostKind : ActivityKind.Internal;

	internal static ActivityKind ResolveHostActivityKind(DomainRuntimeType runtimeType) {
		return runtimeType switch {

			// Hosts that receive work: requests, jobs and background work
			DomainRuntimeType.WebApi => ActivityKind.Server,
			DomainRuntimeType.WebApp => ActivityKind.Server,
			DomainRuntimeType.Console => ActivityKind.Server,

			// Clients dispatch in-process; the calls they make carry their own Client spans
			_ => ActivityKind.Internal
		};
	}

}
