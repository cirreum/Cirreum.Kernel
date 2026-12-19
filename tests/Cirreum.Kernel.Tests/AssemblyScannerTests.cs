namespace Cirreum.Kernel.Tests;

public sealed class AssemblyScannerTests {

	[Theory]
	[InlineData("Violations.Domain")]
	[InlineData("SystemsHub")]
	[InlineData("AzureOps.Domain")]
	[InlineData("ScalarFields")]
	public void Application_assembly_that_only_starts_like_a_library_is_scanned(string name) {
		AssemblyScanner.IsExcludedName(name, null, false).Should().BeFalse();
	}

	[Theory]
	[InlineData("System")]
	[InlineData("system.text.json")]
	[InlineData("Microsoft.Extensions.Logging")]
	[InlineData("Azure.Core")]
	[InlineData("AWSSDK.Core")]
	[InlineData("Polly")]
	public void Library_assembly_is_excluded(string name) {
		AssemblyScanner.IsExcludedName(name, null, false).Should().BeTrue();
	}

	[Theory]
	[InlineData("Contoso.Web")]
	[InlineData("ContosoWeb")]
	public void Custom_exclusion_is_a_plain_prefix(string name) {
		AssemblyScanner.IsExcludedName(name, ["Contoso"], false).Should().BeTrue();
		AssemblyScanner.IsExcludedName(name, ["contoso"], true).Should().BeTrue();
	}

	[Fact]
	public void Ignoring_the_defaults_scans_libraries() {
		AssemblyScanner.IsExcludedName("System.Text.Json", null, true).Should().BeFalse();
	}
}