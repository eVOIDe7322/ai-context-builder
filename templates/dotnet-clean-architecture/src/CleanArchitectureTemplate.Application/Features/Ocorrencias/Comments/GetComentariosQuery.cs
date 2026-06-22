using CleanArchitectureTemplate.Application.Features.Ocorrencias.Dtos;
using CleanArchitectureTemplate.SharedKernel.Cqrs;
using CleanArchitectureTemplate.SharedKernel.Pagination;

namespace CleanArchitectureTemplate.Application.Features.Ocorrencias.Comments;

public sealed record GetComentariosQuery(
    int OcorrenciaId,
    PageRequest Page,
    PaginationOptions Pagination)
    : IQuery<PagedResult<ComentarioDto>>;
