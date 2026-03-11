using DigitalTwinMaker.Scene;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node;
using System;
using System.Collections.Generic;

namespace Intraverse.GraphEditor.Implementation.Controller.Node.Object
{
    [NodeLabel("Object/Destroy Object")]
    public class DestroyObjectNode : AbstractNodeController
    {
        public DestroyObjectNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(Trigger)
                    .Build(),
                CreateValueInAnchor(GraphEditorName.abstractAssetName, typeof(AbstractAsset))
                    .ValueInteractable()
                    .Filter(GraphEditorFilter.objectResourceFilter)
                    .Tooltip("Select the item you want to destroy")
                    .Build()
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateTriggerOutAnchor("")
                    .Build()
            };
        }

        protected override void DefineNode()
        {
            this.Node.Tooltip = "Destroy an object. Can only destroy object created by a Spawn Object node.\n" + GraphEditorName.nodeOnlyWorkWhenServerLaunched;
        }

        private void Trigger(GraphAnchor anchor, object _)
        {
            AbstractAsset obj = GraphObjectConverter.TryConvert<AbstractAsset>(this.Inputs[1].Value);

            if (obj is not null && SpawnObjectNode.IsCreatedBy(obj))
            {
                try
                {
                    PlayAPI.Delete(obj as TwinAsset, false);
                }
                catch (Exception ex)
                {
                    UnityEngine.Debug.LogError("Destroy Object Node : error while deleting object");
                    UnityEngine.Debug.LogException(ex);
                }
            }
            else
            {
                UnityEngine.Debug.LogError("Couldn't destroy asset : object null or not created by a SpawnObject node.");
            }

            this.Outputs[0].TriggerObservers();
        }
    }
}

