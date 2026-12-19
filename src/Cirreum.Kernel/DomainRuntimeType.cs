namespace Cirreum;

/// <summary>
/// The support runtime types.
/// </summary>
/// <remarks>
/// The values are compiled into consuming assemblies, so a member never changes its number and
/// the number of a removed member is never reused.
/// </remarks>
public enum DomainRuntimeType {
	/// <summary>
	/// A Blazor WASM client application.
	/// </summary>
	BlazorWasm = 0,
	/// <summary>
	/// A MAUI Blazor Hybrid client application.
	/// </summary>
	MauiHybrid = 1,
	/// <summary>
	/// A backend console application: a daemon, worker, scheduled job or operator tool that runs
	/// with the application's own credentials and no signed-in user.
	/// </summary>
	Console = 2,
	/// <summary>
	/// A server that hosts a Web API (Jwt/Authorization)
	/// </summary>
	WebApi = 3,
	/// <summary>
	/// A server that hosts a Web APP (OIDC/Authentication)
	/// </summary>
	WebApp = 4,
	/// <summary>
	/// A serverless function application (Azure Functions, AWS Lambda, etc.)
	/// </summary>
	Function = 5,
	/// <summary>
	/// A unit test runtime.
	/// </summary>
	UnitTest = 6
}
