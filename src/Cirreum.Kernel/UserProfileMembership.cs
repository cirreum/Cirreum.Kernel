namespace Cirreum;

/// <summary>
/// A directory group or role that a user belongs to.
/// </summary>
/// <param name="Id">The identifier of the group or role, as the identity provider gives it.</param>
/// <param name="DisplayName">The name to show. A group read from a token claim has only its id here.</param>
/// <param name="Type">Whether it is a group or a role.</param>
public record UserProfileMembership(
	string Id,
	string DisplayName,
	UserProfileMembershipType Type) { }