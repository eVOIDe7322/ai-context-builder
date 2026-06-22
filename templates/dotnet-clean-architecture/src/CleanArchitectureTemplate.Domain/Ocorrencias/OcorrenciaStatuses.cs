namespace CleanArchitectureTemplate.Domain.Ocorrencias;

public static class OcorrenciaStatuses
{
    public const string Aberta = "Aberta";
    public const string EmAnalise = "EmAnalise";
    public const string Resolvida = "Resolvida";

    public static bool IsValid(string status)
    {
        return status is Aberta or EmAnalise or Resolvida;
    }
}
