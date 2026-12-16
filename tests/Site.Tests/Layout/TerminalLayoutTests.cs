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
}
