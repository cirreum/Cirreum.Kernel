namespace Cirreum.Kernel.Tests;

using System.Security.Claims;

public class UserProfileTests {

	private static UserProfile ProfileFor(params Claim[] claims) =>
		new(new ClaimsPrincipal(new ClaimsIdentity(claims, "test")), TimeZoneInfo.Utc.Id);

	[Theory]
	[InlineData(null)]
	[InlineData("tenant-1")]
	public void Profiles_do_not_share_organization_lists(string? tenantId) {
		Claim[] claims = tenantId is null ? [] : [new Claim("tid", tenantId)];
		var first = ProfileFor(claims);
		var second = ProfileFor(claims);

		first.Organization.DirectoryGroupsRaw.Add(new("finance", "Finance", UserProfileMembershipType.DirectoryGroup));
		first.Organization.Metadata["plan"] = "gold";

		first.Organization.DirectoryGroups.Should().ContainSingle();
		second.Organization.DirectoryGroups.Should().BeEmpty();
		second.Organization.Metadata.Should().BeEmpty();
		ProfileFor(claims).Organization.DirectoryGroups.Should().BeEmpty();
	}

	[Fact]
	public void Profile_without_a_tenant_has_an_empty_organization() {
		var organization = ProfileFor().Organization;

		organization.IsEmpty.Should().BeTrue();
		organization.OrganizationId.Should().Be("None");
	}

}
