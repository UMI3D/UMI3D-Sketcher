using DigitalTwinMaker.Scene;
#if UNITY_REFERENCES
using Intraverse.Common.GenericUIElement;
#endif
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node.Umi3d;
using System;
using System.Collections.Generic;
using umi3d.edk;

namespace Intraverse.GraphEditor.Implementation.Controller.Node.Component.Text
{
    [NodeLabel("Component/Text/Set Text")]
    public class TextComponentSetTextNode : AbstractUMI3DNodeController
    {
        private GraphAnchor componentInAnchor, textInAnchor, usersInAnchor, triggerOutAnchor;

        public TextComponentSetTextNode(IGraphController controller, ITransactionDispatcher dispatcher) : base(controller, dispatcher)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Tooltip = "Set text for a Text Component.\n" + GraphEditorName.nodeOnlyWorkWhenServerLaunched + "\n" + GraphEditorName.nodeModificationsNotSaved;
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(Trigger)
                    .Build(),
                CreateValueInAnchor("Component", typeof(AbstractComponent))
                    .ValueInteractable()
#if UNITY_REFERENCES
                    .Filter(InputFieldFactory.GetFilterForType(typeof(ComponentText)))
#endif
                    .Tooltip("Component Text to modify")
                    .Build(out this.componentInAnchor),
                CreateValueInAnchor("Text", typeof(string))
                    .ValueInteractable()
                    .Tooltip("Value to set")
                    .Build(out this.textInAnchor),
                CreateValueInAnchor("Users", typeof(IEnumerable<UMI3DUser>))
                    .Tooltip(GraphEditorName.usersTooltip)
                    .Build(out this.usersInAnchor),
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("")
                    .Build(out this.triggerOutAnchor)
            };
        }

        private void Trigger(GraphAnchor anchor, object _)
        {
            if (this.GraphController.Context == null)
                return;

            try
            {
                if (this.componentInAnchor.TryConvertValue<ComponentText>() is ComponentText componentText)
                {
                    IEnumerable<UMI3DUser> users = this.usersInAnchor.TryConvertValue<IEnumerable<UMI3DUser>>();

                    string str = this.textInAnchor.Value?.ToString();
                    str ??= string.Empty;

                    this.TransactionDispatcher.AddIfNotNull(componentText.SetText(str, users), true);
                }
            }
            catch (Exception ex)
            {
                this.GraphController.Logger.LogError(nameof(TextComponentSetTextNode) + " Exception");
                UnityEngine.Debug.LogException(ex);
            }

            this.triggerOutAnchor.TriggerObservers();
        }
    }
}

