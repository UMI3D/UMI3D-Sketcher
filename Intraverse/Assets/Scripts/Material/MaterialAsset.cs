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
            get => label;

            set => label = value;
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
            get => id;

            set => id = value;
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
            get => hideAddToAsset;

            set => hideAddToAsset = value;
        }

        public virtual bool HideInAsset
        {
            get => hideInAsset;

            set => hideInAsset = value;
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
            isSubscribed = false;
            subscribedTo = material;
            MaterialDeleted = materialDeleted;
            MaterialUpdated = materialUpdated;
        }

        /// <summary>
        /// Add the Subscription to the connector it is connected to. Call the OnSubscription of the connector.
        /// </summary>
        public void Subscribe()
        {
            if (!isSubscribed)
            {
                isSubscribed = true;

                subscribedTo.subscriptions.Add(this);

                subscribedTo.OnSubscription(this);
            }
        }

        /// <summary>
        /// Unsubscribe to the connector. Effectively removes itself from the subscriptions list of the connector, and calls the OnUnsubscription of this connector.
        /// </summary>
        public void Unsubscribe()
        {
            if (isSubscribed)
            {
                isSubscribed = false;

                subscribedTo.subscriptions.Remove(this);

                subscribedTo.OnUnsubscription(this);
            }
        }
    }

    public abstract class MaterialAsset : IDiffSave
    {
        #region IDiffSave
        public Gfi.Utils.Json.JSONObject currentState = null;
        public Gfi.Utils.Json.JSONObject CurrentState => currentState;

        public bool needDeleteDiff = false;
        public bool NeedDeleteDiff { get => needDeleteDiff; set => needDeleteDiff = value; }

        public virtual Gfi.Utils.Json.JSONObject GetDiffSave()
        {
            if (currentState == null)
            {
                Debug.LogError("Shouldn't pass by here. We should never get a diff save if current state has not been set.");
                return null;
            }

            var diffJson = new Gfi.Utils.Json.JSONObject();
            int diffs = 0;

            diffJson.AddField("type", DiffType.MaterialAsset.ToString());
            diffJson.AddField("materialId", id);

            Gfi.Utils.Json.JSONObject currentInformation = Gfi.Utils.Json.JsonUtility.PreSerialize(GetMessage());
            string currentStateInformation = currentState.GetField("information").ToString();

            if (currentInformation.ToString().CompareTo(currentStateInformation) != 0 && ++diffs >= 0)
                diffJson.AddField("information", currentInformation);

            return (diffs > 0) ? diffJson : null;
        }

        public virtual Gfi.Utils.Json.JSONObject GetDiffDelete()
        {
            Gfi.Utils.Json.JSONObject deleteJson = null;

            if (NeedDeleteDiff)
            {
                deleteJson = new Gfi.Utils.Json.JSONObject();
                deleteJson.AddField("type", DiffType.MaterialAsset.ToString());
                deleteJson.AddField("materialId", id);
            }

            return deleteJson;
        }

        public virtual List<Operation> ReceiveDiff(Gfi.Utils.Json.JSONObject diff)
        {
            var operations = new List<Operation>();

            if (diff.HasField("information"))
                ReceiveMessage(Gfi.Utils.Json.JsonUtility.Deserialize(diff.GetField("information")) as AbstractMaterialMessage);

            return operations;
        }

        public virtual void SetCurrentState()
        {
            if (currentState == null)
                currentState = new Gfi.Utils.Json.JSONObject();

            currentState.SetField("information", Gfi.Utils.Json.JsonUtility.PreSerialize(GetMessage()));

            needDeleteDiff = true;
        }
        #endregion

        public Connector.IAssetMaterialAssetConnector Connector = null;
        public Connector.AssetMaterialAssetInformation Information = null;

        public List<Subscription> subscriptions = new List<Subscription>();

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
            cloned.Connector = Connector;
            cloned.Information = new Connector.AssetMaterialAssetInformation(Information);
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
            subscriptions.ForEach((s) => s?.MaterialDeleted?.Invoke());
        }

        public abstract void ReceiveMessage(AbstractMaterialMessage message);

        public virtual Connector.AssetMaterialAssetInformation GetInformation()
        {
            Information.memory = GetMessage();

            return Information;
        }

        public abstract AbstractMaterialMessage GetMessage();

        private readonly Dictionary<string, MaterialOverrider> overriderMap = new Dictionary<string, MaterialOverrider>();

        public MaterialOverrider GetMaterial(string id)
        {
            return id != null && overriderMap.TryGetValue(id, out MaterialOverrider material) ? material : null;
        }

        protected abstract MaterialOverrider CreateMaterialOverrider(List<string> overridedMaterials);

        public (string id, MaterialOverrider overrider) GetMaterial(List<string> overridedMaterials)
        {
            string id = Guid.NewGuid().ToString();
            MaterialOverrider overrider = CreateMaterialOverrider(overridedMaterials);
            overriderMap[id] = overrider;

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
            subscriptions.ForEach((s) => s?.MaterialUpdated?.Invoke());
        }

        public abstract void UnregisterMaterial(MaterialOverrider overrider);

        public void UnregisterMaterial(string id)
        {
            MaterialOverrider overrider = GetMaterial(id);
            UnregisterMaterial(overrider);
            overriderMap.Remove(id);
        }


        public virtual void OnSubscription(Subscription subscription) { }
        public virtual void OnUnsubscription(Subscription subscription) { }

    }

    public class AbstractMaterialMessage : AbstractComponentMessage
    {
    }
}