using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;

namespace Werecodent.Websiterminal.Site.Layout;

#pragma warning disable CA1031 // Required for script calls.
#pragma warning disable CA1515 // Partial scope must match.

/// <summary>Layout for terminal pages.</summary>
public partial class MainLayout()
{
    /// <summary>Manages links.</summary>
    [Inject]
    internal NavigationManager? Navigator { get; set; }

    /// <summary>Manages script calls.</summary>
    [Inject]
    internal IJSRuntime? ScriptRunner { get; set; }

    private InputText? _promptRef;

    internal List<Command> Executions { get; } = [];

    internal Command CurrentPrompt { get; private set; } = new();

    internal sealed class Command
    {
        public bool IsError { get; set; } = true;

        public MarkupString? Result { get; set; }

        public string? Prompt { get; set; }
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
        switch (command)
        {
            case "":
                AddResponse(prompt, null);
                break;
            case "say":
                HandleSay(prompt, target);
                break;
            case "display":
                HandleDisplay(prompt, target);
                break;
            case "goto":
                await HandleGotoAsync(prompt, target);
                break;
            case "load":
            case "list":
                AddError(prompt, "Error: 403 (Forbidden)");
                break;
            case "brew":
                AddError(prompt, "Error: 418 (I'm a teapot)");
                break;
            default:
                AddError(prompt, "Error: 400 (Bad Request)");
                break;
        }
    }

    private void HandleSay(string? prompt, string target)
    {
        if (!Navigator!.Uri.Trim('/').EndsWith("game", StringComparison.InvariantCulture))
        {
            AddError(prompt, "Error: 400 (Bad Request)");
            return;
        }

        switch (target.ToUpper(CultureInfo.CurrentCulture))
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

        switch (target)
        {
            case "contact":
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
            case "page":
                AddError(prompt, "Error: 403 (Forbidden)");
                break;
            default:
                AddError(prompt, "Error: 400 (Bad Request)");
                break;
        }
    }

    private async Task HandleGotoAsync(string? prompt, string target)
    {
        switch (target)
        {
            case "github":
                await OpenInNewTabAsync(prompt, "https://github.com/Werecodent");
                break;
            case "sponsor":
                await OpenInNewTabAsync(prompt, "https://github.com/sponsors/Werecodent");
                break;
            case "home":
                Navigator!.NavigateTo("", true);
                break;
            default:
                Navigator!.NavigateTo(target, true);
                break;
        }
    }

    private async Task OpenInNewTabAsync(string? prompt, string link)
    {
        try
        {
            await ScriptRunner!.InvokeVoidAsync("open", link, "_blank");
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
