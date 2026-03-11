using DigitalTwinMaker.Scene;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node.Umi3d;
using System;
using System.Collections.Generic;
using umi3d.edk;
using UnityEngine;

namespace Intraverse.GraphEditor.Implementation.Controller.Node.Object
{
    [NodeLabel("Object/Destroy Object")]
    public class DestroyObjectNode : AbstractUMI3DNodeController
    {
        public DestroyObjectNode(IGraphController controller, ITransactionDispatcher dispatcher) : base(controller, dispatcher)
        {
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(Trigger)
                    .Build(),
                CreateValueInAnchor(GraphEditorName.abstractAssetName, typeof(UMI3DNode))
                    .ValueInteractable()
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
            UMI3DNode obj = GraphObjectConverter.TryConvert<UMI3DNode>(this.Inputs[1].Value);

            if (obj && (SpawnObjectNode.IsCreatedBy(obj.gameObject) || SpawnObjectWithPreviewNode.IsCreatedBy(obj.GetComponent<AbstractAsset>())))
            {
                try
                {
                    this.TransactionDispatcher.AddIfNotNull(obj.GetDeleteEntity(), true);

                    GameObject.Destroy(obj.gameObject);
                }
                catch (Exception ex)
                {
                    UnityEngine.Debug.LogError("Destroy Object Node : error while deleting object");
                    UnityEngine.Debug.LogException(ex);
                }
            }
            else if (obj)
            {
                UnityEngine.Debug.LogError("Couldn't destroy asset : object not created by a SpawnObject node.");
            }
            else
            {
                UnityEngine.Debug.LogError("Couldn't destroy asset : object null.");
            }

            this.Outputs[0].TriggerObservers();
        }
    }
}

