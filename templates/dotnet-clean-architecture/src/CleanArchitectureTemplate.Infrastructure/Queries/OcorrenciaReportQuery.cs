using CleanArchitectureTemplate.Application.Abstractions.Queries;
using CleanArchitectureTemplate.Application.Features.Ocorrencias.Dtos;
using Dapper;
using Npgsql;

namespace CleanArchitectureTemplate.Infrastructure.Queries;

public sealed class OcorrenciaReportQuery(NpgsqlDataSource dataSource)
    : IOcorrenciaReportQuery
{
    private const string StatusSummarySql = """
        SELECT
            status AS "Status",
            COUNT(*) AS "Total",
            MAX(criado_em) AS "UltimaOcorrenciaEm"
        FROM ocorrencias
        GROUP BY status
        ORDER BY COUNT(*) DESC, status
        """;

    public async Task<IReadOnlyList<OcorrenciaStatusSummaryDto>> GetStatusSummaryAsync(
        CancellationToken cancellationToken = default)
    {
        await using var connection =
            await dataSource.OpenConnectionAsync(cancellationToken);

        var command = new CommandDefinition(
            StatusSummarySql,
            cancellationToken: cancellationToken);

        var result = await connection.QueryAsync<OcorrenciaStatusSummaryDto>(command);
        return result.AsList();
    }
}
