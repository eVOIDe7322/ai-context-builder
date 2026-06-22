namespace CleanArchitectureTemplate.SharedKernel.Pagination;

public sealed class PageRequest
{
    public int Page { get; init; } = 1;
    public int? PageSize { get; init; }

    public int GetPage()
    {
        return Page < 1 ? 1 : Page;
    }

    public int GetPageSize(PaginationOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        options.EnsureValid();

        var pageSize = PageSize ?? options.DefaultPageSize;

        if (pageSize < 1)
        {
            return options.DefaultPageSize;
        }

        return Math.Min(pageSize, options.MaxPageSize);
    }
}
