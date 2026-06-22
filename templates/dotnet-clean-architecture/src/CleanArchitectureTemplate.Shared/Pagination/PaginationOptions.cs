namespace CleanArchitectureTemplate.SharedKernel.Pagination;

public sealed record PaginationOptions(
    int DefaultPageSize = 20,
    int MaxPageSize = 100)
{
    public void EnsureValid()
    {
        if (DefaultPageSize < 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(DefaultPageSize),
                "DefaultPageSize deve ser maior que zero.");
        }

        if (MaxPageSize < DefaultPageSize)
        {
            throw new ArgumentOutOfRangeException(
                nameof(MaxPageSize),
                "MaxPageSize deve ser maior ou igual a DefaultPageSize.");
        }
    }
}
