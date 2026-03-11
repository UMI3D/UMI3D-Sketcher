using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;
using System.Linq;
using umi3d.common;
using umi3d.edk;
using umi3d.edk.collaboration;
using UnityEngine;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.User.Action
{
    [NodeLabel("User/Action/Send Notification")]
    public class SendNotificationNode : AbstractUMI3DNodeController
    {
        private GraphAnchor notificationPriorityInAnchor, usersInAnchor, durationInAnchor, titleInAnchor, messageInAnchor, triggerOutAnchor;

        private readonly IUMI3DServer server;

        public SendNotificationNode(IGraphController controller, ITransactionDispatcher dispatcher)
            : this(controller, dispatcher, UMI3DServer.Instance)
        {
        }

        public SendNotificationNode(IGraphController controller, ITransactionDispatcher dispatcher, IUMI3DServer server)
            : base(controller, dispatcher)
        {
            this.server = server;
        }

        protected override void DefineNode()
        {
            this.Node.Tooltip = "Used to send notification to user";
            this.Node.Color = GraphEditorColor.userColor;
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(Trigger)
                    .Build(),
                CreateValueInAnchor("Title", typeof(string))
                    .Tooltip("Title of the notification")
                    .ValueInteractable()
                    .Build(out this.titleInAnchor),
                CreateValueInAnchor("Message", typeof(string))
                    .Tooltip("Message of the notification")
                    .ValueInteractable()
                    .Build(out this.messageInAnchor),
                CreateValueInAnchor("Duration", typeof(float))
                    .Tooltip("Duration of the notification in seconds")
                    .ValueInteractable()
                    .OnTrigger(SetDuration)
                    .Build(out this.durationInAnchor),
                CreateValueInAnchor("Users", typeof(IEnumerable<UMI3DUser>))
                    .Tooltip("Users that will receive the notification.\n" + GraphEditorName.usersTooltip)
                    .Build(out this.usersInAnchor),
                CreateValueInAnchor("Notification Priority", typeof(NotificationPriority))
                    .ValueInteractable()
                    .Build(out this.notificationPriorityInAnchor),
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("").Build(out this.triggerOutAnchor)
            };
        }

        private void SetDuration(GraphAnchor anchor, object value)
        {
            float duration = GraphObjectConverter.TryConvert<float>(value);
            duration = Mathf.Clamp(duration, 0f, float.MaxValue);

            anchor.Value = duration;
        }

        private void Trigger(GraphAnchor anchor, object _)
        {
            if (this.GraphController.Context == null)
                return;

            string title = this.titleInAnchor.TryConvertValue<string>();
            string message = this.messageInAnchor.TryConvertValue<string>();
            float duration = this.durationInAnchor.TryConvertValue<float>();
            IEnumerable<UMI3DUser> users = this.usersInAnchor.TryConvertValue<IEnumerable<UMI3DUser>>();
            users ??= this.server.UserSetWhenHasJoined();
            NotificationPriority priority = this.notificationPriorityInAnchor.TryConvertValue<NotificationPriority>();

            LoadEntity op = new UMI3DNotification(priority, title, message, duration, null, null).GetLoadEntity(users.ToHashSet());

            this.TransactionDispatcher.AddIfNotNull(op, true);

            this.triggerOutAnchor.TriggerObservers();
        }
    }
}