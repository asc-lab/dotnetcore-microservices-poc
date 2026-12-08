using DashboardService.Api.Queries;
using Xunit;

namespace DashboardService.Test;

public static class GetTotalSalesResultAssert
{
    public static GetTotalSalesResultAssertions Should(this GetTotalSalesResult subject)
    {
        return new GetTotalSalesResultAssertions(subject);
    }
}

public class GetTotalSalesResultAssertions
{
    public GetTotalSalesResultAssertions(GetTotalSalesResult subject)
    {
        Subject = subject;
    }

    private GetTotalSalesResult Subject { get; }

    public GetTotalSalesResultAssertions And => this;

    public GetTotalSalesResultAssertions HaveTotal(long count, decimal premium)
    {
        Assert.Equal(count, Subject.Total.PoliciesCount);
        Assert.Equal(premium, Subject.Total.PremiumAmount);
        return this;
    }

    public GetTotalSalesResultAssertions HaveProductTotal(string product, long count,
        decimal premium)
    {
        var productTotal = Subject.PerProductTotal[product];
        Assert.NotNull(productTotal);
        Assert.Equal(count, productTotal.PoliciesCount);
        Assert.Equal(premium, productTotal.PremiumAmount);
        return this;
    }
}