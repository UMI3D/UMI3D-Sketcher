using DigitalTwinMaker.Scene;
#if UNITY_REFERENCES
using Intraverse.Common.GenericUIElement;
#endif
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node;
using System;
using umi3d.edk;

namespace Intraverse.GraphEditor.Implementation.Controller.Node.Component.Text
{
    [NodeLabel("Component/Text/Get Text")]
    public class TextComponentGetTextNode : AbstractNodeController
    {
        private GraphAnchor componentInAnchor, userInAnchor, triggerOutAnchor, textOutAnchor;

        public TextComponentGetTextNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Tooltip = "Get text for a Text Component.\n" + GraphEditorName.nodeOnlyWorkWhenServerLaunched + "\n" + GraphEditorName.nodeModificationsNotSaved;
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
                CreateValueInAnchor("User", typeof(UMI3DUser))
                    .Tooltip("If not null, get the user for this specific user")
                    .Build(out this.userInAnchor),
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("")
                    .Build(out this.triggerOutAnchor),
                CreateValueOutAnchor("Text", typeof(string))
                    .Build(out this.textOutAnchor)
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
                    UMI3DUser user = this.userInAnchor.TryConvertValue<UMI3DUser>();

                    string text = user == null ? componentText.Umi3dText.Text.GetValue() : componentText.Umi3dText.Text.GetValue(user);
                    this.textOutAnchor.Value = text;
                }
            }
            catch (Exception ex)
            {
                this.GraphController.Logger.LogError(nameof(TextComponentGetTextNode) + " Exception");
                UnityEngine.Debug.LogException(ex);
                this.textOutAnchor.Value = string.Empty;
            }

            this.triggerOutAnchor.TriggerObservers();
        }
    }
}

