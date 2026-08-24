namespace Skybrud.Umbraco.Redirects.Automate;

/// <summary>
/// Output for <see cref="RedirectSavedTrigger"/>.
/// </summary>
public class RedirectSavedOutput {

    /// <summary>
    /// Gets the redirect that was saved.
    /// </summary>
    public required RedirectInfo Redirect { get; init; }

}