using Microsoft.AspNetCore.Components;

namespace Werecodent.Websiterminal.Site.Layout;

/// <summary>Associates a prompt with its result.</summary>
public sealed class Execution
{
    /// <summary>If the <see cref="Prompt"/> resulted in an error for the <see cref="Result"/>.</summary>
    public bool IsError { get; set; } = true;

    /// <summary>Execution result for the <see cref="Prompt"/> to display.</summary>
    public MarkupString? Result { get; set; }

    /// <summary>Command that was executed.</summary>
    public string? Prompt { get; set; }
}
