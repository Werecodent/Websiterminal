using System.Diagnostics.CodeAnalysis;
using Werecodent.Websiterminal.Site.Components;

namespace Werecodent.Websiterminal.Site;

/// <summary>Contains the assembly's entrypoint.</summary>
[ExcludeFromCodeCoverage]
internal static class Program
{
    /// <summary>Initializes and runs the website.</summary>
    /// <param name="args">Command-line arguments.</param>
    /// <returns>A <see cref="Task"/> that represents the asynchronous operation.</returns>
    public static Task Main(string[] args)
    {
        WebApplication app = ConfigureHost(args).Build();

        // Configure the HTTP request pipeline.
        if (!app.Environment.IsDevelopment())
        {
            _ = app.UseExceptionHandler("/Error", createScopeForErrors: true);
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            _ = app.UseHsts();
        }

        _ = app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
        _ = app.UseHttpsRedirection();

        _ = app.MapStaticAssets();
        _ = app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

        return app.RunAsync();
    }

    internal static WebApplicationBuilder ConfigureHost(string[] args)
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
        _ = builder.Services.AddRazorComponents().AddInteractiveServerComponents();
        return builder;
    }
}
