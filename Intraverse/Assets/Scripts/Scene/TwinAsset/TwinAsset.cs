using DigitalTwinMaker.Connector;
using System.Collections.Generic;
using umi3d.edk;
using UnityEngine;

namespace DigitalTwinMaker.Scene
{
    public class TwinAsset : AbstractAsset
    {
        public bool IsNew;
        public bool isHidden;
        public AssetInformation assetInformation = null;

        private IAssetConnector connector = null;
        public IAssetConnector Connector
        {
            get => connector;
            set
            {
                connector = value;

                PlayAPI.OnAssetConnectorModified(this, connector);
            }
        }

        public float RealScale;

        protected override AbstractAsset SetupInstance(GameObject gameObject)
        {
            return this;
        }

        /// <summary>
        /// If the object is from a scene bundle.
        /// </summary>
        public UnityEngine.SceneManagement.Scene scene;

        #region Diffs

        public override Gfi.Utils.Json.JSONObject GetDiffSave()
        {
            if (currentState == null)
            {
                Debug.LogError("Shouldn't pass by here. We should never get a diff save if current state has not been set.");
                return null;
            }

            Gfi.Utils.Json.JSONObject diffJson = base.GetDiffSave() ?? new Gfi.Utils.Json.JSONObject();

            diffJson.AddField("assetId", id);

            if (parent as GenericPart != null)
            {
                if (!currentState.HasField("parentProductId")
                     || currentState.GetField("parentProductId").i != (parent as GenericPart).Product.id
                     || currentState.GetField("parentName").str != (parent as GenericPart).Name)
                {
                    diffJson.AddField("parentProductId", (parent as GenericPart).Product.id);
                    diffJson.AddField("parentName", (parent as GenericPart).Name);
                }
            }
            else if (parent != null) // Parent is TwinAsset or SceneNode
            {
                if ((!currentState.HasField("parentId") || currentState.GetField("parentId").i != (parent as AbstractAsset).id))
                    diffJson.AddField("parentId", (parent as AbstractAsset).id);
            }

            return (diffJson.Count > 2) ? diffJson : null;
        }

        public override List<Operation> ReceiveDiff(Gfi.Utils.Json.JSONObject diff)
        {
            var operations = new List<Operation>();

            operations.AddRange(base.ReceiveDiff(diff));

            if (diff.HasField("parentProductId"))
            {
                var product = TwinPlayer.Instance.GetAsset((int)diff.GetField("parentProductId").i) as GenericProduct;

                if (product == null)
                    Console.Log("Couldn't find the product where <b>" + Label + "</b> was moved under while loading a diff.", LOG_SEVERITY.Low);
                else
                {
                    var part = product.GetChildPartWithName(diff.GetField("parentName").str) as GenericPart;

                    Vector3 p = Position;
                    Vector3 r = Rotation;
                    Vector3 s = Scale;

                    if (part == null)
                        Console.Log("Part named <b>" + diff.GetField("parentName").str + "</b> couldn't be found when loading a diff.", LOG_SEVERITY.Low);
                    else
                        part.Add(this);

                    operations.Add(SetPosition(p));
                    operations.Add(SetRotation(r));
                    operations.Add(SetScale(s));
                }
            }

            if (diff.HasField("parentId"))
            {
                Vector3 p = Position;
                Vector3 r = Rotation;
                Vector3 s = Scale;

                AbstractAsset asset = TwinPlayer.Instance.GetAsset((int)diff.GetField("parentId").i);

                asset.Add(this);

                operations.Add(SetPosition(p));
                operations.Add(SetRotation(r));
                operations.Add(SetScale(s));
            }

            return operations;
        }

        public override void SetCurrentState()
        {
            base.SetCurrentState();

            if (parent as GenericPart != null)
            {
                if (currentState.HasField("parentId"))
                    currentState.RemoveField("parentId");

                currentState.AddField("parentProductId", (parent as GenericPart).Product.id);
                currentState.AddField("parentName", (parent as GenericPart).Name);
            }
            else if (parent != null) // Parent is TwinAsset or SceneNode
            {
                if (currentState.HasField("parentProductId"))
                    currentState.RemoveField("parentProductId");

                if (currentState.HasField("parentName"))
                    currentState.RemoveField("parentName");

                currentState.AddField("parentId", (parent as AbstractAsset).id);
            }
        }

        #endregion

        #region Delete

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void OnDestroy()
        {
            base.OnDestroy();

            if (scene != null && scene.isLoaded)
                UnityEngine.SceneManagement.SceneManager.UnloadSceneAsync(scene);
        }

        #endregion
    }
}