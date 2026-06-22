using System.Net;
using System.Net.Http.Json;
using CleanArchitectureTemplate.Domain.Ocorrencias;
using CleanArchitectureTemplate.Infrastructure.Persistence;
using CleanArchitectureTemplate.SharedKernel.Pagination;
using Microsoft.Extensions.DependencyInjection;

namespace CleanArchitectureTemplate.IntegrationTests;

public sealed class OcorrenciasEndpointTests(ApiFactory factory)
    : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task GetReturnsPagedAndFilteredOccurrences()
    {
        await SeedAsync();
        using var client = factory.CreateClient();

        var response = await client.GetAsync(
            "/api/ocorrencias?page=1&pageSize=1&status=Aberta&search=Falha");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result =
            await response.Content.ReadFromJsonAsync<PagedResult<OcorrenciaResponse>>();

        Assert.NotNull(result);
        Assert.Equal(1, result.TotalItems);
        Assert.Single(result.Items);
        Assert.Equal("Falha de integração", result.Items[0].Titulo);
    }

    private async Task SeedAsync()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        if (context.Ocorrencias.Any())
        {
            return;
        }

        context.Ocorrencias.AddRange(
            Ocorrencia.Criar("Falha de integração", DateTime.UtcNow),
            Ocorrencia.Criar("Outro registro", DateTime.UtcNow.AddMinutes(-1)));

        await context.SaveChangesAsync();
    }

    private sealed class OcorrenciaResponse
    {
        public int Id { get; init; }
        public string Titulo { get; init; } = string.Empty;
        public string Status { get; init; } = string.Empty;
        public DateTime CriadoEm { get; init; }
    }
}
