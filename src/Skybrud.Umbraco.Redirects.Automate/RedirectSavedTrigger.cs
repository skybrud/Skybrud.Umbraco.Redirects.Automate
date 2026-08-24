using System.Collections.Generic;
using Skybrud.Umbraco.Redirects.Notifications;
using Umbraco.Automate.Core.Triggers;

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Skybrud.Umbraco.Redirects.Automate;

/// <summary>
/// Trigger fired when a redirect is saved in the system. This trigger can be used to perform actions such as clearing caches, updating search indexes, or sending notifications to administrators when redirects are updated or modified.
/// </summary>
[Trigger("redirectSaved", "Redirect Saved")]
public class RedirectSavedTrigger : NotificationTriggerBase<RedirectSavedSettings, RedirectSavedOutput, RedirectSavedNotification> {

    public override string Description => "Fires when a redirect is saved.";

    public override string Group => "Skybrud Redirects";

    public override string Icon => "icon-arrow-right";

    public RedirectSavedTrigger(TriggerInfrastructure infrastructure) : base(infrastructure) { }

    public override IEnumerable<TriggerEvent> MapEvent(RedirectSavedNotification notification) {
        yield return new TriggerEvent<RedirectSavedOutput> {
            TriggerAlias = Alias,
            InitiatorType = "system",
            Output = new RedirectSavedOutput {
                Redirect = RedirectInfo.FromRedirect(notification.Redirect)
            }
        };
    }

}