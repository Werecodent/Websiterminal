using Werecodent.CreateAndFake.TesterTool;

namespace Werecodent.Websiterminal.Site.Tests;

public sealed class ProgramTests() : AutoTester(typeof(Program))
{
    protected override Func<TesterOptions, TesterOptions>? OptionConfiguration { get; } =
        opt => opt with { IgnorableExceptions = [typeof(PlatformNotSupportedException)] };
}
