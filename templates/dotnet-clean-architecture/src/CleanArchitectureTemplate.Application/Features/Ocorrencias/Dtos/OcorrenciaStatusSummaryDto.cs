namespace CleanArchitectureTemplate.Application.Features.Ocorrencias.Dtos;

public sealed class OcorrenciaStatusSummaryDto
{
    public string Status { get; init; } = string.Empty;
    public long Total { get; init; }
    public DateTime? UltimaOcorrenciaEm { get; init; }
}
