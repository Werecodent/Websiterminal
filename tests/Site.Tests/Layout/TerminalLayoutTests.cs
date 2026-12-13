using Werecodent.Websiterminal.Site.Layout;

namespace Werecodent.Websiterminal.Site.Tests.Layout;

public sealed class TerminalLayoutTests : BunitContext
{
    [Fact]
    public Task Tester_GuardsNulls()
    {
        return Tools.Tester.PreventsNullRefExceptionAsync(
            Render<TerminalLayout>(),
            Xunit.TestContext.Current.CancellationToken
        );
    }

    [Fact]
    public Task Tester_NoParameterMutation()
    {
        return Tools.Tester.PreventsParameterMutationAsync(
            Render<TerminalLayout>(),
            Xunit.TestContext.Current.CancellationToken
        );
    }

    [Fact]
    public void TerminalLayout_SuccessfullyRenders()
    {
        Render<TerminalLayout>().RenderCount.Assert().Is(1);
    }

    /*[Fact]
    public void IncrementCount_CounterStartsAtZero()
    {
        IRenderedComponent<Counter> cut = Render<Counter>();
        cut.Find("p.status").MarkupMatches("<p class=\"status\">Count == 0</p>");
    }

    [Fact]
    public void IncrementCount_ClickingButtonIncrementsCounter()
    {
        IRenderedComponent<Counter> cut = Render<Counter>();
        cut.Find("button").Click();
        cut.Find("p.status").MarkupMatches("<p class=\"status\">Count == 1</p>");
    }*/
}
