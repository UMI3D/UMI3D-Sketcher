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
            get => this.connector;
            set
            {
                this.connector = value;

                PlayAPI.OnAssetConnectorModified(this, this.connector);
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

        public override TwinMemoryDiffModification GetDiffSave()
        {
            if (this.currentState == null)
            {
                Debug.LogError("Shouldn't pass by here. We should never get a diff save if current state has not been set.");
                return null;
            }

            TwinMemoryDiffModification diffJson = base.GetDiffSave() ?? new TwinMemoryDiffModification { Type = DiffType.Asset };

            diffJson.SetField("assetId", this.id);

            if ((this.parent as GenericPart) != null)
            {
                if (!this.currentState.HasField("parentProductId")
                     || this.currentState.GetField<int>("parentProductId") != (this.parent as GenericPart).Product.id
                     || this.currentState.GetField<string>("parentName") != (this.parent as GenericPart).Name)
                {
                    diffJson.SetField("parentProductId", (this.parent as GenericPart).Product.id);
                    diffJson.SetField("parentName", (this.parent as GenericPart).Name);
                }
            }
            else if (this.parent != null) // Parent is TwinAsset or SceneNode
            {
                if ((!this.currentState.HasField("parentId") || this.currentState.GetField<int>("parentId") != (this.parent as AbstractAsset).id))
                    diffJson.SetField("parentId", (this.parent as AbstractAsset).id);
            }

            return (diffJson.ModificationsCount > 2) ? diffJson : null;
        }

        public override List<Operation> ReceiveDiff(TwinMemoryDiffModification diff)
        {
            var operations = new List<Operation>();

            operations.AddRange(base.ReceiveDiff(diff));

            if (diff.HasField("parentProductId"))
            {
                var product = TwinPlayer.Instance.GetAsset(diff.GetField<int>("parentProductId")) as GenericProduct;

                if (product == null)
                    Console.Log("Couldn't find the product where <b>" + this.Label + "</b> was moved under while loading a diff.", LOG_SEVERITY.Low);
                else
                {
                    var part = product.GetChildPartWithName(diff.GetField<string>("parentName")) as GenericPart;

                    Vector3 p = this.Position;
                    Vector3 r = this.Rotation;
                    Vector3 s = this.Scale;

                    if (part == null)
                        Console.Log("Part named <b>" + diff.GetField<string>("parentName") + "</b> couldn't be found when loading a diff.", LOG_SEVERITY.Low);
                    else
                        part.Add(this);

                    operations.Add(SetPosition(p));
                    operations.Add(SetRotation(r));
                    operations.Add(SetScale(s));
                }
            }

            if (diff.HasField("parentId"))
            {
                Vector3 p = this.Position;
                Vector3 r = this.Rotation;
                Vector3 s = this.Scale;

                AbstractAsset asset = TwinPlayer.Instance.GetAsset(diff.GetField<int>("parentId"));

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

            if ((this.parent as GenericPart) != null)
            {
                if (this.currentState.HasField("parentId"))
                    this.currentState.RemoveField("parentId");

                this.currentState.SetField("parentProductId", (this.parent as GenericPart).Product.id);
                this.currentState.SetField("parentName", (this.parent as GenericPart).Name);
            }
            else if (this.parent != null) // Parent is TwinAsset or SceneNode
            {
                if (this.currentState.HasField("parentProductId"))
                    this.currentState.RemoveField("parentProductId");

                if (this.currentState.HasField("parentName"))
                    this.currentState.RemoveField("parentName");

                this.currentState.SetField("parentId", (this.parent as AbstractAsset).id);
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

            if (this.scene != null && this.scene.isLoaded)
                UnityEngine.SceneManagement.SceneManager.UnloadSceneAsync(this.scene);
        }

        #endregion
    }
}