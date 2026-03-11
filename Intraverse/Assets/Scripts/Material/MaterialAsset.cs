using System;
using System.Collections.Generic;
using umi3d.edk;
using UnityEngine;

namespace DigitalTwinMaker.MaterialAsset
{
    public class MaterialLabel : Attribute
    {
        private string label;

        public MaterialLabel(string label)
        {
            this.label = label;
        }

        public virtual string Label
        {
            get => this.label;

            set => this.label = value;
        }
    }

    public class MaterialModId : Attribute
    {
        private string id;

        public MaterialModId(string id)
        {
            this.id = id;
        }

        public virtual string Id
        {
            get => this.id;

            set => this.id = value;
        }
    }

    public class HiddenMaterial : Attribute
    {
        private bool hideAddToAsset;
        private bool hideInAsset;

        public HiddenMaterial(bool hideAddToAsset, bool hideInAsset)
        {
            this.hideAddToAsset = hideAddToAsset;
            this.hideInAsset = hideInAsset;
        }

        public virtual bool HideAddToAsset
        {
            get => this.hideAddToAsset;

            set => this.hideAddToAsset = value;
        }

        public virtual bool HideInAsset
        {
            get => this.hideInAsset;

            set => this.hideInAsset = value;
        }
    }

    public class Subscription
    {
        public MaterialAsset subscribedTo;
        protected bool isSubscribed;
        public Action MaterialDeleted;
        public Action MaterialUpdated;

        /// <summary>
        /// Constructor. Adds the subscription to the connector and calls OnSubscription of this connector.
        /// </summary>
        /// <param name="material">The connector to subscribe to.</param>
        public Subscription(MaterialAsset material, Action materialDeleted, Action materialUpdated)
        {
            this.isSubscribed = false;
            this.subscribedTo = material;
            this.MaterialDeleted = materialDeleted;
            this.MaterialUpdated = materialUpdated;
        }

        /// <summary>
        /// Add the Subscription to the connector it is connected to. Call the OnSubscription of the connector.
        /// </summary>
        public void Subscribe()
        {
            if (!this.isSubscribed)
            {
                this.isSubscribed = true;

                this.subscribedTo.subscriptions.Add(this);

                this.subscribedTo.OnSubscription(this);
            }
        }

        /// <summary>
        /// Unsubscribe to the connector. Effectively removes itself from the subscriptions list of the connector, and calls the OnUnsubscription of this connector.
        /// </summary>
        public void Unsubscribe()
        {
            if (this.isSubscribed)
            {
                this.isSubscribed = false;

                this.subscribedTo.subscriptions.Remove(this);

                this.subscribedTo.OnUnsubscription(this);
            }
        }
    }

    public abstract class MaterialAsset : IDiffSave
    {
        #region IDiffSave

        public TwinMemoryDiffModification currentState = null;

        public TwinMemoryDiffModification CurrentState => this.currentState;

        public bool needDeleteDiff = false;

        public bool NeedDeleteDiff { get => this.needDeleteDiff; set => this.needDeleteDiff = value; }

        public virtual TwinMemoryDiffModification GetDiffSave()
        {
            if (this.currentState == null)
            {
                Debug.LogError("Shouldn't pass by here. We should never get a diff save if current state has not been set.");
                return null;
            }

            var diffJson = new TwinMemoryDiffModification { Type = DiffType.MaterialAsset };
            int diffs = 0;

            diffJson.SetField("materialId", this.id);

            Gfi.Utils.Json.JSONObject currentInformation = Gfi.Utils.Json.JsonUtility.PreSerialize(GetMessage());
            string currentStateInformation = this.currentState.GetField<AbstractMaterialMessage>("information").ToString();

            if (currentInformation.ToString().CompareTo(currentStateInformation) != 0 && ++diffs >= 0)
                diffJson.SetField("information", GetMessage());

            return (diffs > 0) ? diffJson : null;
        }

        public virtual TwinMemoryDiffModification GetDiffDelete()
        {
            TwinMemoryDiffModification deleteJson = null;

            if (this.NeedDeleteDiff)
            {
                deleteJson = new TwinMemoryDiffModification { Type = DiffType.MaterialAsset };
                deleteJson.SetField("materialId", this.id);
            }

            return deleteJson;
        }

        public virtual List<Operation> ReceiveDiff(TwinMemoryDiffModification diff)
        {
            var operations = new List<Operation>();

            if (diff.HasField("information"))
                ReceiveMessage(diff.GetField<AbstractMaterialMessage>("information"));

            return operations;
        }

        public virtual void SetCurrentState()
        {
            if (this.currentState == null)
                this.currentState = new TwinMemoryDiffModification { Type = DiffType.MaterialAsset };

            this.currentState.SetField("information", GetMessage());

            this.needDeleteDiff = true;
        }
        #endregion

        public Connector.IAssetMaterialAssetConnector Connector = null;
        public Connector.AssetMaterialAssetInformation Information = null;

        public List<Subscription> subscriptions = new();

        public string id = "";
        public string pathInExplorer = "";

        protected abstract MaterialAsset Clone_CreateEmptyMaterial();

        /// <summary>
        /// Clone the material.
        /// </summary>
        /// <returns>The cloned material.</returns>
        public MaterialAsset Clone()
        {
            MaterialAsset cloned = Clone_CreateEmptyMaterial();
            cloned.Connector = this.Connector;
            cloned.Information = new Connector.AssetMaterialAssetInformation(this.Information);
            _Clone(cloned);
            return cloned;
        }

        /// <summary>
        /// Clone the material.
        /// </summary>
        /// <returns>The cloned material.</returns>
        public virtual void _Clone(MaterialAsset cloned)
        {
            cloned?.ReceiveMessage(GetMessage());
        }

        public virtual void Delete()
        {
            this.subscriptions.ForEach((s) => s?.MaterialDeleted?.Invoke());
        }

        public abstract void ReceiveMessage(AbstractMaterialMessage message);

        public virtual Connector.AssetMaterialAssetInformation GetInformation()
        {
            this.Information.memory = GetMessage();

            return this.Information;
        }

        public abstract AbstractMaterialMessage GetMessage();

        private readonly Dictionary<string, MaterialOverrider> overriderMap = new();

        public MaterialOverrider GetMaterial(string id)
        {
            return id != null && this.overriderMap.TryGetValue(id, out MaterialOverrider material) ? material : null;
        }

        protected abstract MaterialOverrider CreateMaterialOverrider(List<string> overridedMaterials);

        public (string id, MaterialOverrider overrider) GetMaterial(List<string> overridedMaterials)
        {
            string id = Guid.NewGuid().ToString();
            MaterialOverrider overrider = CreateMaterialOverrider(overridedMaterials);
            this.overriderMap[id] = overrider;

            return (id, overrider);
        }

        protected abstract void UpdateMaterial(MaterialOverrider overrider, List<string> overridedMaterials);

        public MaterialOverrider UpdateMaterial(string id, List<string> overridedMaterials)
        {
            MaterialOverrider overrider = GetMaterial(id);
            UpdateMaterial(overrider, overridedMaterials);
            return overrider;
        }

        protected void MaterialUpdated()
        {
            this.subscriptions.ForEach((s) => s?.MaterialUpdated?.Invoke());
        }

        public abstract void UnregisterMaterial(MaterialOverrider overrider);

        public void UnregisterMaterial(string id)
        {
            MaterialOverrider overrider = GetMaterial(id);
            UnregisterMaterial(overrider);
            this.overriderMap.Remove(id);
        }

        public virtual void OnSubscription(Subscription subscription) { }
        public virtual void OnUnsubscription(Subscription subscription) { }
    }

    public class AbstractMaterialMessage : AbstractComponentMessage
    {
    }
}