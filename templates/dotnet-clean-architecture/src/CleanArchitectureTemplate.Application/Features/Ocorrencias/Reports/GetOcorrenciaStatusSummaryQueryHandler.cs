using CleanArchitectureTemplate.Application.Abstractions.Queries;
using CleanArchitectureTemplate.Application.Features.Ocorrencias.Dtos;
using CleanArchitectureTemplate.SharedKernel.Cqrs;

namespace CleanArchitectureTemplate.Application.Features.Ocorrencias.Reports;

public sealed class GetOcorrenciaStatusSummaryQueryHandler(
    IOcorrenciaReportQuery reportQuery)
    : IQueryHandler<
        GetOcorrenciaStatusSummaryQuery,
        IReadOnlyList<OcorrenciaStatusSummaryDto>>
{
    public Task<IReadOnlyList<OcorrenciaStatusSummaryDto>> HandleAsync(
        GetOcorrenciaStatusSummaryQuery query,
        CancellationToken cancellationToken = default)
    {
        return reportQuery.GetStatusSummaryAsync(cancellationToken);
    }
}
