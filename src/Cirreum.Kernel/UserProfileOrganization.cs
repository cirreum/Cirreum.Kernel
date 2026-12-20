namespace Cirreum;

using System.Collections.Immutable;
using System.Text.Json.Serialization;

/// <summary>
/// Represents organizational information across different identity providers.
/// Normalizes various organizational concepts like tenants, realms, and workspaces.
/// </summary>
/// <remarks>
/// Immutable. Use a <c>with</c> expression to change one on a profile.
/// </remarks>
public record UserProfileOrganization {

	/// <summary>
	/// An organization with no information. One object for the whole process.
	/// </summary>
	public static UserProfileOrganization Empty { get; } = new() {
		OrganizationId = "None"
	};

	[JsonIgnore]
	public bool IsEmpty => this.OrganizationId is null or "" or "None";

	/// <summary>
	/// Required. Unique identifier for the organization, normalized across providers
	/// </summary>
	public required string OrganizationId { get; init; }

	/// <summary>
	/// Display name of the organization
	/// </summary>
	public string? OrganizationName { get; init; }

	/// <summary>
	/// Organizational roles the user has been assigned.
	/// </summary>
	public ImmutableList<UserProfileMembership> DirectoryRoles { get; init => field = value ?? []; } = [];

	/// <summary>
	/// Organizational groups the user is a member-of.
	/// </summary>
	public ImmutableList<UserProfileMembership> DirectoryGroups { get; init => field = value ?? []; } = [];

	/// <summary>
	/// Additional provider-specific metadata
	/// </summary>
	public ImmutableDictionary<string, object> Metadata { get; init => field = value ?? ImmutableDictionary<string, object>.Empty; }
		= ImmutableDictionary<string, object>.Empty;

}
