namespace CleanArchitectureTemplate.SharedKernel.Pagination;

public sealed class SliceResult<T>
{
    public int PageSize { get; init; }
    public bool HasNextPage { get; init; }
    public IReadOnlyList<T> Items { get; init; } = [];
}
