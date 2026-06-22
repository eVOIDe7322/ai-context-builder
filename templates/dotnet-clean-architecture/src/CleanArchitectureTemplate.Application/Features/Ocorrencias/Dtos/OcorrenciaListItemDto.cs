namespace CleanArchitectureTemplate.Application.Features.Ocorrencias.Dtos;

public sealed class OcorrenciaListItemDto
{
    public int Id { get; init; }
    public string Titulo { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public DateTime CriadoEm { get; init; }
}
