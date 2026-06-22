using CleanArchitectureTemplate.Application.Features.Ocorrencias.Dtos;
using CleanArchitectureTemplate.SharedKernel.Cqrs;
using CleanArchitectureTemplate.SharedKernel.Pagination;

namespace CleanArchitectureTemplate.Application.Features.Ocorrencias.Comments;

public sealed record GetComentariosSliceQuery(
    int OcorrenciaId,
    int? BeforeId,
    int PageSize = 20)
    : IQuery<SliceResult<ComentarioDto>>;
