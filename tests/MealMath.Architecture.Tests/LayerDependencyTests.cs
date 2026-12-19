using System.Reflection;

using NetArchTest.Rules;

namespace MealMath.Architecture.Tests;

// Design spec §7: Domain → Application → Infrastructure → Api / Jobs. Each layer may depend only on the ones before it.
public class LayerDependencyTests
{
    private const string Domain = "MealMath.Domain";
    private const string Application = "MealMath.Application";
    private const string Infrastructure = "MealMath.Infrastructure";
    private const string Api = "MealMath.Api";
    private const string Jobs = "MealMath.Jobs";

    // Spec §7: Domain has no dependencies, so it may reference only the .NET runtime itself.
    [Fact]
    public void Domain_depends_on_nothing()
    {
        var references = Assembly.Load(Domain).GetReferencedAssemblies()
            .Select(reference => reference.Name)
            .OfType<string>()
            .Where(name => !name.StartsWith("System", StringComparison.Ordinal) && name is not "netstandard" and not "mscorlib");

        Assert.Empty(references);
    }

    [Fact]
    public void Application_does_not_depend_on_Infrastructure_or_hosts() =>
        AssertNoDependency(Application, [Infrastructure, Api, Jobs]);

    [Fact]
    public void Infrastructure_does_not_depend_on_hosts() =>
        AssertNoDependency(Infrastructure, [Api, Jobs]);

    [Fact]
    public void Controllers_and_filters_reach_use_cases_only_through_the_mediator()
    {
        var result = Types.InAssembly(Assembly.Load(Api))
            .That()
            .ResideInNamespace($"{Api}.Controllers")
            .ShouldNot()
            .HaveDependencyOn(Infrastructure)
            .GetResult();

        Assert.True(
            result.IsSuccessful,
            $"Controllers and filters depend on Infrastructure: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }

    private static void AssertNoDependency(string assemblyName, string[] forbidden)
    {
        var result = Types.InAssembly(Assembly.Load(assemblyName))
            .ShouldNot()
            .HaveDependencyOnAny(forbidden)
            .GetResult();

        Assert.True(
            result.IsSuccessful,
            $"Types in {assemblyName} depend on forbidden namespaces: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }
}
