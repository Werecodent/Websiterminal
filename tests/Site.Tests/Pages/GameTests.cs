using Werecodent.Websiterminal.Site.Pages;

namespace Werecodent.Websiterminal.Site.Tests.Pages;

public sealed class GameTests : BunitContext
{
    [Fact]
    public void Game_SuccessfullyRenders()
    {
        Render<Game>().RenderCount.Assert().Is(1);
    }
}
