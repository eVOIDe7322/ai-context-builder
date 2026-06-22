using CleanArchitectureTemplate.Application.Features.Ocorrencias.Dtos;
using CleanArchitectureTemplate.Domain.Ocorrencias;
using CleanArchitectureTemplate.SharedKernel.Pagination;

namespace CleanArchitectureTemplate.Application.Abstractions.Persistence;

public interface IOcorrenciaRepository
{
    Task AddAsync(
        Ocorrencia ocorrencia,
        CancellationToken cancellationToken = default);

    Task<PagedResult<OcorrenciaListItemDto>> GetPagedAsync(
        PageRequest request,
        string? status,
        string? search,
        PaginationOptions paginationOptions,
        CancellationToken cancellationToken = default);
}
