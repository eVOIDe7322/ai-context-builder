using CleanArchitectureTemplate.Application.Features.Ocorrencias.Dtos;

namespace CleanArchitectureTemplate.Application.Abstractions.Queries;

public interface IOcorrenciaReportQuery
{
    Task<IReadOnlyList<OcorrenciaStatusSummaryDto>> GetStatusSummaryAsync(
        CancellationToken cancellationToken = default);
}
