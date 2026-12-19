using System.Reflection;

using NetArchTest.Rules;

namespace MealMath.Architecture.Tests;

public class ModuleBoundaryTests
{
    private const string SharedKernel = "MealMath.SharedKernel";
    private const string Persistence = "MealMath.Persistence";
    private const string Api = "MealMath.Api";
    private static readonly string[] Layers = ["Domain", "Application", "Infrastructure", "Contracts"];

    private static readonly string[] MealMathAssemblies = Directory
        .GetFiles(AppContext.BaseDirectory, "MealMath.*.dll")
        .Select(Path.GetFileNameWithoutExtension)
        .OfType<string>()
        .ToArray();

    private static readonly string[] ModuleAssemblies = MealMathAssemblies
        .Where(name => name.Split('.') is [_, _, var layer] && Layers.Contains(layer))
        .ToArray();

    public static TheoryData<string> Modules => new(ModuleAssemblies.Select(ModuleOf).Distinct());

    [Fact]
    public void Module_assemblies_are_discovered() => Assert.NotEmpty(ModuleAssemblies);

    [Theory]
    [MemberData(nameof(Modules))]
    public void Domain_depends_only_on_SharedKernel(string module)
    {
        var domain = $"MealMath.{module}.Domain";

        AssertNoDependency(domain, MealMathAssemblies.Except([domain, SharedKernel]));
    }

    [Theory]
    [MemberData(nameof(Modules))]
    public void Application_does_not_depend_on_Infrastructure(string module) =>
        AssertNoDependency($"MealMath.{module}.Application", [$"MealMath.{module}.Infrastructure"]);

    [Theory]
    [MemberData(nameof(Modules))]
    public void Modules_reference_each_other_only_through_Contracts(string module)
    {
        var otherModulesInternals = ModuleAssemblies
            .Where(name => ModuleOf(name) != module && !name.EndsWith(".Contracts", StringComparison.Ordinal));

        foreach (var assembly in ModuleAssemblies.Where(name => ModuleOf(name) == module))
        {
            AssertNoDependency(assembly, otherModulesInternals);
        }
    }

    [Fact]
    public void SharedKernel_depends_on_no_module() =>
        AssertNoDependency(SharedKernel, MealMathAssemblies.Except([SharedKernel]));

    [Fact]
    public void Persistence_depends_on_no_module() =>
        AssertNoDependency(Persistence, ModuleAssemblies);

    [Fact]
    public void Controllers_and_filters_reach_modules_only_through_Contracts()
    {
        var result = Types.InAssembly(Assembly.Load(Api))
            .That()
            .ResideInNamespace($"{Api}.Controllers")
            .ShouldNot()
            .HaveDependencyOnAny(ModuleAssemblies.Where(name => !name.EndsWith(".Contracts", StringComparison.Ordinal)).ToArray())
            .GetResult();

        Assert.True(
            result.IsSuccessful,
            $"Controllers and filters depend on module internals: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }

    private static string ModuleOf(string assemblyName) => assemblyName.Split('.')[1];

    private static void AssertNoDependency(string assemblyName, IEnumerable<string> forbidden)
    {
        var result = Types.InAssembly(Assembly.Load(assemblyName))
            .ShouldNot()
            .HaveDependencyOnAny(forbidden.ToArray())
            .GetResult();

        Assert.True(
            result.IsSuccessful,
            $"Types in {assemblyName} depend on forbidden assemblies: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }
}
