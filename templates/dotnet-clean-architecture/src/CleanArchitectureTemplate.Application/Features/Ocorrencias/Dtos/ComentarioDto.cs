namespace CleanArchitectureTemplate.Application.Features.Ocorrencias.Dtos;

public sealed class ComentarioDto
{
    public int Id { get; init; }
    public string Texto { get; init; } = string.Empty;
    public DateTime CriadoEm { get; init; }
}
