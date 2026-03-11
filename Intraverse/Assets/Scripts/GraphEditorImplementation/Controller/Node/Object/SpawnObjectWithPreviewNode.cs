using DigitalTwinMaker.Connector;
using DigitalTwinMaker.Scene;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node.Umi3d;
using System.Collections.Generic;
using umi3d.edk.collaboration;
using UnityEngine;

namespace Intraverse.GraphEditor.Implementation.Controller.Node.Object
{
    [NodeLabel("Object/Spawn Object (Deprecated)")]
    public class SpawnObjectWithPreviewNode : AbstractUMI3DNodeController
    {
        /// <summary>
        /// List of all assets created by all <see cref="SpawnObjectNode"/>.
        /// </summary>
        private static List<AbstractAsset> globalAssetsCreated = new();

        /// <summary>
        /// Was <paramref name="asset"/> created by a <see cref="SpawnObjectNode"/>.
        /// </summary>
        /// <param name="asset"></param>
        /// <returns></returns>
        public static bool IsCreatedBy(AbstractAsset asset) => globalAssetsCreated.Contains(asset);

        /// <summary>
        /// Assets created by this instance.
        /// </summary>
        private List<AbstractAsset> assetsCreated = new();

        public SpawnObjectWithPreviewNode(IGraphController controller, ITransactionDispatcher dispatcher)
            : base(controller, dispatcher)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Tooltip = "Spawn a new object in the scene. Only use it if you need object preview.\n" + GraphEditorName.nodeOnlyWorkWhenServerLaunched + "\n" + GraphEditorName.nodeModificationsNotSaved;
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
                    .Filter(GraphEditorFilter.objectResourceFilter)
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
                CreateValueOutAnchor(GraphEditorName.abstractAssetName, typeof(AbstractAsset))
                    .Tooltip("Object created")
                    .Build()
            };
        }

        private async void Trigger(GraphAnchor anchor, object _)
        {
            if (!UMI3DCollaborationServer.Instance.isRunning || this.GraphController.Context is null)
                return;

            bool wait = false;
            try
            {
                ResourceInformation info = GraphObjectConverter.TryConvert<ResourceInformation>(this.Inputs[1].Value);
                AbstractAsset parent = GraphObjectConverter.TryConvert<AbstractAsset>(this.Inputs[2].Value);

                Vector3 parentPos = parent?.transform.localPosition ?? Vector3.zero;
                Quaternion parentRot = parent?.transform.localRotation ?? Quaternion.identity;

                Vector3 pos = GraphObjectConverter.TryConvert<Vector3>(this.Inputs[3].Value);
                Vector3 rot = GraphObjectConverter.TryConvert<Vector3>(this.Inputs[4].Value);

                if (info is not null)
                {
                    wait = true;

                    PlayAPI.LoadResource(info, (asset) =>
                    {
                        this.assetsCreated.Insert(0, asset);
                        globalAssetsCreated.Insert(0, asset);

                        this.TransactionDispatcher.AddIfNotNull(asset.object3D.objectRotation.SetValue(Quaternion.Euler(rot)), true);

                        if (parent is not null) // Instanciating reset parent transform to its Sketcher value.
                        {
                            this.TransactionDispatcher.AddIfNotNull(parent.object3D.objectPosition.SetValue(parentPos), true);
                            this.TransactionDispatcher.AddIfNotNull(parent.object3D.objectRotation.SetValue(parentRot), true);
                        }

                        this.Outputs[1].Value = asset;

                        wait = false;

                    }, (asset) =>
                    {
                        UnityEngine.Debug.LogError("Impossible to spawn object.");
                        wait = false;
                    },
                    pos,
                    parent);
                }
            }
            catch (System.Exception ex)
            {
                UnityEngine.Debug.LogError(nameof(SpawnObjectNode) + " Exception.");
                UnityEngine.Debug.LogException(ex);
            }

            while (wait)
                await UMI3DAsyncManager.Yield();

            this.Outputs[0].TriggerObservers();
        }

        public override void OnDelete()
        {
            base.OnDelete();

            foreach (AbstractAsset asset in this.assetsCreated)
            {
                if (asset?.IsDestroyed ?? true)
                    continue;

                globalAssetsCreated.Remove(asset);
                PlayAPI.Delete(asset as TwinAsset, false);
            }

            this.assetsCreated.Clear();
        }
    }
}

