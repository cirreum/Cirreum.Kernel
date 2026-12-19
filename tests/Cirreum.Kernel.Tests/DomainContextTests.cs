namespace Cirreum.Kernel.Tests;

using System.Diagnostics;

/// <summary>
/// Covers the runtime type values and the activity kind chosen for an entry-point span.
/// </summary>
public class DomainContextTests {

	[Theory]
	[InlineData(DomainRuntimeType.BlazorWasm, 0)]
	[InlineData(DomainRuntimeType.MauiHybrid, 1)]
	[InlineData(DomainRuntimeType.Console, 2)]
	[InlineData(DomainRuntimeType.WebApi, 3)]
	[InlineData(DomainRuntimeType.WebApp, 4)]
	public void Runtime_type_numbers_are_fixed(DomainRuntimeType type, int expected) {
		((int)type).Should().Be(expected);
	}

	[Theory]
	[InlineData(5)]
	[InlineData(6)]
	public void Numbers_of_removed_runtime_types_are_not_reused(int number) {
		Enum.IsDefined((DomainRuntimeType)number).Should().BeFalse();
	}

	[Theory]
	[InlineData(DomainRuntimeType.BlazorWasm, ActivityKind.Internal)]
	[InlineData(DomainRuntimeType.MauiHybrid, ActivityKind.Internal)]
	[InlineData(DomainRuntimeType.Console, ActivityKind.Server)]
	[InlineData(DomainRuntimeType.WebApi, ActivityKind.Server)]
	[InlineData(DomainRuntimeType.WebApp, ActivityKind.Server)]
	public void Entry_point_uses_the_host_kind_when_no_activity_is_current(DomainRuntimeType type, ActivityKind expected) {
		var hostKind = DomainContext.ResolveHostActivityKind(type);

		DomainContext.ResolveEntryPointActivityKind(hostKind, current: null).Should().Be(expected);
	}

	[Theory]
	[InlineData(ActivityKind.Server)]
	[InlineData(ActivityKind.Internal)]
	public void Entry_point_is_internal_when_any_activity_is_current(ActivityKind currentKind) {
		using var source = new ActivitySource("Cirreum.Kernel.Tests.EntryPoint");
		using var listener = new ActivityListener {
			ShouldListenTo = s => s == source,
			Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllData
		};
		ActivitySource.AddActivityListener(listener);
		using var current = source.StartActivity("current", currentKind);
		current.Should().NotBeNull();

		DomainContext.ResolveEntryPointActivityKind(ActivityKind.Server, current)
			.Should().Be(ActivityKind.Internal);
	}

}