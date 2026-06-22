using CleanArchitectureTemplate.Application.Features.Ocorrencias.Dtos;
using CleanArchitectureTemplate.SharedKernel.Cqrs;
using CleanArchitectureTemplate.SharedKernel.Pagination;

namespace CleanArchitectureTemplate.Application.Features.Ocorrencias.List;

public sealed record GetOcorrenciasQuery(
    PageRequest Page,
    string? Status,
    string? Search,
    PaginationOptions Pagination)
    : IQuery<PagedResult<OcorrenciaListItemDto>>;
