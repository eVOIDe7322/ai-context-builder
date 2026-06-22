using CleanArchitectureTemplate.Application.Abstractions.Persistence;
using CleanArchitectureTemplate.Domain.Ocorrencias;
using CleanArchitectureTemplate.SharedKernel.Cqrs;

namespace CleanArchitectureTemplate.Application.Features.Ocorrencias.Create;

public sealed class CreateOcorrenciaCommandHandler(
    IOcorrenciaRepository repository,
    IUnitOfWork unitOfWork)
    : ICommandHandler<CreateOcorrenciaCommand, int>
{
    public async Task<int> HandleAsync(
        CreateOcorrenciaCommand command,
        CancellationToken cancellationToken = default)
    {
        var ocorrencia = Ocorrencia.Criar(command.Titulo, DateTime.UtcNow);

        await repository.AddAsync(ocorrencia, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return ocorrencia.Id;
    }
}
