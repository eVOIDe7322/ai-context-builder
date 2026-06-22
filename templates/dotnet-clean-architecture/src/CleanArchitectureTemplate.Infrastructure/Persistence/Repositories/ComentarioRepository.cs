using CleanArchitectureTemplate.Application.Abstractions.Persistence;
using CleanArchitectureTemplate.Application.Features.Ocorrencias.Dtos;
using CleanArchitectureTemplate.Infrastructure.Persistence.Pagination;
using CleanArchitectureTemplate.SharedKernel.Pagination;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitectureTemplate.Infrastructure.Persistence.Repositories;

public sealed class ComentarioRepository(AppDbContext context) : IComentarioRepository
{
    public Task<PagedResult<ComentarioDto>> GetPagedByOcorrenciaAsync(
        int ocorrenciaId,
        PageRequest request,
        PaginationOptions paginationOptions,
        CancellationToken cancellationToken = default)
    {
        var query = context.Comentarios
            .AsNoTracking()
            .Where(x => x.OcorrenciaId == ocorrenciaId)
            .OrderByDescending(x => x.CriadoEm)
            .ThenByDescending(x => x.Id)
            .Select(x => new ComentarioDto
            {
                Id = x.Id,
                Texto = x.Texto,
                CriadoEm = x.CriadoEm
            });

        return query.ToPagedResultAsync(
            request,
            paginationOptions,
            cancellationToken);
    }

    public Task<SliceResult<ComentarioDto>> GetSliceByOcorrenciaAsync(
        int ocorrenciaId,
        int? beforeId,
        int pageSize,
        int maxPageSize,
        CancellationToken cancellationToken = default)
    {
        var query = context.Comentarios
            .AsNoTracking()
            .Where(x => x.OcorrenciaId == ocorrenciaId);

        if (beforeId is > 0)
        {
            query = query.Where(x => x.Id < beforeId.Value);
        }

        var projectedQuery = query
            .OrderByDescending(x => x.Id)
            .Select(x => new ComentarioDto
            {
                Id = x.Id,
                Texto = x.Texto,
                CriadoEm = x.CriadoEm
            });

        return projectedQuery.ToSliceResultAsync(
            pageSize,
            maxPageSize,
            cancellationToken);
    }
}
