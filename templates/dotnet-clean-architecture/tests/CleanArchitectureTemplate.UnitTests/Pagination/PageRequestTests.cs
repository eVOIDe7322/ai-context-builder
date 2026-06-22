using CleanArchitectureTemplate.SharedKernel.Pagination;

namespace CleanArchitectureTemplate.UnitTests.Pagination;

public sealed class PageRequestTests
{
    [Fact]
    public void GetPageNormalizesValuesBelowOne()
    {
        var request = new PageRequest { Page = 0 };

        Assert.Equal(1, request.GetPage());
    }

    [Fact]
    public void GetPageSizeUsesEndpointDefaultWhenNotProvided()
    {
        var request = new PageRequest();
        var options = new PaginationOptions(15, 40);

        Assert.Equal(15, request.GetPageSize(options));
    }

    [Fact]
    public void GetPageSizeClampsValueToEndpointMaximum()
    {
        var request = new PageRequest { PageSize = 500 };
        var options = new PaginationOptions(20, 100);

        Assert.Equal(100, request.GetPageSize(options));
    }
}
