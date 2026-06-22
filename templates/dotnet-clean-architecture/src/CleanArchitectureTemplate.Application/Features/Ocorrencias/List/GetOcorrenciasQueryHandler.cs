using CleanArchitectureTemplate.Application.Abstractions.Persistence;
using CleanArchitectureTemplate.Application.Features.Ocorrencias.Dtos;
using CleanArchitectureTemplate.SharedKernel.Cqrs;
using CleanArchitectureTemplate.SharedKernel.Pagination;

namespace CleanArchitectureTemplate.Application.Features.Ocorrencias.List;

public sealed class GetOcorrenciasQueryHandler(IOcorrenciaRepository repository)
    : IQueryHandler<GetOcorrenciasQuery, PagedResult<OcorrenciaListItemDto>>
{
    public Task<PagedResult<OcorrenciaListItemDto>> HandleAsync(
        GetOcorrenciasQuery query,
        CancellationToken cancellationToken = default)
    {
        return repository.GetPagedAsync(
            query.Page,
            query.Status,
            query.Search,
            query.Pagination,
            cancellationToken);
    }
}
