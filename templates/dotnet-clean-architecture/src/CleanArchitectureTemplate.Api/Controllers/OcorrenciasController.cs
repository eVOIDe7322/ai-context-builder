using CleanArchitectureTemplate.Api.Contracts.Ocorrencias;
using CleanArchitectureTemplate.Application.Features.Ocorrencias.Comments;
using CleanArchitectureTemplate.Application.Features.Ocorrencias.Create;
using CleanArchitectureTemplate.Application.Features.Ocorrencias.Dtos;
using CleanArchitectureTemplate.Application.Features.Ocorrencias.List;
using CleanArchitectureTemplate.Application.Features.Ocorrencias.Reports;
using CleanArchitectureTemplate.SharedKernel.Cqrs;
using CleanArchitectureTemplate.SharedKernel.Pagination;
using Microsoft.AspNetCore.Mvc;

namespace CleanArchitectureTemplate.Api.Controllers;

[ApiController]
[Route("api/ocorrencias")]
public sealed class OcorrenciasController(
    IQueryHandler<GetOcorrenciasQuery, PagedResult<OcorrenciaListItemDto>> listHandler,
    IQueryHandler<GetComentariosQuery, PagedResult<ComentarioDto>> commentsHandler,
    IQueryHandler<GetComentariosSliceQuery, SliceResult<ComentarioDto>> commentsSliceHandler,
    IQueryHandler<
        GetOcorrenciaStatusSummaryQuery,
        IReadOnlyList<OcorrenciaStatusSummaryDto>> reportHandler,
    ICommandHandler<CreateOcorrenciaCommand, int> createHandler)
    : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<PagedResult<OcorrenciaListItemDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<OcorrenciaListItemDto>>> Get(
        [FromQuery] PageRequest request,
        [FromQuery] string? status,
        [FromQuery] string? search,
        CancellationToken cancellationToken)
    {
        var query = new GetOcorrenciasQuery(
            request,
            status,
            search,
            PaginationProfiles.Default);

        var result = await listHandler.HandleAsync(query, cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> Create(
        CreateOcorrenciaRequest request,
        CancellationToken cancellationToken)
    {
        var id = await createHandler.HandleAsync(
            new CreateOcorrenciaCommand(request.Titulo),
            cancellationToken);

        return StatusCode(StatusCodes.Status201Created, new { id });
    }

    [HttpGet("{ocorrenciaId:int}/comentarios")]
    [ProducesResponseType<PagedResult<ComentarioDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<ComentarioDto>>> GetComentarios(
        int ocorrenciaId,
        [FromQuery] PageRequest request,
        CancellationToken cancellationToken)
    {
        var query = new GetComentariosQuery(
            ocorrenciaId,
            request,
            PaginationProfiles.Heavy);

        var result = await commentsHandler.HandleAsync(query, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{ocorrenciaId:int}/comentarios/slice")]
    [ProducesResponseType<SliceResult<ComentarioDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<SliceResult<ComentarioDto>>> GetComentariosSlice(
        int ocorrenciaId,
        [FromQuery] int? beforeId,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = new GetComentariosSliceQuery(
            ocorrenciaId,
            beforeId,
            pageSize);

        var result = await commentsSliceHandler.HandleAsync(query, cancellationToken);
        return Ok(result);
    }

    [HttpGet("relatorios/resumo-status")]
    [ProducesResponseType<IReadOnlyList<OcorrenciaStatusSummaryDto>>(
        StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<OcorrenciaStatusSummaryDto>>>
        GetStatusSummary(CancellationToken cancellationToken)
    {
        var result = await reportHandler.HandleAsync(
            new GetOcorrenciaStatusSummaryQuery(),
            cancellationToken);

        return Ok(result);
    }
}
