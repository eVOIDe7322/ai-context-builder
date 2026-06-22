using CleanArchitectureTemplate.Application.Features.Ocorrencias.Comments;
using CleanArchitectureTemplate.Application.Features.Ocorrencias.Create;
using CleanArchitectureTemplate.Application.Features.Ocorrencias.Dtos;
using CleanArchitectureTemplate.Application.Features.Ocorrencias.List;
using CleanArchitectureTemplate.Application.Features.Ocorrencias.Reports;
using CleanArchitectureTemplate.SharedKernel.Cqrs;
using CleanArchitectureTemplate.SharedKernel.Pagination;
using Microsoft.Extensions.DependencyInjection;

namespace CleanArchitectureTemplate.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<
            ICommandHandler<CreateOcorrenciaCommand, int>,
            CreateOcorrenciaCommandHandler>();
        services.AddScoped<
            IQueryHandler<GetOcorrenciasQuery, PagedResult<OcorrenciaListItemDto>>,
            GetOcorrenciasQueryHandler>();
        services.AddScoped<
            IQueryHandler<GetComentariosQuery, PagedResult<ComentarioDto>>,
            GetComentariosQueryHandler>();
        services.AddScoped<
            IQueryHandler<GetComentariosSliceQuery, SliceResult<ComentarioDto>>,
            GetComentariosSliceQueryHandler>();
        services.AddScoped<
            IQueryHandler<
                GetOcorrenciaStatusSummaryQuery,
                IReadOnlyList<OcorrenciaStatusSummaryDto>>,
            GetOcorrenciaStatusSummaryQueryHandler>();

        return services;
    }
}
