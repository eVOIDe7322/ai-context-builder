using CleanArchitectureTemplate.Domain.Ocorrencias;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitectureTemplate.Infrastructure.Persistence;

public static class AppDbContextSeed
{
    public static async Task SeedAsync(
        this AppDbContext context,
        CancellationToken cancellationToken = default)
    {
        if (await context.Ocorrencias.AnyAsync(cancellationToken))
        {
            return;
        }

        var ocorrencia = Ocorrencia.Criar(
            "Exemplo de ocorrência",
            DateTime.UtcNow);
        ocorrencia.AdicionarComentario(
            "Primeiro comentário de exemplo.",
            DateTime.UtcNow);

        await context.Ocorrencias.AddAsync(ocorrencia, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }
}
