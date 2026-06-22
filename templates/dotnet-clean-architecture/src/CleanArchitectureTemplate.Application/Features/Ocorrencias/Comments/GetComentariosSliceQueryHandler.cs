using CleanArchitectureTemplate.Application.Abstractions.Persistence;
using CleanArchitectureTemplate.Application.Features.Ocorrencias.Dtos;
using CleanArchitectureTemplate.SharedKernel.Cqrs;
using CleanArchitectureTemplate.SharedKernel.Pagination;

namespace CleanArchitectureTemplate.Application.Features.Ocorrencias.Comments;

public sealed class GetComentariosSliceQueryHandler(IComentarioRepository repository)
    : IQueryHandler<GetComentariosSliceQuery, SliceResult<ComentarioDto>>
{
    public Task<SliceResult<ComentarioDto>> HandleAsync(
        GetComentariosSliceQuery query,
        CancellationToken cancellationToken = default)
    {
        return repository.GetSliceByOcorrenciaAsync(
            query.OcorrenciaId,
            query.BeforeId,
            query.PageSize,
            PaginationProfiles.Heavy.MaxPageSize,
            cancellationToken);
    }
}
