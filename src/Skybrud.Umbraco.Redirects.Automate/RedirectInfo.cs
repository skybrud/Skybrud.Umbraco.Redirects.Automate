using System;
using Skybrud.Umbraco.Redirects.Models;

namespace Skybrud.Umbraco.Redirects.Automate;

/// <summary>
/// Concrete, serializable snapshot of an <see cref="IRedirect"/>. Used instead of <see cref="IRedirect"/>
/// directly on trigger outputs, as interface types are not supported by <c>System.Text.Json</c> deserialization.
/// </summary>
public class RedirectInfo {

    /// <summary>
    /// Gets the ID of the redirect.
    /// </summary>
    public int Id { get; init; }

    /// <summary>
    /// Gets the unique ID of the redirect.
    /// </summary>
    public Guid Key { get; init; }

    /// <summary>
    /// Gets the root node key of the redirect.
    /// </summary>
    public Guid RootKey { get; init; }

    /// <summary>
    /// Gets the inbound path of the redirect.
    /// </summary>
    public string? Path { get; init; }

    /// <summary>
    /// Gets the inbound query string of the redirect.
    /// </summary>
    public string? QueryString { get; init; }

    /// <summary>
    /// Gets the inbound URL of the redirect.
    /// </summary>
    public string? Url { get; init; }

    /// <summary>
    /// Gets whether the redirect is permanent.
    /// </summary>
    public bool IsPermanent { get; init; }

    /// <summary>
    /// Gets whether the query string should be forwarded.
    /// </summary>
    public bool ForwardQueryString { get; init; }

    /// <summary>
    /// Creates a new <see cref="RedirectInfo"/> based on the specified <paramref name="redirect"/>.
    /// </summary>
    public static RedirectInfo FromRedirect(IRedirect redirect) {
        return new RedirectInfo {
            Id = redirect.Id,
            Key = redirect.Key,
            RootKey = redirect.RootKey,
            Path = redirect.Path,
            QueryString = redirect.QueryString,
            Url = redirect.Url,
            IsPermanent = redirect.IsPermanent,
            ForwardQueryString = redirect.ForwardQueryString
        };
    }

}
