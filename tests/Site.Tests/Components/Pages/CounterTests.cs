using Werecodent.Websiterminal.Site.Components.Pages;
using Xunit;

namespace Werecodent.Websiterminal.Site.Tests.Components.Pages;

public class CounterTests : BunitContext
{
    [Fact]
    public void IncrementCount_CounterStartsAtZero()
    {
        IRenderedComponent<Counter> cut = Render<Counter>();
        cut.Find("p").MarkupMatches("<p role=\"status\">Count == 0</p>");
    }

    [Fact]
    public void IncrementCount_ClickingButtonIncrementsCounter()
    {
        IRenderedComponent<Counter> cut = Render<Counter>();
        cut.Find("button").Click();
        cut.Find("p").MarkupMatches("<p role=\"status\">Count == 1</p>");
    }
}
