using CleanArchitectureTemplate.Application.Abstractions.Persistence;
using CleanArchitectureTemplate.Application.Features.Ocorrencias.Dtos;
using CleanArchitectureTemplate.SharedKernel.Cqrs;
using CleanArchitectureTemplate.SharedKernel.Pagination;

namespace CleanArchitectureTemplate.Application.Features.Ocorrencias.Comments;

public sealed class GetComentariosQueryHandler(IComentarioRepository repository)
    : IQueryHandler<GetComentariosQuery, PagedResult<ComentarioDto>>
{
    public Task<PagedResult<ComentarioDto>> HandleAsync(
        GetComentariosQuery query,
        CancellationToken cancellationToken = default)
    {
        return repository.GetPagedByOcorrenciaAsync(
            query.OcorrenciaId,
            query.Page,
            query.Pagination,
            cancellationToken);
    }
}
