using System.Reflection;
using Werecodent.Websiterminal.Site.Layout;

namespace Werecodent.Websiterminal.Site.Tests;

public sealed class SiteTests : AssemblyTester
{
    protected override Assembly CodeAssembly => typeof(TerminalLayout).Assembly;
}
