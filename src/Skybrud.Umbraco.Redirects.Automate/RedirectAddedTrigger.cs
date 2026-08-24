using System.Collections.Generic;
using Skybrud.Umbraco.Redirects.Notifications;
using Umbraco.Automate.Core.Triggers;

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Skybrud.Umbraco.Redirects.Automate;

/// <summary>
/// Trigger fired when a redirect is added to the system. This trigger can be used to perform actions such as clearing caches, updating search indexes, or sending notifications to administrators when new redirects are created.
/// </summary>
[Trigger("redirectAdded", "Redirect Added")]
public class RedirectAddedTrigger : NotificationTriggerBase<RedirectAddedSettings, RedirectAddedOutput, RedirectAddedNotification> {

    public override string Description => "Fires when a redirect is added.";

    public override string Group => "Skybrud Redirects";

    public override string Icon => "icon-arrow-right";

    public RedirectAddedTrigger(TriggerInfrastructure infrastructure) : base(infrastructure) { }

    public override IEnumerable<TriggerEvent> MapEvent(RedirectAddedNotification notification) {
        yield return new TriggerEvent<RedirectAddedOutput> {
            TriggerAlias = Alias,
            InitiatorType = "system",
            Output = new RedirectAddedOutput {
                Redirect = RedirectInfo.FromRedirect(notification.Redirect)
            }
        };
    }

}