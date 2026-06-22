using CleanArchitectureTemplate.Domain.Ocorrencias;
using CleanArchitectureTemplate.Infrastructure.Persistence;
using CleanArchitectureTemplate.Infrastructure.Persistence.Pagination;
using CleanArchitectureTemplate.SharedKernel.Pagination;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitectureTemplate.UnitTests.Pagination;

public sealed class PaginationExtensionsTests
{
    [Fact]
    public async Task ToPagedResultReturnsRequestedOrderedPage()
    {
        await using var context = CreateContext();

        for (var index = 1; index <= 25; index++)
        {
            context.Ocorrencias.Add(Ocorrencia.Criar(
                $"Ocorrência {index}",
                new DateTime(2026, 1, index, 0, 0, 0, DateTimeKind.Utc)));
        }

        await context.SaveChangesAsync();

        var query = context.Ocorrencias
            .AsNoTracking()
            .OrderByDescending(x => x.CriadoEm)
            .Select(x => x.Titulo);

        var result = await query.ToPagedResultAsync(
            new PageRequest { Page = 2, PageSize = 10 },
            PaginationProfiles.Default);

        Assert.Equal(2, result.Page);
        Assert.Equal(10, result.PageSize);
        Assert.Equal(25, result.TotalItems);
        Assert.Equal(3, result.TotalPages);
        Assert.Equal("Ocorrência 15", result.Items[0]);
        Assert.True(result.HasPreviousPage);
        Assert.True(result.HasNextPage);
    }

    [Fact]
    public async Task ToSliceResultUsesOneExtraRowToDetectNextPage()
    {
        await using var context = CreateContext();

        for (var index = 1; index <= 6; index++)
        {
            context.Ocorrencias.Add(Ocorrencia.Criar(
                $"Ocorrência {index}",
                DateTime.UtcNow.AddMinutes(index)));
        }

        await context.SaveChangesAsync();

        var query = context.Ocorrencias
            .AsNoTracking()
            .OrderBy(x => x.Id)
            .Select(x => x.Id);

        var result = await query.ToSliceResultAsync(pageSize: 5);

        Assert.Equal(5, result.Items.Count);
        Assert.True(result.HasNextPage);
    }

    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }
}
