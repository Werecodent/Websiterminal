using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;

namespace Werecodent.Websiterminal.Site.Layout;

#pragma warning disable CA1031 // Required for script calls.
#pragma warning disable CA1515 // Partial scope must match.

/// <summary>Layout for terminal pages.</summary>
/// <param name="navigator">Manages links.</param>
/// <param name="scriptRunner">Manages script calls.</param>
public partial class TerminalLayout(NavigationManager navigator, IJSRuntime scriptRunner)
{
    private InputText? _promptRef;

    private int _promptPosition = 0;

    internal List<Command> Executions { get; } = [];

    internal Command CurrentPrompt { get; private set; } = new();

    internal sealed class Command
    {
        public bool IsError { get; set; } = true;

        public MarkupString? Result { get; set; }

        public string? Prompt { get; set; }
    }

    internal void ReadKey(KeyboardEventArgs args)
    {
        void setPrompt()
        {
            if (_promptPosition == 0)
            {
                CurrentPrompt = new();
            }
            else
            {
                CurrentPrompt = new() { Prompt = Executions[^_promptPosition].Prompt };
            }
        }

        if (args.Key.Contains("up", StringComparison.InvariantCultureIgnoreCase))
        {
            if (++_promptPosition > Executions.Count)
            {
                _promptPosition = 0;
            }
            setPrompt();
        }
        else if (args.Key.Contains("down", StringComparison.InvariantCultureIgnoreCase))
        {
            if (--_promptPosition < 0)
            {
                _promptPosition = Executions.Count;
            }
            setPrompt();
        }
        else
        {
            _promptPosition = 0;
        }
    }

    internal async Task RunCommandAsync()
    {
        await RunAsync(CurrentPrompt.Prompt);
        CurrentPrompt = new();
    }

    internal Task RunAsync(string? prompt)
    {
        string text = prompt?.Trim() ?? "";
        int split = text.IndexOf(' ', StringComparison.CurrentCulture);

        return split == -1
            ? RunAsync(prompt, text, "")
            : RunAsync(prompt, text[..split], text[(split + 1)..].Trim(' ', '\'', '"'));
    }

    private async Task RunAsync(string? prompt, string command, string target)
    {
        switch (command.ToUpperInvariant())
        {
            case "":
                AddResponse(prompt, null);
                break;
            case "SAY":
                HandleSay(prompt, target);
                break;
            case "DISPLAY":
                HandleDisplay(prompt, target);
                break;
            case "GOTO":
                await HandleGotoAsync(prompt, target);
                break;
            case "LOAD":
            case "LIST":
                AddError(prompt, "Error: 403 (Forbidden)");
                break;
            case "BREW":
                AddError(prompt, "Error: 418 (I'm a teapot)");
                break;
            default:
                AddError(prompt, "Error: 400 (Bad Request)");
                break;
        }
    }

    private void HandleSay(string? prompt, string target)
    {
        if (
            !navigator
                .Uri.Trim('/')
                .ToUpperInvariant()
                .EndsWith("GAME", StringComparison.InvariantCulture)
        )
        {
            AddError(prompt, "Error: 400 (Bad Request)");
            return;
        }

        switch (target.ToUpperInvariant())
        {
            case "MIRROR":
            case "A MIRROR":
            case "REFLECTION":
            case "A REFLECTION":
                AddResponse(prompt, "Congratulations! That's the answer.");
                break;
            default:
                AddResponse(prompt, "Sorry, that's not the answer.");
                break;
        }
    }

    private void HandleDisplay(string? prompt, string target)
    {
        // Casual scrambling to help prevent bot scraping (information is public.)
        static string buildNumber()
        {
            const string nation = "+1";
            const int area = 3 * (20 + 10 * 5) - 2;
            const int first = -59 + (90 - 2 * 40) * 100;
            const int last = 0 * (15 + 2) / 1 + 18300 / 2;
            return $"<a href=tel:{nation}{area}{first}{last}>{string.Join(' ', nation, area, first, last)}</a>";
        }

        static string buildEmail()
        {
            const string name = "contact";
            const string domain = "werecodent.com";
            return $"<a href=mailto:{name}@{domain}>{name}@{domain}</a>";
        }

        switch (target.ToUpperInvariant())
        {
            case "CONTACT":
                AddResponse(
                    prompt,
                    string.Join(
                        "<br />",
                        $"Email: {buildEmail()}",
                        $"Phone: {buildNumber()}",
                        "Please text first before calling."
                    )
                );
                break;
            case "PAGE":
                AddError(prompt, "Error: 403 (Forbidden)");
                break;
            default:
                AddError(prompt, "Error: 400 (Bad Request)");
                break;
        }
    }

    private async Task HandleGotoAsync(string? prompt, string target)
    {
        switch (target.ToUpperInvariant())
        {
            case "GITHUB":
                await OpenInNewTabAsync(prompt, "https://github.com/Werecodent");
                break;
            case "SPONSOR":
                await OpenInNewTabAsync(prompt, "https://github.com/sponsors/Werecodent");
                break;
            case "HOME":
                navigator.NavigateTo("", true);
                break;
            default:
                navigator.NavigateTo(target, true);
                break;
        }
    }

    private async Task OpenInNewTabAsync(string? prompt, string link)
    {
        try
        {
            await scriptRunner.InvokeVoidAsync("open", link, "_blank");
            AddResponse(prompt, "Opened link in a new tab.");
        }
        catch (Exception)
        {
            AddError(prompt, "Error: 503 (Service Unavailable)");
        }
    }

    private void AddResponse(string? prompt, string? response)
    {
        Executions.Add(
            new Command()
            {
                IsError = false,
                Prompt = prompt,
                Result = response == null ? null : (MarkupString)response,
            }
        );
    }

    private void AddError(string? prompt, string error)
    {
        Executions.Add(
            new Command()
            {
                IsError = true,
                Prompt = prompt,
                Result = (MarkupString)error,
            }
        );
    }

    /// <inheritdoc/>
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        await _promptRef!.Element!.Value.FocusAsync();
    }
}

#pragma warning restore
