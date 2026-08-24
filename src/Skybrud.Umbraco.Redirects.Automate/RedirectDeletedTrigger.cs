using System.Collections.Generic;
using Skybrud.Umbraco.Redirects.Notifications;
using Umbraco.Automate.Core.Triggers;

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Skybrud.Umbraco.Redirects.Automate;

/// <summary>
/// Trigger fired when a redirect is deleted from the system. This trigger can be used to perform actions such as clearing caches, updating search indexes, or sending notifications to administrators when redirects are removed.
/// </summary>
[Trigger("redirectDeleted", "Redirect Deleted")]
public class RedirectDeletedTrigger : NotificationTriggerBase<RedirectDeletedSettings, RedirectDeletedOutput, RedirectDeletedNotification> {

    public override string Description => "Fires when a redirect is deleted.";

    public override string Group => "Skybrud Redirects";

    public override string Icon => "icon-arrow-right";

    public RedirectDeletedTrigger(TriggerInfrastructure infrastructure) : base(infrastructure) { }

    public override IEnumerable<TriggerEvent> MapEvent(RedirectDeletedNotification notification) {
        yield return new TriggerEvent<RedirectDeletedOutput> {
            TriggerAlias = Alias,
            InitiatorType = "system",
            Output = new RedirectDeletedOutput {
                Redirect = RedirectInfo.FromRedirect(notification.Redirect)
            }
        };
    }

}