namespace Cirreum.Kernel.Tests;

using Cirreum.Security;
using System.Collections.Immutable;
using System.Reflection;
using System.Security.Claims;
using System.Text.Json;

public class UserProfileTests {

	private sealed class TestUserState : UserStateBase {
		public override bool IsAuthenticationComplete => true;
		public void Use(UserProfile profile) => this._profile = profile;
		public void CompleteEnrichment() => this.EnrichmentComplete();
	}

	private static readonly UserProfileMembership Finance =
		new("finance", "Finance", UserProfileMembershipType.DirectoryGroup);

	private static readonly UserProfileMembership Reader =
		new("reader", "Reader", UserProfileMembershipType.DirectoryRole);

	private static UserProfile ProfileFor(params Claim[] claims) =>
		new(new ClaimsPrincipal(new ClaimsIdentity(claims, "test", "name", "roles")), TimeZoneInfo.Utc.Id);

	/// <summary>A profile in which every property that can be set has a value of its own.</summary>
	private static UserProfile FullProfile() {
		var profile = ProfileFor(new("sub", "user-1"), new("name", "Ada"), new("roles", "app:user"), new("iss", "https://idp"));
		foreach (var property in typeof(UserProfile).GetProperties().Where(p => p.SetMethod is { IsPublic: true })) {
			if (property.PropertyType == typeof(string)) {
				property.SetValue(profile, $"a {property.Name}");
			}
		}
		profile.EmailVerified = true;
		profile.PhoneNumberVerified = false;
		profile.PhoneNumbers = ["555-0100"];
		profile.Address = new() { City = "Paris" };
		profile.Organization = new() {
			OrganizationId = "tenant-1",
			OrganizationName = "Contoso",
			DirectoryGroups = [Finance],
			DirectoryRoles = [Reader],
			Metadata = ImmutableDictionary<string, object>.Empty.Add("plan", "gold")
		};
		profile.CreatedAt = new(2026, 1, 2, 3, 4, 5, TimeSpan.Zero);
		profile.UpdatedAt = new(2026, 2, 3, 4, 5, 6, TimeSpan.Zero);
		profile.AdditionalData = new() { ["shoe"] = "42" };
		return profile;
	}

	[Theory]
	[InlineData(null)]
	[InlineData("tenant-1")]
	public void Profiles_do_not_share_groups(string? tenantId) {
		Claim[] claims = tenantId is null ? [] : [new Claim("tid", tenantId)];
		var first = ProfileFor(claims);
		var second = ProfileFor(claims);

		first.Organization = first.Organization with { DirectoryGroups = first.Organization.DirectoryGroups.Add(Finance) };

		first.Organization.DirectoryGroups.Should().Equal(Finance);
		second.Organization.DirectoryGroups.Should().BeEmpty();
		UserProfileOrganization.Empty.DirectoryGroups.Should().BeEmpty();
	}

	[Fact]
	public void Profile_without_a_tenant_has_the_empty_organization() {
		var organization = ProfileFor().Organization;

		organization.Should().BeSameAs(UserProfileOrganization.Empty);
		organization.IsEmpty.Should().BeTrue();
	}

	[Fact]
	public void Organization_has_nothing_that_can_be_changed() {
		var settable = typeof(UserProfileOrganization).GetProperties()
			.Where(p => p.SetMethod is { } set
				&& !set.ReturnParameter.GetRequiredCustomModifiers().Any(m => m.Name == "IsExternalInit"));

		settable.Should().BeEmpty();
	}

	[Fact]
	public void Read_only_profile_exposes_every_public_property_and_no_setter() {
		var readable = typeof(IReadOnlyUserProfile).GetProperties();

		readable.Should().OnlyContain(p => p.SetMethod == null);
		readable.Select(p => p.Name).Should().BeEquivalentTo(
			typeof(UserProfile).GetProperties(BindingFlags.Public | BindingFlags.Instance).Select(p => p.Name));
	}

	[Fact]
	public void Read_only_profile_shows_what_the_enricher_set() {
		var profile = FullProfile();
		IReadOnlyUserProfile read = profile;

		read.PhoneNumbers.Should().Equal("555-0100");
		read.AdditionalData.Should().ContainKey("shoe");
		read.IsInRole("APP:USER").Should().BeTrue();
	}

	[Fact]
	public void Enrichment_never_marks_the_anonymous_profile() {
		var anonymous = new TestUserState();
		var signedIn = new TestUserState();
		signedIn.Use(ProfileFor(new Claim("sub", "user-1")));

		anonymous.CompleteEnrichment();
		signedIn.CompleteEnrichment();

		UserProfile.Anonymous.IsEnriched.Should().BeFalse();
		anonymous.Profile.Should().BeSameAs(UserProfile.Anonymous);
		signedIn.Profile.IsEnriched.Should().BeTrue();
	}

	[Theory]
	[InlineData(true)]
	[InlineData(false)]
	public void Json_round_trip_keeps_everything(bool asInterface) {
		// An API returns the profile by either type; its client reads UserProfile.
		var profile = FullProfile();
		var json = asInterface
			? JsonSerializer.Serialize<IReadOnlyUserProfile>(profile, JsonSerializerOptions.Web)
			: JsonSerializer.Serialize(profile, JsonSerializerOptions.Web);

		var read = JsonSerializer.Deserialize<UserProfile>(json, JsonSerializerOptions.Web)!;

		read.Should().BeEquivalentTo(profile, options => options.Excluding(p => p.Organization.Metadata));
		read.Organization.Metadata["plan"].ToString().Should().Be("gold");
	}

	[Fact]
	public void Json_is_the_same_by_either_type() {
		var profile = FullProfile();

		JsonSerializer.Serialize<IReadOnlyUserProfile>(profile, JsonSerializerOptions.Web)
			.Should().Be(JsonSerializer.Serialize(profile, JsonSerializerOptions.Web));
	}

	[Fact]
	public void Json_with_null_or_missing_lists_reads_as_empty() {
		var read = JsonSerializer.Deserialize<UserProfileOrganization>(
			"""{"organizationId":"tenant-1","directoryGroups":null,"metadata":null}""", JsonSerializerOptions.Web)!;

		read.DirectoryGroups.Should().BeEmpty();
		read.DirectoryRoles.Should().BeEmpty();
		read.Metadata.Should().BeEmpty();
	}

}
