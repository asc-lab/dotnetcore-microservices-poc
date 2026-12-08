using DashboardService.Api.Queries;
using Xunit;

namespace DashboardService.Test;

public static class GetAgentsSalesResultAssert
{
    public static GetAgentsSalesResultAssertions Should(this GetAgentsSalesResult result)
    {
        return new GetAgentsSalesResultAssertions(result);
    }
}

public class GetAgentsSalesResultAssertions
{
    public GetAgentsSalesResultAssertions(GetAgentsSalesResult subject)
    {
        Subject = subject;
    }

    private GetAgentsSalesResult Subject { get; }

    public GetAgentsSalesResultAssertions And => this;

    public GetAgentsSalesResultAssertions HaveAgentSales(string agent, long count, decimal premium)
    {
        var agentSales = Subject.PerAgentTotal[agent];
        Assert.NotNull(agentSales);
        Assert.Equal(count, agentSales.PoliciesCount);
        Assert.Equal(premium, agentSales.PremiumAmount);

        return this;
    }

    public GetAgentsSalesResultAssertions HaveResultsForAgents(int expectedAgentsCount)
    {
        Assert.Equal(expectedAgentsCount, Subject.PerAgentTotal.Count);
        return this;
    }
}