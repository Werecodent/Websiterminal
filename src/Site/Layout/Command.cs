using Microsoft.AspNetCore.Components;

namespace Werecodent.Websiterminal.Site.Layout;

internal sealed class Command
{
    public bool IsError { get; set; } = true;

    public MarkupString? Result { get; set; }

    public string? Prompt { get; set; }
}
