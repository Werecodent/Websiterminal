using System.Reflection;
using Werecodent.Websiterminal.Site.Components.Pages;

namespace Werecodent.Websiterminal.Site.Tests;

public sealed class SiteTests : AssemblyTester
{
    protected override Assembly CodeAssembly => typeof(Counter).Assembly;

    public override void Tester_TestClassCoverage() { }
}
