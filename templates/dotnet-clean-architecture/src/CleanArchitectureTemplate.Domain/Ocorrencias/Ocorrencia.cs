using CleanArchitectureTemplate.Domain.Common;

namespace CleanArchitectureTemplate.Domain.Ocorrencias;

public sealed class Ocorrencia : Entity
{
    private readonly List<Comentario> _comentarios = [];

    private Ocorrencia()
    {
    }

    private Ocorrencia(string titulo, DateTime criadoEm)
    {
        Titulo = ValidarTitulo(titulo);
        Status = OcorrenciaStatuses.Aberta;
        CriadoEm = criadoEm;
    }

    public string Titulo { get; private set; } = string.Empty;
    public string Status { get; private set; } = string.Empty;
    public DateTime CriadoEm { get; private set; }
    public IReadOnlyCollection<Comentario> Comentarios => _comentarios.AsReadOnly();

    public static Ocorrencia Criar(string titulo, DateTime criadoEm)
    {
        return new Ocorrencia(titulo, criadoEm);
    }

    public void AlterarStatus(string status)
    {
        if (!OcorrenciaStatuses.IsValid(status))
        {
            throw new ArgumentException("Status da ocorrência inválido.", nameof(status));
        }

        Status = status;
    }

    public Comentario AdicionarComentario(string texto, DateTime criadoEm)
    {
        var comentario = Comentario.Criar(texto, criadoEm);
        _comentarios.Add(comentario);
        return comentario;
    }

    private static string ValidarTitulo(string titulo)
    {
        if (string.IsNullOrWhiteSpace(titulo))
        {
            throw new ArgumentException("O título é obrigatório.", nameof(titulo));
        }

        titulo = titulo.Trim();

        return titulo.Length <= 200
            ? titulo
            : throw new ArgumentException("O título deve ter no máximo 200 caracteres.", nameof(titulo));
    }
}
