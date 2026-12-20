namespace Cirreum;

using System.Collections.Immutable;
using System.Text.Json.Serialization;

/// <summary>
/// A user's profile, as everything but an enricher sees it.
/// </summary>
/// <remarks>
/// It is written to JSON as a <see cref="UserProfile"/>. Read it back as one.
/// </remarks>
[JsonDerivedType(typeof(UserProfile))]
public interface IReadOnlyUserProfile {

	/// <inheritdoc cref="UserProfile.IsEnriched"/>
	bool IsEnriched { get; }

	/// <inheritdoc cref="UserProfile.Id"/>
	string Id { get; }

	/// <inheritdoc cref="UserProfile.Name"/>
	string Name { get; }

	/// <inheritdoc cref="UserProfile.Roles"/>
	ImmutableHashSet<string> Roles { get; }

	/// <inheritdoc cref="UserProfile.Issuer"/>
	string? Issuer { get; }

	/// <summary>The given (first) name.</summary>
	string? GivenName { get; }

	/// <summary>The family (last) name.</summary>
	string? FamilyName { get; }

	/// <summary>The middle name.</summary>
	string? MiddleName { get; }

	/// <summary>The casual name.</summary>
	string? Nickname { get; }

	/// <inheritdoc cref="UserProfile.Picture"/>
	string Picture { get; }

	/// <summary>The date of birth, as text.</summary>
	string Birthdate { get; }

	/// <summary>The time zone id.</summary>
	string TimeZone { get; }

	/// <summary>The short date pattern.</summary>
	string DateFormat { get; }

	/// <summary>The short time pattern.</summary>
	string TimeFormat { get; }

	/// <summary>The culture name.</summary>
	string Locale { get; }

	/// <inheritdoc cref="UserProfile.Email"/>
	string? Email { get; }

	/// <inheritdoc cref="UserProfile.EmailVerified"/>
	bool? EmailVerified { get; }

	/// <inheritdoc cref="UserProfile.PhoneNumber"/>
	string? PhoneNumber { get; }

	/// <inheritdoc cref="UserProfile.PhoneNumberVerified"/>
	bool? PhoneNumberVerified { get; }

	/// <inheritdoc cref="UserProfile.PhoneNumbers"/>
	IReadOnlyList<string>? PhoneNumbers { get; }

	/// <summary>The postal address.</summary>
	UserProfileAddress? Address { get; }

	/// <summary>The organization (tenant) the user belongs to.</summary>
	UserProfileOrganization Organization { get; }

	/// <summary>The company name.</summary>
	string? Company { get; }

	/// <summary>The department.</summary>
	string? Department { get; }

	/// <summary>The job title.</summary>
	string? JobTitle { get; }

	/// <summary>The employee id.</summary>
	string? EmployeeId { get; }

	/// <summary>The employee type.</summary>
	string? EmployeeType { get; }

	/// <summary>The office location.</summary>
	string? OfficeLocation { get; }

	/// <summary>The manager.</summary>
	string? Manager { get; }

	/// <summary>The cost center.</summary>
	string? CostCenter { get; }

	/// <summary>The division.</summary>
	string? Division { get; }

	/// <inheritdoc cref="UserProfile.Oid"/>
	string? Oid { get; }

	/// <inheritdoc cref="UserProfile.Upn"/>
	string? Upn { get; }

	/// <inheritdoc cref="UserProfile.DisplayName"/>
	string? DisplayName { get; }

	/// <inheritdoc cref="UserProfile.PreferredUserName"/>
	string? PreferredUserName { get; }

	/// <inheritdoc cref="UserProfile.CreatedAt"/>
	DateTimeOffset CreatedAt { get; }

	/// <inheritdoc cref="UserProfile.UpdatedAt"/>
	DateTimeOffset UpdatedAt { get; }

	/// <inheritdoc cref="UserProfile.AdditionalData"/>
	IReadOnlyDictionary<string, string> AdditionalData { get; }

}
