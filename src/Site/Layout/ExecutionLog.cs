using System.Collections;
using Microsoft.AspNetCore.Components;

namespace Werecodent.Websiterminal.Site.Layout;

/// <summary>Tracks previously executed commands.</summary>
public sealed class ExecutionLog : IEnumerable<Execution>
{
    /// <summary>The executed commands.</summary>
    private readonly List<Execution> _log = [];

    /// <summary>Current prompt being viewed.</summary>
    private int _currentView = 0;

    /// <inheritdoc/>
    public IEnumerator<Execution> GetEnumerator()
    {
        return _log.GetEnumerator();
    }

    /// <inheritdoc/>
    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    /// <summary>Resets the currently prompt view order.</summary>
    /// <remarks>The default prompt is <see langword="null"/> representing the next prompt to add.</remarks>
    public void ResetPromptView()
    {
        _currentView = 0;
    }

    /// <summary>Moves the view to the previous execution.</summary>
    /// <returns>The previous execution's prompt.</returns>
    /// <remarks>Loops back to <see langword="null"/> past the first prompt.</remarks>
    public string? ViewPreviousPrompt()
    {
        if (--_currentView < 0)
        {
            _currentView = _log.Count;
        }
        return ViewCurrentPrompt();
    }

    /// <summary>Moves the view to the next execution.</summary>
    /// <returns>The next execution's prompt.</returns>
    /// <remarks>Loops back to <see langword="null"/> past the last prompt.</remarks>
    public string? ViewNextPrompt()
    {
        if (++_currentView > _log.Count)
        {
            _currentView = 0;
        }
        return ViewCurrentPrompt();
    }

    /// <summary>Grabs the prompt under the view's current execution.</summary>
    /// <returns>The current execution's prompt.</returns>
    /// <remarks>The default prompt is <see langword="null"/> representing the next prompt to add.</remarks>
    private string? ViewCurrentPrompt()
    {
        return (_currentView == 0) ? null : _log[_currentView - 1].Prompt;
    }

    /// <summary>Adds a successful command to the log.</summary>
    /// <param name="prompt">Command that was executed.</param>
    /// <param name="response">Result for the <paramref name="prompt"/>.</param>
    public void AddResponse(string? prompt, string? response)
    {
        _log.Add(
            new Execution()
            {
                IsError = false,
                Prompt = prompt,
                Result = response == null ? null : (MarkupString)response,
            }
        );
    }

    /// <summary>Adds a failed command to the log.</summary>
    /// <param name="prompt">Command that was executed.</param>
    /// <param name="error">Result for the <paramref name="prompt"/>.</param>
    public void AddError(string? prompt, string error)
    {
        _log.Add(
            new Execution()
            {
                IsError = true,
                Prompt = prompt,
                Result = (MarkupString)error,
            }
        );
    }
}
