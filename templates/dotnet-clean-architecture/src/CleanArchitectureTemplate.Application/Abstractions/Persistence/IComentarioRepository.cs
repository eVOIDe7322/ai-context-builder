using CleanArchitectureTemplate.Application.Features.Ocorrencias.Dtos;
using CleanArchitectureTemplate.SharedKernel.Pagination;

namespace CleanArchitectureTemplate.Application.Abstractions.Persistence;

public interface IComentarioRepository
{
    Task<PagedResult<ComentarioDto>> GetPagedByOcorrenciaAsync(
        int ocorrenciaId,
        PageRequest request,
        PaginationOptions paginationOptions,
        CancellationToken cancellationToken = default);

    Task<SliceResult<ComentarioDto>> GetSliceByOcorrenciaAsync(
        int ocorrenciaId,
        int? beforeId,
        int pageSize,
        int maxPageSize,
        CancellationToken cancellationToken = default);
}
