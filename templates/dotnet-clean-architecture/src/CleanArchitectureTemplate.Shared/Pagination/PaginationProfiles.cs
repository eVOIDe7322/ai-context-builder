namespace CleanArchitectureTemplate.SharedKernel.Pagination;

public static class PaginationProfiles
{
    public static readonly PaginationOptions Default = new(20, 100);
    public static readonly PaginationOptions Light = new(50, 200);
    public static readonly PaginationOptions Heavy = new(10, 50);
    public static readonly PaginationOptions Mobile = new(20, 50);
}
