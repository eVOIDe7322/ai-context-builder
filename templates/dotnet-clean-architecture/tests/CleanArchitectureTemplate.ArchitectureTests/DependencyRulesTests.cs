using CleanArchitectureTemplate.Domain.Ocorrencias;
using CleanArchitectureTemplate.Infrastructure.Persistence;
using NetArchTest.Rules;

namespace CleanArchitectureTemplate.ArchitectureTests;

public sealed class DependencyRulesTests
{
    private const string ApplicationNamespace = "CleanArchitectureTemplate.Application";
    private const string InfrastructureNamespace = "CleanArchitectureTemplate.Infrastructure";
    private const string ApiNamespace = "CleanArchitectureTemplate.Api";

    [Fact]
    public void DomainDoesNotDependOnOuterLayers()
    {
        var result = Types.InAssembly(typeof(Ocorrencia).Assembly)
            .ShouldNot()
            .HaveDependencyOnAny(
                ApplicationNamespace,
                InfrastructureNamespace,
                ApiNamespace)
            .GetResult();

        Assert.True(result.IsSuccessful);
    }

    [Fact]
    public void ApplicationDoesNotDependOnInfrastructureOrApi()
    {
        var result = Types
            .InAssembly(typeof(Application.DependencyInjection).Assembly)
            .ShouldNot()
            .HaveDependencyOnAny(InfrastructureNamespace, ApiNamespace)
            .GetResult();

        Assert.True(result.IsSuccessful);
    }

    [Fact]
    public void InfrastructureDoesNotDependOnApi()
    {
        var result = Types.InAssembly(typeof(AppDbContext).Assembly)
            .ShouldNot()
            .HaveDependencyOn(ApiNamespace)
            .GetResult();

        Assert.True(result.IsSuccessful);
    }
}
