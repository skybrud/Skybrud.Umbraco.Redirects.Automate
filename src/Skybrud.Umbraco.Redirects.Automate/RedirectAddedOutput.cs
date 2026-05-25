using Skybrud.Umbraco.Redirects.Models;

namespace Skybrud.Umbraco.Redirects.Automate;

/// <summary>
/// Output for <see cref="RedirectAddedTrigger"/>.
/// </summary>
public class RedirectAddedOutput {

    /// <summary>
    /// Gets the redirect that was added.
    /// </summary>
    public required IRedirect Redirect { get; init; }

}