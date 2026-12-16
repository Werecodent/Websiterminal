using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;

namespace Werecodent.Websiterminal.Site.Layout;

#pragma warning disable CA1031 // Required for script calls.

/// <summary>Layout for terminal pages.</summary>
/// <param name="navigator">Manages links.</param>
/// <param name="scriptRunner">Manages script calls.</param>
public partial class TerminalLayout(NavigationManager navigator, IJSRuntime scriptRunner)
{
    /// <summary>All executed commands for the page.</summary>
    private readonly ExecutionLog _history = new();

    /// <summary>Reference for the command prompt.</summary>
    private InputText? _promptRef;

    /// <summary>Value of the command prompt.</summary>
    internal string? CurrentTextPrompt { get; set; } = null;

    /// <summary>Handles special behavior based upon key input.</summary>
    /// <param name="args">Key details for the triggering event.</param>
    internal void ReadPromptKey(KeyboardEventArgs args)
    {
        if (args.Key.Contains("up", StringComparison.InvariantCultureIgnoreCase))
        {
            CurrentTextPrompt = _history.ViewPreviousPrompt();
        }
        else if (args.Key.Contains("down", StringComparison.InvariantCultureIgnoreCase))
        {
            CurrentTextPrompt = _history.ViewNextPrompt();
        }
        else if (
            !args.Key.Contains("right", StringComparison.InvariantCultureIgnoreCase)
            && !args.Key.Contains("left", StringComparison.InvariantCultureIgnoreCase)
        )
        {
            _history.ResetPromptView();
        }
    }

    /// <summary>Executes the current prompt.</summary>
    /// <returns>A <see cref="Task"/> that represents the asynchronous operation.</returns>
    internal Task RunCommandAsync()
    {
        string? prompt = CurrentTextPrompt;
        CurrentTextPrompt = null;
        _history.ResetPromptView();

        return RunAsync(prompt);
    }

    /// <inheritdoc cref="RunAsync(string?,string,string)"/>
    internal Task RunAsync(string? prompt)
    {
        string text = prompt?.Trim() ?? "";
        int split = text.IndexOf(' ', StringComparison.CurrentCulture);

        return split == -1
            ? RunAsync(prompt, text, "")
            : RunAsync(prompt, text[..split], text[(split + 1)..].Trim(' ', '\'', '"'));
    }

    /// <summary>Executes the <paramref name="prompt"/>.</summary>
    /// <param name="prompt">Command with arguments being executed.</param>
    /// <param name="command">Command of the <paramref name="prompt"/>.</param>
    /// <param name="target">Arguments of the <paramref name="prompt"/>.</param>
    /// <returns>A <see cref="Task"/> that represents the asynchronous operation.</returns>
    private Task RunAsync(string? prompt, string command, string target)
    {
        switch (command.ToUpperInvariant())
        {
            case "":
                _history.AddResponse(prompt, null);
                break;
            case "SAY":
                HandleSay(prompt, target);
                break;
            case "DISPLAY":
                HandleDisplay(prompt, target);
                break;
            case "GOTO":
                return HandleGotoAsync(prompt, target);
            case "LOAD":
            case "LIST":
                _history.AddError(prompt, "Error: 403 (Forbidden)");
                break;
            case "BREW":
                _history.AddError(prompt, "Error: 418 (I'm a teapot)");
                break;
            default:
                _history.AddError(prompt, "Error: 400 (Bad Request)");
                break;
        }
        return Task.CompletedTask;
    }

    /// <summary>Executes <c>'say'</c> commands.</summary>
    /// <inheritdoc cref="RunAsync(string?,string,string)"/>
    private void HandleSay(string? prompt, string target)
    {
        if (
            !navigator
                .Uri.Trim('/')
                .ToUpperInvariant()
                .EndsWith("GAME", StringComparison.InvariantCulture)
        )
        {
            _history.AddError(prompt, "Error: 400 (Bad Request)");
            return;
        }

        switch (target.ToUpperInvariant())
        {
            case "MIRROR":
            case "A MIRROR":
            case "REFLECTION":
            case "A REFLECTION":
                _history.AddResponse(prompt, "Congratulations! That's the answer.");
                break;
            default:
                _history.AddResponse(prompt, "Sorry, that's not the answer.");
                break;
        }
    }

    /// <summary>Executes <c>'display'</c> commands.</summary>
    /// <inheritdoc cref="RunAsync(string?,string,string)"/>
    private void HandleDisplay(string? prompt, string target)
    {
        switch (target.ToUpperInvariant())
        {
            case "CONTACT":
                _history.AddResponse(
                    prompt,
                    string.Join(
                        "<br />",
                        $"Email: {Scrambler.Descramble("N2EZaHJlZD1pYWNsbG85Y2xub2FcdEB3Y3JhY2lkXW5zLmBvaD5cb250X2NwQHFlamVib2FlaXQnY29tOi9dPg==")}",
                        $"Phone: {Scrambler.Descramble("N2EZaHJlZD1wZWY6IzExMDU5LzEyMTUwPCstICwwMCA4NC4gNDEuMDwvXz4=")}",
                        "Please text first before calling."
                    )
                );
                break;
            case "PAGE":
                _history.AddError(prompt, "Error: 403 (Forbidden)");
                break;
            default:
                _history.AddError(prompt, "Error: 400 (Bad Request)");
                break;
        }
    }

    /// <summary>Executes <c>'goto'</c> commands.</summary>
    /// <inheritdoc cref="RunAsync(string?,string,string)"/>
    private Task HandleGotoAsync(string? prompt, string target)
    {
        switch (target.ToUpperInvariant())
        {
            case "GITHUB":
                return OpenInNewTabAsync(prompt, "https://github.com/Werecodent");
            case "SPONSOR":
                return OpenInNewTabAsync(prompt, "https://github.com/sponsors/Werecodent");
            case "HOME":
                navigator.NavigateTo("", true);
                break;
            default:
                navigator.NavigateTo(target, true);
                break;
        }
        return Task.CompletedTask;
    }

    /// <summary>Opens the <paramref name="link"/> in a new tab.</summary>
    /// <param name="link">Target destination to navigate to.</param>
    /// <inheritdoc cref="RunAsync(string?,string,string)"/>
    private async Task OpenInNewTabAsync(string? prompt, string link)
    {
        try
        {
            await scriptRunner.InvokeVoidAsync("open", link, "_blank");
            _history.AddResponse(prompt, "Opened link in a new tab.");
        }
        catch (Exception)
        {
            _history.AddError(prompt, "Error: 503 (Service Unavailable)");
        }
    }

    /// <inheritdoc/>
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        await _promptRef!.Element!.Value.FocusAsync();
        try
        {
            await scriptRunner.InvokeVoidAsync("scrollToPageBottom");
        }
        catch
        {
            // Failure to scroll is not a critical error.
        }
    }
}

#pragma warning restore
