using Werecodent.Websiterminal.Site.Pages;

namespace Werecodent.Websiterminal.Site.Tests.Pages;

public sealed class TeapotTests : BunitContext
{
    [Fact]
    public void Teapot_SuccessfullyRenders()
    {
        Render<Teapot>().RenderCount.Assert().Is(1);
    }
}
