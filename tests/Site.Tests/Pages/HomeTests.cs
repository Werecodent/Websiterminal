using Werecodent.Websiterminal.Site.Pages;

namespace Werecodent.Websiterminal.Site.Tests.Pages;

public sealed class HomeTests : BunitContext
{
    [Fact]
    public void Home_SuccessfullyRenders()
    {
        Render<Home>().RenderCount.Assert().Is(1);
    }
}
