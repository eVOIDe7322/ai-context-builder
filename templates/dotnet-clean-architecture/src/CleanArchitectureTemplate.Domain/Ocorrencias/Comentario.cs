using CleanArchitectureTemplate.Domain.Common;

namespace CleanArchitectureTemplate.Domain.Ocorrencias;

public sealed class Comentario : Entity
{
    private Comentario()
    {
    }

    private Comentario(string texto, DateTime criadoEm)
    {
        Texto = ValidarTexto(texto);
        CriadoEm = criadoEm;
    }

    public int OcorrenciaId { get; private set; }
    public string Texto { get; private set; } = string.Empty;
    public DateTime CriadoEm { get; private set; }

    internal static Comentario Criar(string texto, DateTime criadoEm)
    {
        return new Comentario(texto, criadoEm);
    }

    private static string ValidarTexto(string texto)
    {
        if (string.IsNullOrWhiteSpace(texto))
        {
            throw new ArgumentException("O comentário é obrigatório.", nameof(texto));
        }

        texto = texto.Trim();

        return texto.Length <= 2_000
            ? texto
            : throw new ArgumentException("O comentário deve ter no máximo 2.000 caracteres.", nameof(texto));
    }
}
