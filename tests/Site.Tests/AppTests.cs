namespace Werecodent.Websiterminal.Site.Tests;

public sealed class AppTests : BunitContext
{
    [Fact]
    public void App_SuccessfullyRenders()
    {
        Render<App>().RenderCount.Assert().Is(1);
    }
}
