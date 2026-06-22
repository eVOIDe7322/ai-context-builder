using CleanArchitectureTemplate.Application.Abstractions.Persistence;
using CleanArchitectureTemplate.Application.Features.Ocorrencias.Dtos;
using CleanArchitectureTemplate.Domain.Ocorrencias;
using CleanArchitectureTemplate.Infrastructure.Persistence.Pagination;
using CleanArchitectureTemplate.SharedKernel.Pagination;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitectureTemplate.Infrastructure.Persistence.Repositories;

public sealed class OcorrenciaRepository(AppDbContext context) : IOcorrenciaRepository
{
    public async Task AddAsync(
        Ocorrencia ocorrencia,
        CancellationToken cancellationToken = default)
    {
        await context.Ocorrencias.AddAsync(ocorrencia, cancellationToken);
    }

    public async Task<PagedResult<OcorrenciaListItemDto>> GetPagedAsync(
        PageRequest request,
        string? status,
        string? search,
        PaginationOptions paginationOptions,
        CancellationToken cancellationToken = default)
    {
        var query = context.Ocorrencias
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status))
        {
            var normalizedStatus = status.Trim();
            query = query.Where(x => x.Status == normalizedStatus);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var normalizedSearch = search.Trim();
            query = query.Where(x => x.Titulo.Contains(normalizedSearch));
        }

        var projectedQuery = query
            .OrderByDescending(x => x.CriadoEm)
            .ThenByDescending(x => x.Id)
            .Select(x => new OcorrenciaListItemDto
            {
                Id = x.Id,
                Titulo = x.Titulo,
                Status = x.Status,
                CriadoEm = x.CriadoEm
            });

        return await projectedQuery.ToPagedResultAsync(
            request,
            paginationOptions,
            cancellationToken);
    }
}
