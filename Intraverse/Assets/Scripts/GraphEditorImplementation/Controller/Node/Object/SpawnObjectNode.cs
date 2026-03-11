using DigitalTwinMaker;
using DigitalTwinMaker.Connector;
using DigitalTwinMaker.Scene;
#if UNITY_REFERENCES
using Intraverse.Common.GenericUIElement;
#endif
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node.Umi3d;
using System.Collections.Generic;
using umi3d.edk;
using umi3d.edk.collaboration;
using UnityEngine;

namespace Intraverse.GraphEditor.Implementation.Controller.Node.Object
{
    [NodeLabel("Object/Spawn Object")]
    public class SpawnObjectNode : AbstractUMI3DNodeController
    {

        /// <summary>
        /// Was <paramref name="asset"/> created by a <see cref="SpawnObjectNode"/>.
        /// </summary>
        /// <param name="asset"></param>
        /// <returns></returns>
        public static bool IsCreatedBy(GameObject asset) =>
#if UNITY_REFERENCES
            GraphEditorController.globalAssetsCreated.Contains(asset);
#else
            false;
#endif

        /// <summary>
        /// Assets created by this instance.
        /// </summary>
        private List<GameObject> assetsCreated = new();

        public SpawnObjectNode(IGraphController controller, ITransactionDispatcher dispatcher) : base(controller, dispatcher)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Tooltip = "Spawn a new object in the scene.\n" + GraphEditorName.nodeOnlyWorkWhenServerLaunched + "\n" + GraphEditorName.nodeModificationsNotSaved;
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(Trigger)
                    .Build(),
                CreateValueInAnchor(GraphEditorName.resourceInformationName, typeof(ResourceInformation))
                    .ValueInteractable()
                    .Tooltip("Asset explorer resource of 3d object to spawn")
#if UNITY_REFERENCES
                    .Filter(InputFieldFactory.OBJECT_RESOURCE_FILTER)
#endif
                    .Build(),
                CreateValueInAnchor("Parent", typeof(AbstractAsset))
                    .Tooltip("Parent object, if null, object will be spawn in scene root")
                    .ValueInteractable()
                    .Build(),
                CreateValueInAnchor("Position", typeof(Vector3))
                    .Tooltip("Local position of spawned object")
                    .ValueInteractable()
                    .DefaultValue(Vector3.zero)
                    .Build(),
                CreateValueInAnchor("Rotation", typeof(Vector3))
                    .Tooltip("Local rotation of spawned object (degree angles")
                    .ValueInteractable()
                    .DefaultValue(Vector3.zero)
                    .Build()
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("")
                    .Build(),
                CreateValueOutAnchor(GraphEditorName.abstractAssetName, typeof(UMI3DNode))
                    .Tooltip("Object created")
                    .Build()
            };
        }

        private async void Trigger(GraphAnchor anchor, object _)
        {
            if (!UMI3DCollaborationServer.Instance.isRunning || this.GraphController.Context is null)
                return;

            try
            {
                ResourceInformation info = GraphObjectConverter.TryConvert<ResourceInformation>(this.Inputs[1].Value);
                AbstractAsset parent = GraphObjectConverter.TryConvert<AbstractAsset>(this.Inputs[2].Value);

                Vector3 pos = GraphObjectConverter.TryConvert<Vector3>(this.Inputs[3].Value);
                Vector3 rot = GraphObjectConverter.TryConvert<Vector3>(this.Inputs[4].Value);

                if (info is not null)
                {
                    GameObject obj = new("SpawnObjectNode_" + info.name);
                    UMI3DModel model = obj.AddComponent<UMI3DModel>();
                    model.objectModel.SetValue(await info.ToResourceAsync());

                    this.assetsCreated.Insert(0, obj);
#if UNITY_REFERENCES
                    GraphEditorController.globalAssetsCreated.Insert(0, obj);
#endif

                    if (parent is not null) // Instantiating reset parent transform to its Sketcher value.
                        model.transform.SetParent(parent.transform);
                    else
                        model.transform.SetParent(TwinPlayer.Instance.root);

                    model.objectPosition.SetValue(pos);
                    model.objectRotation.SetValue(Quaternion.Euler(rot));

                    this.TransactionDispatcher.AddIfNotNull(model.GetLoadEntity(), true);

                    this.Outputs[1].Value = model;
                }
            }
            catch (System.Exception ex)
            {
                UnityEngine.Debug.LogError(nameof(SpawnObjectNode) + " Exception.");
                UnityEngine.Debug.LogException(ex);
            }

            this.Outputs[0].TriggerObservers();
        }

        public override void OnDelete()
        {
            base.OnDelete();

            foreach (GameObject asset in this.assetsCreated)
            {
                if (!asset)
                    continue;

                GameObject.Destroy(asset);
#if UNITY_REFERENCES
                GraphEditorController.globalAssetsCreated.Remove(asset);
#endif
            }

            this.assetsCreated.Clear();
        }
    }
}

