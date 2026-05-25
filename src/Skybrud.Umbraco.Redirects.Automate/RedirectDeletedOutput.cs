using Skybrud.Umbraco.Redirects.Models;

namespace Skybrud.Umbraco.Redirects.Automate;

/// <summary>
/// Output for <see cref="RedirectDeletedTrigger"/>.
/// </summary>
public class RedirectDeletedOutput {

    /// <summary>
    /// Gets the redirect that was deleted.
    /// </summary>
    public required IRedirect Redirect { get; init; }

}