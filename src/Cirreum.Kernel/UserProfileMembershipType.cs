namespace Cirreum;

/// <summary>
/// What a <see cref="UserProfileMembership"/> is a membership of.
/// </summary>
public enum UserProfileMembershipType {

	/// <summary>
	/// Not specified.
	/// </summary>
	None,

	/// <summary>
	/// A role in the identity provider's directory, such as an Entra ID administrator role. Not one of the
	/// application's own roles; those are in <see cref="IReadOnlyUserProfile.Roles"/>.
	/// </summary>
	DirectoryRole,

	/// <summary>
	/// A group in the identity provider's directory.
	/// </summary>
	DirectoryGroup

}