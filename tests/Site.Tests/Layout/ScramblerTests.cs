using Werecodent.CreateAndFake.TesterTool;
using Werecodent.Websiterminal.Site.Layout;

namespace Werecodent.Websiterminal.Site.Tests.Layout;

public sealed class ScramblerTests() : AutoTester(typeof(Scrambler))
{
    protected override Func<TesterOptions, TesterOptions>? OptionConfiguration { get; } =
        opt => opt with { IgnorableExceptions = [typeof(FormatException)] };

    [Theory, RandomData]
    public void Descramble_ReturnsOriginalText(string text)
    {
        Scrambler.Descramble(Scrambler.Scramble(text)).Assert().Is(text);
    }
}
