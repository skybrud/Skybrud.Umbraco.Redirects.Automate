using Skybrud.Umbraco.Redirects.Models;

namespace Skybrud.Umbraco.Redirects.Automate;

/// <summary>
/// Output for <see cref="RedirectSavedTrigger"/>.
/// </summary>
public class RedirectSavedOutput {

    /// <summary>
    /// Gets the redirect that was saved.
    /// </summary>
    public required IRedirect Redirect { get; init; }

}