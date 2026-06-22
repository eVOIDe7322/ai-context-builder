using CleanArchitectureTemplate.Application.Features.Ocorrencias.Dtos;
using CleanArchitectureTemplate.SharedKernel.Cqrs;

namespace CleanArchitectureTemplate.Application.Features.Ocorrencias.Reports;

public sealed record GetOcorrenciaStatusSummaryQuery
    : IQuery<IReadOnlyList<OcorrenciaStatusSummaryDto>>;
