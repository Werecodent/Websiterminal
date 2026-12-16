using Werecodent.Websiterminal.Site.Layout;

namespace Werecodent.Websiterminal.Site.Tests.Layout;

public sealed class ExecutionLogTests : AutoTester<ExecutionLog>
{
    [Fact]
    public static void ViewPreviousPrompt_CongruentWithViewNext()
    {
        ExecutionLog history = new();
        history.AddResponse("1", "A");
        history.AddResponse("2", "B");

        history.ViewPreviousPrompt().Assert().Is("2");
        history.ViewPreviousPrompt().Assert().Is("1");
        history.ViewNextPrompt().Assert().Is("2");
        history.ViewPreviousPrompt().Assert().Is("1");
    }

    [Fact]
    public static void ViewPreviousPrompt_Loops()
    {
        ExecutionLog history = new();
        history.AddResponse("1", "A");
        history.AddResponse("2", "B");
        history.AddResponse("3", "C");

        history.ViewPreviousPrompt().Assert().Is("3");
        history.ViewPreviousPrompt().Assert().Is("2");
        history.ViewPreviousPrompt().Assert().Is("1");
        history.ViewPreviousPrompt().Assert().IsNull();
        history.ViewPreviousPrompt().Assert().Is("3");
    }

    [Fact]
    public static void ViewNextPrompt_Loops()
    {
        ExecutionLog history = new();
        history.AddResponse("1", "A");
        history.AddResponse("2", "B");
        history.AddResponse("3", "C");

        history.ViewNextPrompt().Assert().Is("1");
        history.ViewNextPrompt().Assert().Is("2");
        history.ViewNextPrompt().Assert().Is("3");
        history.ViewNextPrompt().Assert().IsNull();
        history.ViewNextPrompt().Assert().Is("1");
    }

    [Fact]
    public static void ResetPromptView_ResetsPrevious()
    {
        ExecutionLog history = new();
        history.AddResponse("1", "A");
        history.AddResponse("2", "B");

        history.ViewPreviousPrompt().Assert().Is("2");
        history.ResetPromptView();
        history.ViewPreviousPrompt().Assert().Is("2");
    }

    [Fact]
    public static void ResetPromptView_ResetsNext()
    {
        ExecutionLog history = new();
        history.AddResponse("1", "A");
        history.AddResponse("2", "B");

        history.ViewNextPrompt().Assert().Is("1");
        history.ResetPromptView();
        history.ViewNextPrompt().Assert().Is("1");
    }

    [Fact]
    public static void AddResponse_CongruentWithViewNextPrompt()
    {
        ExecutionLog history = new();
        history.AddResponse("1", "A");

        history.ViewPreviousPrompt().Assert().Is("1");
        history.AddResponse("2", "B");
        history.ViewNextPrompt().Assert().Is("2");
    }

    [Fact]
    public static void AddResponse_NotAnError()
    {
        ExecutionLog history = new();
        history.AddResponse("1", "A");

        history.ElementAt(0).IsError.Assert().Is(false);
    }

    [Fact]
    public static void AddError_IsAnError()
    {
        ExecutionLog history = new();
        history.AddError("1", "A");

        history.ElementAt(0).IsError.Assert().Is(true);
    }
}
