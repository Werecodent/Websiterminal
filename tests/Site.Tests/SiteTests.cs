using System.Reflection;
using Werecodent.CreateAndFake.TesterTool;
using Werecodent.Websiterminal.Site.Layout;

namespace Werecodent.Websiterminal.Site.Tests;

public sealed class SiteTests : AssemblyTester
{
    protected override Assembly CodeAssembly => typeof(TerminalLayout).Assembly;

    protected override Func<TesterOptions, TesterOptions>? OptionConfiguration { get; } =
        opt => opt with { ClassCoverageExclusions = ["_Imports", "Command"] };
}
