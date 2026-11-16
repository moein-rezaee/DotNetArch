using DotNetArch.Core.Operations;
using Xunit;

namespace DotNetArch.Core.Tests;

/// <summary>AC-70 (R-K17): the five composition-specific operations are deprecated aliases.</summary>
public sealed class DeprecatedOperationsTests
{
    public static IEnumerable<object[]> Names => new[]
    {
        new object[] { "describe_module" },
        new object[] { "describe_settings" },
        new object[] { "add_composition" },
        new object[] { "split_registration" },
        new object[] { "scaffold_adapter" },
    };

    [Theory]
    [MemberData(nameof(Names))]
    public void Description_starts_with_the_notice(string name)
    {
        var operation = OperationRegistry.Find(name);
        Assert.NotNull(operation);
        Assert.StartsWith("DEPRECATED (", operation!.Description, StringComparison.Ordinal);
    }

    [Fact]
    public void A_run_starts_with_a_warning_and_keeps_the_plan()
    {
        var operation = Deprecation.Mark(new OperationDefinition(
            "demo", "does a thing", OperationKind.Mutating, Array.Empty<OperationParameter>(),
            _ => new OperationResult(true, "demo: plan")));
        var result = operation.Run(new OperationRequest(new Dictionary<string, string>(), false));
        Assert.True(result.Ok);
        Assert.StartsWith("warning: demo is deprecated", result.Text, StringComparison.Ordinal);
        Assert.EndsWith("demo: plan", result.Text, StringComparison.Ordinal);
        Assert.DoesNotContain("Corevia", result.Text, StringComparison.OrdinalIgnoreCase);
    }
}
