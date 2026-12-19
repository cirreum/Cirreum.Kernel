namespace Cirreum.Kernel.Tests;

/// <summary>
/// Covers conversion of a local time that daylight saving skips or repeats.
/// </summary>
public class DateTimeClockTests {

	private const string NewYork = "America/New_York";

	[Fact]
	public void InTimeZone_converts_a_local_time_skipped_by_daylight_saving() {
		// 2026-03-08 02:30 does not exist in New York; the clock goes from 02:00 to 03:00.
		var skipped = new DateTime(2026, 3, 8, 2, 30, 0, DateTimeKind.Unspecified);

		var result = CreateClock().InTimeZone(skipped, NewYork);

		result.Should().Be(new DateTimeOffset(2026, 3, 8, 3, 30, 0, TimeSpan.FromHours(-4)));
		result.Offset.Should().Be(TimeSpan.FromHours(-4));
	}

	[Fact]
	public void InTimeZone_reads_a_repeated_local_time_as_standard_time() {
		// 2026-11-01 01:30 happens twice in New York.
		var repeated = new DateTime(2026, 11, 1, 1, 30, 0, DateTimeKind.Unspecified);

		var result = CreateClock().InTimeZone(repeated, NewYork);

		result.Should().Be(new DateTimeOffset(2026, 11, 1, 1, 30, 0, TimeSpan.FromHours(-5)));
		result.Offset.Should().Be(TimeSpan.FromHours(-5));
	}

	private static IDateTimeClock CreateClock() => new TestClock();

	private sealed class TestClock : IDateTimeClock {
		public TimeProvider TimeProvider { get; } = new NewYorkTimeProvider();
		public string LocalTimeZoneId => NewYork;
	}

	private sealed class NewYorkTimeProvider : TimeProvider {
		public override TimeZoneInfo LocalTimeZone { get; } = TimeZoneInfo.FindSystemTimeZoneById(NewYork);
	}

}