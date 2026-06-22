using CleanArchitectureTemplate.SharedKernel.Pagination;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitectureTemplate.Infrastructure.Persistence.Pagination;

public static class PaginationExtensions
{
    public static async Task<PagedResult<T>> ToPagedResultAsync<T>(
        this IQueryable<T> query,
        PageRequest request,
        PaginationOptions options,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(options);

        var page = request.GetPage();
        var pageSize = request.GetPageSize(options);
        var totalItems = await query.CountAsync(cancellationToken);
        var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
        var skip = (long)(page - 1) * pageSize;

        IReadOnlyList<T> items = skip >= totalItems
            ? []
            : await query
                .Skip((int)skip)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

        return new PagedResult<T>
        {
            Page = page,
            PageSize = pageSize,
            TotalItems = totalItems,
            TotalPages = totalPages,
            Items = items
        };
    }

    public static async Task<SliceResult<T>> ToSliceResultAsync<T>(
        this IQueryable<T> query,
        int pageSize = 20,
        int maxPageSize = 100,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        if (maxPageSize < 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(maxPageSize),
                "maxPageSize deve ser maior que zero.");
        }

        if (pageSize < 1)
        {
            pageSize = 20;
        }

        pageSize = Math.Min(pageSize, maxPageSize);

        var items = await query
            .Take(pageSize + 1)
            .ToListAsync(cancellationToken);

        var hasNextPage = items.Count > pageSize;

        return new SliceResult<T>
        {
            PageSize = pageSize,
            HasNextPage = hasNextPage,
            Items = items.Take(pageSize).ToList()
        };
    }
}
