using AngleSharp.Dom;
using Werecodent.Websiterminal.Site.Layout;

namespace Werecodent.Websiterminal.Site.Tests.Layout;

public sealed class TerminalLayoutTests : BunitContext
{
    [Fact]
    public Task Tester_GuardsNulls()
    {
        return Tools.Tester.PreventsNullRefExceptionAsync(
            Render<TerminalLayout>(),
            Xunit.TestContext.Current.CancellationToken
        );
    }

    [Fact]
    public Task Tester_NoParameterMutation()
    {
        return Tools.Tester.PreventsParameterMutationAsync(
            Render<TerminalLayout>(),
            Xunit.TestContext.Current.CancellationToken
        );
    }

    [Fact]
    public void TerminalLayout_SuccessfullyRenders()
    {
        Render<TerminalLayout>().RenderCount.Assert().Is(1);
    }

    [Theory, RandomData]
    public async Task ReadPromptKey_UsesHistory(string prompt)
    {
        IRenderedComponent<TerminalLayout> cut = Render<TerminalLayout>();
        await cut.Find(".prompt").KeyUpAsync(Key.Up);
        await cut.Find(".prompt").KeyUpAsync(Key.Down);

        await SubmitPromptAsync(prompt, cut);
        cut.Markup.Split(prompt).Assert().HasCount(2);

        await cut.Find(".prompt").KeyUpAsync(Key.Up);
        await cut.Find(".submit").ClickAsync();
        cut.Markup.Split(prompt).Assert().HasCount(3);

        await cut.Find(".prompt").KeyUpAsync(Key.Down);
        await cut.Find(".submit").ClickAsync();
        cut.Markup.Split(prompt).Assert().HasCount(4);
    }

    [Theory, RandomData]
    public async Task ReadPromptKey_IgnoresHorizontalKeys(string prompt)
    {
        IRenderedComponent<TerminalLayout> cut = Render<TerminalLayout>();

        await SubmitPromptAsync(prompt, cut);
        cut.Markup.Split(prompt).Assert().HasCount(2);

        await cut.Find(".prompt").KeyUpAsync(Key.Up);
        await cut.Find(".prompt").KeyUpAsync(Key.Right);
        await cut.Find(".prompt").KeyUpAsync(Key.Left);
        await cut.Find(".prompt").KeyUpAsync(Key.Down);
        await cut.Find(".prompt").KeyUpAsync(Key.Up);
        await cut.Find(".submit").ClickAsync();
        cut.Markup.Split(prompt).Assert().HasCount(3);
    }

    [Theory, RandomData]
    public async Task ReadPromptKey_TypingResetsView(string prompt)
    {
        IRenderedComponent<TerminalLayout> cut = Render<TerminalLayout>();

        await SubmitPromptAsync(prompt, cut);
        cut.Markup.Split(prompt).Assert().HasCount(2);

        await cut.Find(".prompt").KeyUpAsync(Key.Up);
        await cut.Find(".prompt").KeyUpAsync(Key.NumberPad5);
        await cut.Find(".prompt").KeyUpAsync(Key.Up);
        await cut.Find(".submit").ClickAsync();
        cut.Markup.Split(prompt).Assert().HasCount(3);
    }

    [Fact]
    public async Task RunAsync_EmptyValid()
    {
        IRenderedComponent<TerminalLayout> cut = Render<TerminalLayout>();
        await cut.Find(".submit").ClickAsync();
        cut.FindAll(".result").Count.Assert().Is(0);
    }

    [Fact]
    public async Task RunAsync_CommandsClickable()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;

        IRenderedComponent<TerminalLayout> cut = Render<TerminalLayout>();
        foreach (IElement button in cut.FindAll(".command"))
        {
            await button.ClickAsync();
        }
        cut.FindAll(".error").Count.Assert().Is(0);
    }

    [Theory, RandomData]
    public async Task RunAsync_DisplaysErrors(string nonsense)
    {
        string[] errorCases =
        [
            nonsense,
            "load",
            "list",
            "brew",
            "say something",
            "display page",
            "display something",
        ];

        IRenderedComponent<TerminalLayout> cut = Render<TerminalLayout>();
        for (int i = 0; i < errorCases.Length; i++)
        {
            await SubmitPromptAsync(errorCases[i], cut);
            cut.FindAll(".error").Count.Assert().Is(i + 1);
        }
    }

    [Fact]
    public async Task HandleSay_GameOnly()
    {
        string[] answers = ["say mirror", "say a mirror", "say reflection", "say a reflection"];

        IRenderedComponent<TerminalLayout> cut = Render<TerminalLayout>();

        for (int i = 0; i < answers.Length; i++)
        {
            await SubmitPromptAsync(answers[i], cut);
            cut.FindAll(".error").Count.Assert().Is(i + 1);
        }

        await SubmitPromptAsync("goto game", cut);

        for (int i = 0; i < answers.Length; i++)
        {
            await SubmitPromptAsync(answers[i], cut);
            cut.Markup.Split("Congratulations!").Assert().HasCount(i + 2);
        }

        await SubmitPromptAsync("say something", cut);
        cut.Markup.Split("Sorry").Assert().HasCount(2);
        cut.FindAll(".error").Count.Assert().Is(answers.Length);
    }

    [Fact]
    public async Task HandleDisplay_ShowsContact()
    {
        IRenderedComponent<TerminalLayout> cut = Render<TerminalLayout>();
        cut.Markup.Assert().Contains(0, "@werecodent.com");
        await SubmitPromptAsync("display contact", cut);
        cut.Markup.Assert().Contains(2, "@werecodent.com");
    }

    [Theory, RandomData]
    public async Task HandleGotoAsync_PagesWork(string nonsense)
    {
        string[] pages = [nonsense, "game", "brew"];

        BunitNavigationManager navigator = Services.GetRequiredService<BunitNavigationManager>();

        IRenderedComponent<TerminalLayout> cut = Render<TerminalLayout>();
        for (int i = 0; i < pages.Length; i++)
        {
            await SubmitPromptAsync($"goto {pages[i]}", cut);
            cut.FindAll(".result").Count.Assert().Is(0);

            navigator.Uri.Assert().Is($"http://localhost/{pages[i]}");
        }
    }

    [Fact]
    public async Task HandleGotoAsync_HomeWorks()
    {
        BunitNavigationManager navigator = Services.GetRequiredService<BunitNavigationManager>();

        IRenderedComponent<TerminalLayout> cut = Render<TerminalLayout>();
        await SubmitPromptAsync("goto home", cut);
        navigator.Uri.Assert().Is("http://localhost/");

        await SubmitPromptAsync("goto /", cut);
        navigator.Uri.Assert().Is("http://localhost/");
    }

    [Fact]
    public async Task HandleGotoAsync_UrlsInTabs()
    {
        string[] destinations = ["github", "sponsor"];

        IRenderedComponent<TerminalLayout> cut = Render<TerminalLayout>();

        for (int i = 0; i < destinations.Length; i++)
        {
            await SubmitPromptAsync($"goto {destinations[i]}", cut);
            cut.FindAll(".error").Count.Assert().Is(i + 1);
        }

        JSInterop.Mode = JSRuntimeMode.Loose;

        for (int i = 0; i < destinations.Length; i++)
        {
            await SubmitPromptAsync($"goto {destinations[i]}", cut);
            cut.Markup.Split("new tab").Assert().HasCount(i + 2);
        }
    }

    private static async Task SubmitPromptAsync(
        string prompt,
        IRenderedComponent<TerminalLayout> cut
    )
    {
        await cut.Find(".prompt").ChangeAsync(prompt);
        await cut.Find(".submit").ClickAsync();
    }
}
