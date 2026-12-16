using Werecodent.Websiterminal.Site.Pages;

namespace Werecodent.Websiterminal.Site.Tests.Pages;

public sealed class NotFoundTests : BunitContext
{
    [Fact]
    public void NotFound_SuccessfullyRenders()
    {
        Render<NotFound>().RenderCount.Assert().Is(1);
    }
}
