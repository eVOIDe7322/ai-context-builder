using CleanArchitectureTemplate.SharedKernel.Cqrs;

namespace CleanArchitectureTemplate.Application.Features.Ocorrencias.Create;

public sealed record CreateOcorrenciaCommand(string Titulo) : ICommand<int>;
