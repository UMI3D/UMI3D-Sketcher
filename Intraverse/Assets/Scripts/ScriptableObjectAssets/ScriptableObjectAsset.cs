using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using umi3d.edk;
using UnityEngine;

namespace DigitalTwinMaker.ScriptableObjectAsset
{
    public class ScriptableObjectLabel : Attribute
    {
        private string label;

        public ScriptableObjectLabel(string label)
        {
            this.label = label;
        }

        public virtual string Label
        {
            get => this.label;

            set => this.label = value;
        }
    }

    public class ScriptableObjectModId : Attribute
    {
        private string id;

        public ScriptableObjectModId(string id)
        {
            this.id = id;
        }

        public virtual string Id
        {
            get => this.id;

            set => this.id = value;
        }
    }

    public class HiddenScriptableObject : Attribute
    {
        private bool hideAddToAsset;
        private bool hideInAsset;

        public HiddenScriptableObject(bool hideAddToAsset, bool hideInAsset)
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
        public ScriptableObjectAsset subscribedTo;
        protected bool isSubscribed;
        public Action ScriptableObjectDeleted;
        public Action ScriptableObjectUpdated;

        /// <summary>
        /// Constructor. Adds the subscription to the connector and calls OnSubscription of this connector.
        /// </summary>
        /// <param name="ScriptableObject">The connector to subscribe to.</param>
        public Subscription(ScriptableObjectAsset scriptableObject, Action scriptableObjectDeleted, Action scriptableObjectUpdated)
        {
            this.isSubscribed = false;
            this.subscribedTo = scriptableObject;
            this.ScriptableObjectDeleted = scriptableObjectDeleted;
            this.ScriptableObjectUpdated = scriptableObjectUpdated;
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

    public abstract class ScriptableObjectAsset : IDiffSave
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

            var diffJson = new TwinMemoryDiffModification() { Type = DiffType.ScriptableObjectAsset };
            int diffs = 0;

            diffJson.SetField("scriptableObjectId", this.id);

            JsonSerializerSettings settings = new() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore };
            string currentInformation = JsonConvert.SerializeObject(GetInformation(), settings);
            string currentStateInformation = JsonConvert.SerializeObject(this.currentState.GetField<AbstractScriptableObjectMessage>("information"), settings);

            if (currentInformation.ToString().CompareTo(currentStateInformation) != 0 && ++diffs >= 0)
                diffJson.SetField("information", GetInformation());

            return (diffs > 0) ? diffJson : null;
        }

        public virtual TwinMemoryDiffModification GetDiffDelete()
        {
            TwinMemoryDiffModification deleteJson = null;

            if (this.NeedDeleteDiff)
            {
                deleteJson = new TwinMemoryDiffModification() { Type = DiffType.ScriptableObjectAsset };
                deleteJson.SetField("scriptableObjectId", this.id);
            }

            return deleteJson;
        }

        public virtual List<Operation> ReceiveDiff(TwinMemoryDiffModification diff)
        {
            var operations = new List<Operation>();

            if (diff.HasField("information"))
                ReceiveMessage(diff.GetField<AbstractScriptableObjectMessage>("information"));

            return operations;
        }

        public virtual void SetCurrentState()
        {
            if (this.currentState == null)
                this.currentState = new TwinMemoryDiffModification() { Type = DiffType.ScriptableObjectAsset };

            this.currentState.SetField("information", GetMessage());

            this.needDeleteDiff = true;
        }
        #endregion

        public Connector.IScriptableObjectAssetConnector Connector = null;
        public Connector.AssetScriptableObjectAssetInformation Information = null;

        public List<Subscription> subscriptions = new();

        public string id = "";
        public string pathInExplorer = "";

        protected abstract ScriptableObjectAsset Clone_CreateEmptyScriptableObject();

        /// <summary>
        /// Clone the ScriptableObject.
        /// </summary>
        /// <returns>The cloned ScriptableObject.</returns>
        public ScriptableObjectAsset Clone()
        {
            ScriptableObjectAsset cloned = Clone_CreateEmptyScriptableObject();
            cloned.Connector = this.Connector;
            cloned.Information = new Connector.AssetScriptableObjectAssetInformation(this.Information);
            _Clone(cloned);
            return cloned;
        }

        /// <summary>
        /// Clone the ScriptableObject.
        /// </summary>
        /// <returns>The cloned ScriptableObject.</returns>
        public virtual void _Clone(ScriptableObjectAsset cloned)
        {
            cloned?.ReceiveMessage(GetMessage());
        }

        public virtual void Delete()
        {
            this.subscriptions.ForEach((s) => s?.ScriptableObjectDeleted?.Invoke());
        }

        public abstract void ReceiveMessage(AbstractScriptableObjectMessage message);

        public virtual Connector.AssetScriptableObjectAssetInformation GetInformation()
        {
            this.Information.memory = GetMessage();

            return this.Information;
        }

        public abstract AbstractScriptableObjectMessage GetMessage();

        protected void ScriptableObjectUpdated()
        {
            this.subscriptions.ForEach((s) => s?.ScriptableObjectUpdated?.Invoke());
        }

        public virtual void OnSubscription(Subscription subscription) { }
        public virtual void OnUnsubscription(Subscription subscription) { }
    }

    public class AbstractScriptableObjectMessage : AbstractComponentMessage
    {
    }
}