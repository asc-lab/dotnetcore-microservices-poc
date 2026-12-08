using System.Linq;
using DashboardService.Api.Queries;
using Xunit;

namespace DashboardService.Test;

public static class GetSalesTrendsResultAssert
{
    public static GetSalesTrendsResultAssertions Should(this GetSalesTrendsResult result)
    {
        return new GetSalesTrendsResultAssertions(result);
    }
}

public class GetSalesTrendsResultAssertions
{
    public GetSalesTrendsResultAssertions(GetSalesTrendsResult subject)
    {
        Subject = subject;
    }

    private GetSalesTrendsResult Subject { get; }

    public GetSalesTrendsResultAssertions And => this;

    public GetSalesTrendsResultAssertions HavePeriods(int expectedNumberOfPeriods)
    {
        Assert.Equal(expectedNumberOfPeriods, Subject.PeriodsSales.Count);

        return this;
    }

    public GetSalesTrendsResultAssertions HaveSalesForMonth(int year, int month,
        decimal expectedSales, int expectedCount)
    {
        var salesInMonth = Subject
            .PeriodsSales
            .Where(p => p.PeriodDate.Year == year && p.PeriodDate.Month == month)
            .Sum(p => p.Sales.PremiumAmount);
        var countInMonth = Subject
            .PeriodsSales
            .Where(p => p.PeriodDate.Year == year && p.PeriodDate.Month == month)
            .Sum(p => p.Sales.PoliciesCount);

        Assert.True(expectedSales == salesInMonth,
            $"we expected sales of {expectedSales} for {year}-{month} but found {salesInMonth}");
        Assert.True(expectedCount == countInMonth,
            $"we expected {expectedCount} policies for {year}-{month} but found {countInMonth}");

        return this;
    }
}