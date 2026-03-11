using DigitalTwinMaker.Scene;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node;
using System;
using System.Collections;
using System.Collections.Generic;
using umi3d.edk;
using umi3d.edk.collaboration;
using UnityEngine;

namespace Intraverse.GraphEditor.Implementation.Controller.Node.Component.Text
{
    [NodeLabel("Component/Text/Set Text")]
    public class TextComponentSetTextNode : AbstractNodeController
    {
        public TextComponentSetTextNode(GraphController controller) : base(controller)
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
                    .Filter(GraphEditorFilter.GetFilterForType(typeof(ComponentText)))
                    .Tooltip("Component Text to modify")
                    .Build(),
                CreateValueInAnchor("Text", typeof(string))
                    .ValueInteractable()
                    .Tooltip("Value to set")
                    .Build(),
                CreateValueInAnchor("Users", typeof(IEnumerable<UMI3DUser>))
                    .Tooltip(GraphEditorName.usersTooltip)
                    .Build(),
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("").Build()
            };
        }

        private void Trigger (GraphAnchor anchor, object _)
        {
            if (this.GraphController.Context is null)
                return;

            try
            {
                if (GraphObjectConverter.TryConvert<ComponentText>(this.Inputs[1].Value) is ComponentText componentText)
                {
                    IEnumerable<UMI3DUser> users = GraphObjectConverter.TryConvert<IEnumerable<UMI3DUser>>(this.Inputs[3].Value);

                    Transaction t = new () { reliable = true };
                    string str = GraphObjectConverter.TryConvert<string>(this.Inputs[2].Value);
                    str ??= string.Empty;
                    t.AddIfNotNull(componentText.SetText(str, users));

                    if (t.Count() > 0)
                        t.Dispatch();
                }
            }catch (Exception ex)
            {
                UnityEngine.Debug.LogError(nameof(TextComponentSetTextNode) + " Exception");
                UnityEngine.Debug.LogException(ex);
            }

            this.Outputs[0].TriggerObservers();
        }
    }
}

